using System.ComponentModel;
using AgentInvest.Domain.Entities;

namespace AgentInvest.Application.Tools;

/// <summary>
/// Interface para o repositório de documentos
/// Definida aqui para evitar dependência circular com Infrastructure
/// </summary>
public interface IDocumentRepository
{
    Task<IEnumerable<DocumentEmbedding>> SearchAsync(Pgvector.Vector embedding, int limit = 3);
}

/// <summary>
/// Interface para o serviço de embeddings
/// </summary>
public interface IEmbeddingService
{
    Task<Pgvector.Vector> GenerateEmbeddingAsync(string text);
}

/// <summary>
/// Ferramentas de RAG para o Agent Framework
/// Usa [Description] para compatibilidade com AIFunctionFactory.Create
/// </summary>
public class RagTools
{
    private readonly IDocumentRepository _docRepo;
    private readonly IEmbeddingService _embeddingService;

    public RagTools(IDocumentRepository docRepo, IEmbeddingService embeddingService)
    {
        _docRepo = docRepo;
        _embeddingService = embeddingService;
    }

    [Description("Pesquisa semanticamente em documentos e relatórios financeiros indexados")]
    public async Task<string> SearchDocumentsAsync(
        [Description("Texto da consulta")] string query)
    {
        try
        {
            var embedding = await _embeddingService.GenerateEmbeddingAsync(query);

            // Buscar top 3 chunks relevantes
            var results = await _docRepo.SearchAsync(embedding, limit: 3);
        
            if (!results.Any()) return "Nenhuma informação relevante encontrada nos documentos.";

            var context = "📄 **Informações Encontradas na Base de Conhecimento:**\n\n";
            foreach (var doc in results)
            {
                context += $"---\n**Fonte: {doc.FileName}**\n{doc.Content}\n\n";
            }

            return context;
        }
        catch
        {
            return "Não foi possível processar a consulta.";
        }
    }
}
