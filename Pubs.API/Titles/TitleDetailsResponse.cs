using Pubs.Application.Titles;
namespace Pubs.API.Titles
{
    public class TitleDetailsResponse
    {
        public string Id { get; }
        public string Name { get; }
        public string Type { get; }
        public decimal? Price { get; }
        public DateTime PublishedOn { get; }

        public TitleDetailsResponse(string id, string name, string type, decimal? price, DateTime publishedOn)
        {
            Id = id;
            Name=name;
            Type = type;
            Price = price;
            PublishedOn = publishedOn;
        }

        public static TitleDetailsResponse FromDto(TitleDto dto)
        {
            TitleDetailsResponse response = new TitleDetailsResponse(dto.Id, dto.Name, dto.Type, dto.Price, dto.PublishedOn);
            return response;
        }
    }
}
