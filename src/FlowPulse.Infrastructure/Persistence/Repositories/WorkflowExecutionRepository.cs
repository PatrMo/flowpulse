using FlowPulse.Domain.Entities;
using FlowPulse.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace FlowPulse.Infrastructure.Persistence.Repositories;

public sealed class WorkflowExecutionRepository : IWorkflowExecutionRepository
{
    private readonly AppDbContext _context;

    public WorkflowExecutionRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<WorkflowExecution?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        await _context.WorkflowExecutions.FindAsync([id], cancellationToken);

    public async Task<List<WorkflowExecution>> GetByWorkflowIdAsync(Guid workflowId, CancellationToken cancellationToken = default) =>
        await _context.WorkflowExecutions
            .Where(e => e.WorkflowId == workflowId)
            .OrderByDescending(e => e.StartedAt)
            .ToListAsync(cancellationToken);

    public async Task AddAsync(WorkflowExecution execution, CancellationToken cancellationToken = default)
    {
        await _context.WorkflowExecutions.AddAsync(execution, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task UpdateAsync(WorkflowExecution execution, CancellationToken cancellationToken = default) =>
        await _context.SaveChangesAsync(cancellationToken);
}
