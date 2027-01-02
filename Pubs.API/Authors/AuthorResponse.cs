using Pubs.Application.Authors;
namespace Pubs.API.Authors
{
    public class AuthorResponse
    {
        public string Id { get; }
        public string FirstName { get; }
        public string LastName { get; }
        public string Phone { get; }
        public string City { get; }
        public string State { get; }

        public AuthorResponse(string id, string firstName, string lastName, string phone, string city, string state)
        {
            Id = id;
            FirstName = firstName;
            LastName = lastName;
            Phone = phone;
            City = city;
            State = state;
        }
        public static AuthorResponse FromDto(AuthorDto dto)
        {
            AuthorResponse response = new AuthorResponse(dto.Id, dto.FirstName, dto.LastName, dto.Phone, dto.City, dto.State);
            return response;
        }


    }
}
