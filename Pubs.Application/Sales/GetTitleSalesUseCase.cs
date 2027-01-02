using System;
using System.Collections.Generic;
using System.Text;
using Pubs.Domain.Entities;
namespace Pubs.Application.Sales
{
    public sealed class GetTitleSalesUseCase
    {
        private readonly ISaleRepository _repository;

        public GetTitleSalesUseCase(ISaleRepository repository)
        {
            _repository = repository;
        }

        public async Task<IReadOnlyList<SaleDto>> ExecuteAsync(string titleId, CancellationToken ct = default)
        {
            IReadOnlyList<Sale> sales = await _repository.GetByTitleIdAsync(titleId, ct);

            List<SaleDto> result = new List<SaleDto>();
            foreach (Sale sale in sales)
            {
                result.Add(SaleDto.FromDomain(sale));
            }
            return result;

        }
    }
}
