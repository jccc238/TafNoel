using Pubs.Domain.Entities;

namespace Pubs.Infrastructure.Sales
{
    internal record SaleDBRow
    {
        public string stor_id { get; init; }
        public string ord_num { get; init; }
        public DateTime ord_date { get; init; }
        public short qty { get; init; }
        public  string payterms { get; init; }
        public SaleDBRow(string stor_id, string ord_num, DateTime ord_date, short qty, string payterms)
        {
            this.stor_id = stor_id;
            this.ord_num = ord_num;
            this.ord_date = ord_date;
            this.qty = qty;
            this.payterms = payterms;
        }
        
        public Sale ToDomain()
        {
            Sale sale = Sale.Create(stor_id, ord_num, ord_date, qty, payterms);
            return sale;
        }
    }
}
