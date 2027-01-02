using Pubs.Application.Sales;

namespace Pubs.API.Sales
{
    public class SaleResponse
    {
        public string StoreId { get; }
        public string OrderNumber { get; }
        public DateTime OrderDate { get; }
        public short Quantity { get; }
        public string PayTerms { get; }

        public SaleResponse(string storeId, string orderNumber, DateTime orderDate, short quantity, string payTerms)
        {
            StoreId = storeId;
            OrderNumber = orderNumber;
            OrderDate = orderDate;
            Quantity = quantity;
            PayTerms = payTerms;
        }

        public static SaleResponse FromDto(SaleDto dto)
        {
            SaleResponse response = new SaleResponse(dto.StoreId, dto.OrderNumber, dto.OrderDate, dto.Quantity, dto.PayTerms);
            return response;
        }
    }

}
