using CustomerManagement.Domain.Invoicing;

namespace CustomerManagement.Application.Abstractions;

public interface IInvoiceRepository
{
    Task<IReadOnlyList<Invoice>> ListAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Returns the invoice together with its lines.
    /// </summary>
    Task<Invoice?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    Task AddAsync(Invoice invoice, CancellationToken cancellationToken = default);

    Task DeleteAsync(Invoice invoice, CancellationToken cancellationToken = default);
}
