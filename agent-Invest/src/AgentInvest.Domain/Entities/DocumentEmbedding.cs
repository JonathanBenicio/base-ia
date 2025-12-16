using System.ComponentModel.DataAnnotations.Schema;
using Pgvector;

namespace AgentInvest.Domain.Entities;

public class DocumentEmbedding
{
    public Guid Id { get; set; } = Guid.NewGuid();
    
    public string FileName { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public int ChunkIndex { get; set; }
    
    // Armazena vetor de embeddings usando pgvector
    [Column(TypeName = "vector(1024)")] // Tamanho do vetor para nomic-embed-text é 768, mas mxbai-embed-large é 1024. Use 1024 para flexibilidade ou 768.
    // Llama3 usa 4096. Para modelos menores como nomic-embed-text (recomendado) é 768.
    // Vamos usar 768 que é padrão para modelos leves. Se mudar o modelo, ajustamos aqui via migration.
    // Ajustado: 768 para 'nomic-embed-text'
    public Vector? Embedding { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
