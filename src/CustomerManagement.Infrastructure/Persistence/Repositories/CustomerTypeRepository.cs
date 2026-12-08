using CustomerManagement.Application.Abstractions;
using CustomerManagement.Domain.Customers;
using Microsoft.EntityFrameworkCore;

namespace CustomerManagement.Infrastructure.Persistence.Repositories;

internal sealed class CustomerTypeRepository : ICustomerTypeRepository
{
    private readonly IDbContextFactory<AppDbContext> _contextFactory;

    public CustomerTypeRepository(IDbContextFactory<AppDbContext> contextFactory)
    {
        _contextFactory = contextFactory;
    }

    public async Task<IReadOnlyList<CustomerType>> ListAsync(CancellationToken cancellationToken = default)
    {
        await using var context = await _contextFactory.CreateDbContextAsync(cancellationToken);

        return await context.CustomerTypes
            .AsNoTracking()
            .OrderBy(customerType => customerType.Description)
            .ToListAsync(cancellationToken);
    }

    public async Task<CustomerType?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        await using var context = await _contextFactory.CreateDbContextAsync(cancellationToken);

        return await context.CustomerTypes
            .AsNoTracking()
            .SingleOrDefaultAsync(customerType => customerType.Id == id, cancellationToken);
    }

    public async Task<bool> ExistsAsync(int id, CancellationToken cancellationToken = default)
    {
        await using var context = await _contextFactory.CreateDbContextAsync(cancellationToken);

        return await context.CustomerTypes.AnyAsync(customerType => customerType.Id == id, cancellationToken);
    }

    public async Task<bool> DescriptionExistsAsync(string description, int? excludingId = null, CancellationToken cancellationToken = default)
    {
        await using var context = await _contextFactory.CreateDbContextAsync(cancellationToken);

        return await context.CustomerTypes.AnyAsync(
            customerType => customerType.Description == description
                && (excludingId == null || customerType.Id != excludingId),
            cancellationToken);
    }

    public async Task<bool> IsInUseAsync(int id, CancellationToken cancellationToken = default)
    {
        await using var context = await _contextFactory.CreateDbContextAsync(cancellationToken);

        return await context.Customers.AnyAsync(customer => customer.CustomerTypeId == id, cancellationToken);
    }

    public async Task AddAsync(CustomerType customerType, CancellationToken cancellationToken = default)
    {
        await using var context = await _contextFactory.CreateDbContextAsync(cancellationToken);
        context.CustomerTypes.Add(customerType);
        await context.SaveChangesAsync(cancellationToken);
    }

    public async Task UpdateAsync(CustomerType customerType, CancellationToken cancellationToken = default)
    {
        await using var context = await _contextFactory.CreateDbContextAsync(cancellationToken);
        context.CustomerTypes.Update(customerType);
        await context.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(CustomerType customerType, CancellationToken cancellationToken = default)
    {
        await using var context = await _contextFactory.CreateDbContextAsync(cancellationToken);
        context.CustomerTypes.Remove(customerType);
        await context.SaveChangesAsync(cancellationToken);
    }
}
