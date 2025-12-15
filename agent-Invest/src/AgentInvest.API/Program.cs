using AgentInvest.Application.Plugins;
using AgentInvest.Application.Services;
using AgentInvest.Domain.Interfaces;
using AgentInvest.Infrastructure.Data;
using AgentInvest.Infrastructure.Data.Repositories;
using AgentInvest.Infrastructure.ExternalServices;
using AgentInvest.Infrastructure.Mcp;
using Microsoft.EntityFrameworkCore;
using Microsoft.SemanticKernel;

var builder = WebApplication.CreateBuilder(args);

// ===== Database =====
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

// ===== Repositories =====
builder.Services.AddScoped<IPortfolioRepository, PortfolioRepository>();
builder.Services.AddScoped<IAssetRepository, AssetRepository>();
builder.Services.AddScoped<ITransactionRepository, TransactionRepository>();
builder.Services.AddScoped<IAlertRepository, AlertRepository>();

// ===== External Services =====
builder.Services.AddHttpClient<IMarketDataService, BrapiMarketDataService>();

// ===== Semantic Kernel =====
var ollamaEndpoint = builder.Configuration["Ollama:BaseUrl"] ?? "http://localhost:11434";
var ollamaModel = builder.Configuration["Ollama:Model"] ?? "llama3";

builder.Services.AddSingleton(sp =>
{
    var kernelBuilder = Kernel.CreateBuilder();
    
    // Configurar com Ollama
    kernelBuilder.AddOllamaChatCompletion(
        modelId: ollamaModel,
        endpoint: new Uri(ollamaEndpoint));
    
    return kernelBuilder.Build();
});

// ===== Plugins =====
builder.Services.AddScoped<PortfolioPlugin>();
builder.Services.AddScoped<CalculatorPlugin>();
builder.Services.AddScoped<MarketDataPlugin>();
builder.Services.AddScoped<AlertPlugin>();
builder.Services.AddScoped<FixedIncomePlugin>();

// ===== MCP Server =====
builder.Services.AddScoped<McpServer>();

// ===== Agent Service =====
builder.Services.AddScoped<InvestmentAgentService>();

// ===== API =====
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new() { Title = "Agent Invest API", Version = "v1" });
});

// ===== Health Checks =====
builder.Services.AddHealthChecks()
    .AddNpgSql(builder.Configuration.GetConnectionString("DefaultConnection")!);

var app = builder.Build();

// ===== Swagger =====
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

app.Run();
