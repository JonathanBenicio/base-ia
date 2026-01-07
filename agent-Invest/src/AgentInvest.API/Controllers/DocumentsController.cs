using AgentInvest.Application.Agents;
using AgentInvest.Application.Services;
using AgentInvest.Infrastructure.ExternalServices;
using Microsoft.AspNetCore.Mvc;

namespace AgentInvest.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DocumentsController : ControllerBase
{
    private readonly TikaDocumentService _tikaService;
    private readonly InvestmentAgentService _agentService;
    private readonly ILogger<DocumentsController> _logger;

    public DocumentsController(
        TikaDocumentService tikaService,
        InvestmentAgentService agentService,
        ILogger<DocumentsController> logger)
    {
        _tikaService = tikaService;
        _agentService = agentService;
        _logger = logger;
    }

    /// <summary>
    /// Importa transações a partir de um documento (PDF, CSV, TXT)
    /// </summary>
    [HttpPost("import")]
    public async Task<IActionResult> ImportDocument(
        IFormFile file,
        [FromQuery] string? userId = "default-user",
        CancellationToken ct = default)
    {
        if (file == null || file.Length == 0)
            return BadRequest("Arquivo não enviado");

        _logger.LogInformation("Importando documento: {FileName}", file.FileName);

        try
        {
            // 1. Extrair texto usando Apache Tika
            using var stream = file.OpenReadStream();
            var extractedText = await _tikaService.ExtractTextAsync(stream);

            if (string.IsNullOrWhiteSpace(extractedText))
                return BadRequest("Não foi possível extrair texto do documento");

            _logger.LogInformation("Texto extraído: {Length} caracteres", extractedText.Length);

            // 2. Enviar para o ImportAgent processar
            var prompt = $"""
                [MODO IMPORTAÇÃO]
                Analise o documento abaixo e identifique todas as operações de compra/venda.
                Para cada operação encontrada, use add_transaction para registrar.
                
                Documento: {file.FileName}
                
                --- CONTEÚDO ---
                {extractedText}
                --- FIM ---
                
                Liste todas as operações encontradas e importe-as.
                """;

            var response = await _agentService.ChatAsync(userId!, prompt, null, ct);

            return Ok(new ImportResponse
            {
                FileName = file.FileName,
                ExtractedTextLength = extractedText.Length,
                AgentResponse = response
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao importar documento");
            return StatusCode(500, new { error = "Erro ao processar documento", details = ex.Message });
        }
    }

    /// <summary>
    /// Importa transações a partir de texto (CSV ou texto livre)
    /// </summary>
    [HttpPost("import/text")]
    public async Task<IActionResult> ImportText(
        [FromBody] ImportTextRequest request,
        CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(request.Text))
            return BadRequest("Texto não enviado");

        var userId = request.UserId ?? "default-user";

        var prompt = $"""
            [MODO IMPORTAÇÃO]
            Analise o texto abaixo e identifique operações de compra/venda.
            Para cada operação, use add_transaction para registrar.
            
            --- TEXTO ---
            {request.Text}
            --- FIM ---
            
            Liste o que foi importado.
            """;

        var response = await _agentService.ChatAsync(userId, prompt, null, ct);

        return Ok(new { response });
    }
    /// <summary>
    /// Indexa um documento para busca semântica (RAG)
    /// </summary>
    [HttpPost("ingest")]
    public async Task<IActionResult> IngestDocumentForRag(
        IFormFile file,
        [FromServices] DocumentIngestionService ingestionService,
        CancellationToken ct = default)
    {
        if (file == null || file.Length == 0)
            return BadRequest("Arquivo não enviado");

        try
        {
            // 1. Extrair texto usando Apache Tika
            using var stream = file.OpenReadStream();
            var extractedText = await _tikaService.ExtractTextAsync(stream);

            if (string.IsNullOrWhiteSpace(extractedText))
                return BadRequest("Não foi possível extrair texto do documento");

            // 2. Ingerir (Chunk + Embed + Save)
            var chunksCount = await ingestionService.IngestDocumentAsync(file.FileName, extractedText);

            return Ok(new
            {
                message = "Documento indexado com sucesso",
                fileName = file.FileName,
                chunksCreated = chunksCount
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao indexar documento");
            return StatusCode(500, new { error = "Erro ao processar documento", details = ex.Message });
        }
    }
}

public record ImportTextRequest(string Text, string? UserId = null);

public class ImportResponse
{
    public string FileName { get; set; } = "";
    public int ExtractedTextLength { get; set; }
    public string AgentResponse { get; set; } = "";
}
