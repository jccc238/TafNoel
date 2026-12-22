using Pubs.Domain.Entities;

namespace Pubs.Infrastructure.Titles
{
    internal record TitleDBRow
    {
        public string title_id { get; init; }
        public string title { get; init; }
        public string type { get; init; }
        public decimal? price { get; init; }
        public DateTime pubdate { get; init; }

        public TitleDBRow(string title_id, string title, string type, decimal? price, DateTime pubdate)
        {
            this.title_id = title_id;
            this.title = title;
            this.type = type;
            this.price = price;
            this.pubdate = pubdate;
        }
        public Title ToDomain()
        {
            Title domainTitle = Title.Create(title_id, title, type, price, pubdate);
            return domainTitle;
        }
    }
}
