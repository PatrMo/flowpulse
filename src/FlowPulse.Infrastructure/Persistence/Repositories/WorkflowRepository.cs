using FlowPulse.Domain.Entities;
using FlowPulse.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace FlowPulse.Infrastructure.Persistence.Repositories;

public sealed class WorkflowRepository : IWorkflowRepository
{
    private readonly AppDbContext _context;

    public WorkflowRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<Workflow?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        await _context.Workflows.Include(w => w.Steps).FirstOrDefaultAsync(w => w.Id == id, cancellationToken);

    public async Task<List<Workflow>> GetAllAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default) =>
        await _context.Workflows
            .OrderByDescending(w => w.CreatedAt)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

    public async Task<int> CountAsync(CancellationToken cancellationToken = default) =>
        await _context.Workflows.CountAsync(cancellationToken);

    public async Task AddAsync(Workflow workflow, CancellationToken cancellationToken = default)
    {
        await _context.Workflows.AddAsync(workflow, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task UpdateAsync(Workflow workflow, CancellationToken cancellationToken = default) =>
        await _context.SaveChangesAsync(cancellationToken);

    public async Task DeleteAsync(Workflow workflow, CancellationToken cancellationToken = default)
    {
        _context.Workflows.Remove(workflow);
        await _context.SaveChangesAsync(cancellationToken);
    }
}
