using AgentInvest.Application.Services;
using AgentInvest.Application.Tools;
using AgentInvest.Application.Agents;
using AgentInvest.Application.Plugins;
using AgentInvest.Application.Security;
using AgentInvest.Domain.Interfaces;
using AgentInvest.Infrastructure.Cache;
using AgentInvest.Infrastructure.Data;
using AgentInvest.Infrastructure.Data.Repositories;
using AgentInvest.Infrastructure.ExternalServices;
using AgentInvest.Infrastructure.Mcp;
using AgentInvest.API.Middleware;
using Microsoft.Extensions.AI;
using OllamaSharp;
using Microsoft.EntityFrameworkCore;
using Pgvector.EntityFrameworkCore;
using Serilog;
using Prometheus;
using System.Threading.RateLimiting;
using AgentInvest.Application.Observability;

// ===== Serilog Bootstrap =====
Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Information()
    .MinimumLevel.Override("Microsoft", Serilog.Events.LogEventLevel.Warning)
    .MinimumLevel.Override("Microsoft.EntityFrameworkCore", Serilog.Events.LogEventLevel.Warning)
    .Enrich.FromLogContext()
    .Enrich.WithEnvironmentName()
    .Enrich.WithThreadId()
    .Enrich.WithProperty("Application", "AgentInvest")
    .WriteTo.Console(outputTemplate: "[{Timestamp:HH:mm:ss} {Level:u3}] {Message:lj} {Properties:j}{NewLine}{Exception}")
    .WriteTo.Seq(
        serverUrl: Environment.GetEnvironmentVariable("SEQ_URL") ?? "http://localhost:5341",
        apiKey: Environment.GetEnvironmentVariable("SEQ_API_KEY"))
    .CreateLogger();

try
{
    Log.Information("Starting Agent-Invest API...");

    var builder = WebApplication.CreateBuilder(args);

    // ===== Serilog =====
    builder.Host.UseSerilog();

    // ===== Database =====
    builder.Services.AddDbContext<AppDbContext>(options =>
        options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection"), x => x.UseVector()));

    // ===== Redis Cache =====
    var redisConnection = builder.Configuration.GetConnectionString("Redis") ?? "localhost:6379";
    builder.Services.AddStackExchangeRedisCache(options =>
    {
        options.Configuration = redisConnection;
        options.InstanceName = "AgentInvest:";
    });
    builder.Services.AddScoped<ICacheService, RedisCacheService>();

    // ===== Repositories =====
    builder.Services.AddScoped<IPortfolioRepository, PortfolioRepository>();
    builder.Services.AddScoped<IAssetRepository, AssetRepository>();
    builder.Services.AddScoped<ITransactionRepository, TransactionRepository>();
    builder.Services.AddScoped<IAlertRepository, AlertRepository>();
    builder.Services.AddScoped<IDocumentRepository, DocumentRepository>();

    // ===== External Services =====
    builder.Services.AddHttpClient<IMarketDataService, BrapiMarketDataService>();
    builder.Services.AddScoped<TikaDocumentService>();
    builder.Services.AddScoped<IEmbeddingService, EmbeddingService>();

    // ===== Security =====
    builder.Services.AddScoped<ContentModerator>();

    // ===== Rate Limiting =====
    builder.Services.AddRateLimiter(options =>
    {
        // Limite global por IP (100 req/min)
        options.GlobalLimiter = PartitionedRateLimiter.Create<HttpContext, string>(context =>
            RateLimitPartition.GetFixedWindowLimiter(
                partitionKey: context.Connection.RemoteIpAddress?.ToString() ?? "unknown",
                factory: _ => new FixedWindowRateLimiterOptions
                {
                    AutoReplenishment = true,
                    PermitLimit = 100,
                    Window = TimeSpan.FromMinutes(1)
                }));

        // Limite específico para chat (20 req/min por usuário)
        options.AddPolicy("chat", context =>
            RateLimitPartition.GetTokenBucketLimiter(
                partitionKey: context.User.Identity?.Name ?? context.Connection.RemoteIpAddress?.ToString() ?? "unknown",
                factory: _ => new TokenBucketRateLimiterOptions
                {
                    TokenLimit = 20,
                    ReplenishmentPeriod = TimeSpan.FromMinutes(1),
                    TokensPerPeriod = 10,
                    AutoReplenishment = true
                }));

        // Limite para MCP (50 req/min)
        options.AddPolicy("mcp", context =>
            RateLimitPartition.GetFixedWindowLimiter(
                partitionKey: context.Connection.RemoteIpAddress?.ToString() ?? "unknown",
                factory: _ => new FixedWindowRateLimiterOptions
                {
                    AutoReplenishment = true,
                    PermitLimit = 50,
                    Window = TimeSpan.FromMinutes(1)
                }));

        options.OnRejected = async (context, token) =>
        {
            context.HttpContext.Response.StatusCode = StatusCodes.Status429TooManyRequests;
            context.HttpContext.Response.ContentType = "application/json";

            var retryAfter = context.Lease.TryGetMetadata(MetadataName.RetryAfter, out var retry)
                ? retry.TotalSeconds
                : 60;

            Log.Warning("Rate limit exceeded for {IP}", context.HttpContext.Connection.RemoteIpAddress);

            await context.HttpContext.Response.WriteAsJsonAsync(new
            {
                error = "Rate limit exceeded",
                message = "Muitas requisições. Aguarde antes de tentar novamente.",
                retryAfterSeconds = retryAfter
            }, token);
        };
    });

    // ===== OllamaSharp as IChatClient (Microsoft.Extensions.AI) =====
    var ollamaEndpoint = builder.Configuration["Ollama:BaseUrl"] ?? "http://localhost:11434";
    var ollamaModel = builder.Configuration["Ollama:Model"] ?? "llama3";

    // OllamaApiClient implementa IChatClient diretamente (OllamaSharp 5.x)
    builder.Services.AddSingleton<IChatClient>(_ => 
    {
        var client = new OllamaApiClient(new Uri(ollamaEndpoint), ollamaModel);
        return ChatClientBuilderChatClientExtensions.AsBuilder(client)
            .UseFunctionInvocation()
            .Build();
    });

    // ===== Tools =====
    builder.Services.AddScoped<PortfolioTools>();
    builder.Services.AddScoped<CalculatorTools>();
    builder.Services.AddScoped<MarketDataTools>();
    builder.Services.AddScoped<AlertTools>();
    builder.Services.AddScoped<ImportTools>();
    builder.Services.AddScoped<RagTools>();

    // ===== Plugins (Legacy/MCP support) =====
    builder.Services.AddScoped<AlertPlugin>();
    builder.Services.AddScoped<CalculatorPlugin>();
    builder.Services.AddScoped<FixedIncomePlugin>();
    builder.Services.AddScoped<MarketDataPlugin>();
    builder.Services.AddScoped<PortfolioPlugin>();
    

    // ===== MCP Server =====
    builder.Services.AddScoped<McpServer>();

    // ===== Observability - LangFuse =====
    builder.Services.AddHttpClient("Langfuse");
    builder.Services.AddScoped<ILangfuseService, LangfuseService>();

    // ===== Chat History (Redis) =====
    builder.Services.AddScoped<IChatHistoryService, RedisChatHistoryService>();

    // ===== Microsoft Agent Framework =====
    builder.Services.AddScoped<AgentFactory>();
    builder.Services.AddScoped<AgentOrchestrator>();

    // ===== Agent Service =====
    builder.Services.AddScoped<InvestmentAgentService>();
    builder.Services.AddScoped<DocumentIngestionService>();

    // ===== API =====
    builder.Services.AddControllers();
    builder.Services.AddEndpointsApiExplorer();
    builder.Services.AddSwaggerGen(c =>
    {
        c.SwaggerDoc("v1", new() { Title = "Agent Invest API", Version = "v1" });
    });

    // ===== Health Checks =====
    builder.Services.AddHealthChecks()
        .AddNpgSql(builder.Configuration.GetConnectionString("DefaultConnection")!, name: "postgres")
        .AddRedis(redisConnection, name: "redis");

    var app = builder.Build();

    // ===== Request Correlation (first: adds correlation ID) =====
    app.UseRequestCorrelation();

    // ===== Request Logging =====
    app.UseSerilogRequestLogging(options =>
    {
        options.EnrichDiagnosticContext = (diagnosticContext, httpContext) =>
        {
            diagnosticContext.Set("RequestHost", httpContext.Request.Host.Value);
            diagnosticContext.Set("UserAgent", httpContext.Request.Headers.UserAgent.ToString());
        };
    });

    // ===== Rate Limiter =====
    app.UseRateLimiter();

    // ===== Prompt Guard (Security) =====
    app.UsePromptGuard();

    // ===== Token Counter (AI cost monitoring) =====
    app.UseTokenCounter();

    // ===== Prometheus Metrics =====
    app.UseHttpMetrics(); // Métricas HTTP automáticas
    app.MapMetrics("/metrics"); // Endpoint /metrics

    // ===== Development Tools =====
    if (app.Environment.IsDevelopment())
    {
        app.UseSwagger();
        app.UseSwaggerUI();
    }

    // ===== Migrations =====
    if (app.Environment.IsDevelopment())
    {
        using var scope = app.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        await db.Database.MigrateAsync();
    }

    app.UseHttpsRedirection();
    app.UseAuthorization();
    app.MapControllers();
    app.MapHealthChecks("/health");

    Log.Information("Agent-Invest API started successfully");
    app.Run();
}
catch (Exception ex)
{
    Log.Fatal(ex, "Agent-Invest API terminated unexpectedly");
}
finally
{
    Log.CloseAndFlush();
}
