using System;
using System.Collections.Generic;
using System.Text;

namespace Pubs.Domain.Entities
{
    public class Sale
    {
        public string StoreId { get; }
        public string OrderNumber { get; }
        public DateTime OrderDate { get; }
        public short Quantity { get; }
        public string PayTerms { get; }

        public Sale(string storeId, string orderNumber, DateTime orderDate, short quantity, string payTerms)
        {
            StoreId = storeId;
            OrderNumber = orderNumber;
            OrderDate = orderDate;
            Quantity = quantity;
            PayTerms = payTerms;
        }
        public static Sale Create(string storeId, string orderNumber, DateTime orderDate, short quantity, string payTerms)
        {
            Sale sale = new Sale(storeId, orderNumber, orderDate, quantity, payTerms);
            return sale;
        }

    }
}
