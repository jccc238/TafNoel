using Pubs.Domain.Entities;
namespace Pubs.Application.Sales
{
    public interface ISaleRepository
    {
        Task<IReadOnlyList<Sale>> GetByTitleIdAsync(string titleId, CancellationToken ct = default);
    }
}
