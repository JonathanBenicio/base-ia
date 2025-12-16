using System.Net.Http.Headers;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace AgentInvest.Infrastructure.ExternalServices;

public class TikaDocumentService
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<TikaDocumentService> _logger;

    public TikaDocumentService(IConfiguration configuration, ILogger<TikaDocumentService> logger)
    {
        var tikaUrl = configuration["Tika:Url"] ?? "http://localhost:9998";
        _httpClient = new HttpClient { BaseAddress = new Uri(tikaUrl) };
        _logger = logger;
    }

    public async Task<string> ExtractTextAsync(Stream fileStream)
    {
        try
        {
            using var content = new StreamContent(fileStream);
            content.Headers.ContentType = new MediaTypeHeaderValue("application/octet-stream");

            // Endpoint /tika para extração raw de texto
            var response = await _httpClient.PutAsync("/tika", content);
            
            if (!response.IsSuccessStatusCode)
            {
                _logger.LogError("Erro no Tika: {StatusCode}", response.StatusCode);
                return string.Empty;
            }

            return await response.Content.ReadAsStringAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao processar documento no Tika");
            return string.Empty;
        }
    }
}
