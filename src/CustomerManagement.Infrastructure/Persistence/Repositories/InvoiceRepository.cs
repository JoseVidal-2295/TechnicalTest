using CustomerManagement.Application.Abstractions;
using CustomerManagement.Domain.Invoicing;
using Microsoft.EntityFrameworkCore;

namespace CustomerManagement.Infrastructure.Persistence.Repositories;

internal sealed class InvoiceRepository : IInvoiceRepository
{
    private readonly IDbContextFactory<AppDbContext> _contextFactory;

    public InvoiceRepository(IDbContextFactory<AppDbContext> contextFactory)
    {
        _contextFactory = contextFactory;
    }

    public async Task<IReadOnlyList<Invoice>> ListAsync(CancellationToken cancellationToken = default)
    {
        await using var context = await _contextFactory.CreateDbContextAsync(cancellationToken);

        return await context.Invoices
            .AsNoTracking()
            .Include(invoice => invoice.Customer)
            .OrderByDescending(invoice => invoice.CreatedAtUtc)
            .ThenByDescending(invoice => invoice.Id)
            .ToListAsync(cancellationToken);
    }

    public async Task<Invoice?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        await using var context = await _contextFactory.CreateDbContextAsync(cancellationToken);

        return await context.Invoices
            .AsNoTracking()
            .Include(invoice => invoice.Customer)
            .Include(invoice => invoice.Lines)
            .SingleOrDefaultAsync(invoice => invoice.Id == id, cancellationToken);
    }

    public async Task AddAsync(Invoice invoice, CancellationToken cancellationToken = default)
    {
        await using var context = await _contextFactory.CreateDbContextAsync(cancellationToken);
        context.Invoices.Add(invoice);
        await context.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(Invoice invoice, CancellationToken cancellationToken = default)
    {
        await using var context = await _contextFactory.CreateDbContextAsync(cancellationToken);

        // Delete by key so that the related customer loaded for display is not attached.
        await context.Invoices
            .Where(entity => entity.Id == invoice.Id)
            .ExecuteDeleteAsync(cancellationToken);
    }
}
