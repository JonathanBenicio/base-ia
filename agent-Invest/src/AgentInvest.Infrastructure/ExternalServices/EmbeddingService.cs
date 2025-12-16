using System.Text.Json;
using System.Text;
using Pgvector;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using AgentInvest.Application.Tools;

namespace AgentInvest.Infrastructure.ExternalServices;

public class EmbeddingService : IEmbeddingService
{
    private readonly HttpClient _httpClient;
    private readonly string _ollamaUrl;
    private readonly string _modelName;
    private readonly ILogger<EmbeddingService> _logger;

    public EmbeddingService(IConfiguration configuration, ILogger<EmbeddingService> logger)
    {
        _ollamaUrl = configuration["Ollama:BaseUrl"] ?? "http://localhost:11434";
        _modelName = "nomic-embed-text"; // Modelo leve e eficiente para embeddings
        _httpClient = new HttpClient { BaseAddress = new Uri(_ollamaUrl) };
        _logger = logger;
    }

    public async Task<Vector> GenerateEmbeddingAsync(string text)
    {
        try
        {
            var request = new
            {
                model = _modelName,
                prompt = text
            };

            var content = new StringContent( JsonSerializer.Serialize(request), Encoding.UTF8, "application/json");
            var response = await _httpClient.PostAsync("/api/embeddings", content);
            
            if (!response.IsSuccessStatusCode)
            {
                var errorMsg = $"Erro ao gerar embedding: {response.StatusCode}";
                _logger.LogError(errorMsg);
                throw new Exception(errorMsg);
            }

            var json = await response.Content.ReadAsStringAsync();
            var result = JsonSerializer.Deserialize<JsonElement>(json);
            
            if (result.TryGetProperty("embedding", out var embeddingElement))
            {
                var floatArray = embeddingElement.EnumerateArray().Select(x => x.GetSingle()).ToArray();
                return new Vector(floatArray);
            }
            
            throw new Exception("Resposta do Ollama não contém embeddings");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Falha na geração de embeddings");
            throw;
        }
    }
}
