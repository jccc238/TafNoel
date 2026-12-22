using Pubs.Application.Titles;
namespace Pubs.API.Titles;

public class TitleResponse
{
    public string Id { get; }
    public string Name { get; }
    public TitleResponse(string id, string name)
    {
        Id = id;
        Name = name;
    }
    public static TitleResponse FromDto(TitleDto dto)
    {
        TitleResponse response = new TitleResponse(dto.Id, dto.Name);
        return response;
    }
}
