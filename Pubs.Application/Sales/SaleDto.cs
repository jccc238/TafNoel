using System;
using System.Collections.Generic;
using System.Text;
using Pubs.Domain.Entities;

namespace Pubs.Application.Sales
{
    
        public sealed record SaleDto(string StoreId, string OrderNumber, DateTime OrderDate, short Quantity, string PayTerms)
        {
            public static SaleDto FromDomain(Sale sale)
            {
                SaleDto dto = new SaleDto(
                    sale.StoreId,
                    sale.OrderNumber,
                    sale.OrderDate,
                    sale.Quantity,
                    sale.PayTerms);
                return dto;
            }
        }

    
}
