using AgentInvest.Application.Tools;
using AgentInvest.Domain.Entities;
using AgentInvest.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Pgvector;
using Pgvector.EntityFrameworkCore;

namespace AgentInvest.Infrastructure.Data.Repositories;

public class DocumentRepository : IDocumentRepository
{
    private readonly AppDbContext _context;

    public DocumentRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task AddAsync(DocumentEmbedding document)
    {
        await _context.DocumentEmbeddings.AddAsync(document);
        await _context.SaveChangesAsync();
    }

    public async Task AddRangeAsync(IEnumerable<DocumentEmbedding> documents)
    {
        await _context.DocumentEmbeddings.AddRangeAsync(documents);
        await _context.SaveChangesAsync();
    }

    public async Task<IEnumerable<DocumentEmbedding>> SearchAsync(Vector embedding, int limit = 3)
    {
        // Busca vetorial por similaridade de cosseno usando pgvector
        // Requer extensão vector habilitada no banco
        
        return await _context.DocumentEmbeddings
            .OrderBy(x => x.Embedding!.CosineDistance(embedding))
            .Take(limit)
            .ToListAsync();
    }
}
