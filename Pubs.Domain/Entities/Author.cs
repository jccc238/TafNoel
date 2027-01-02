

namespace Pubs.Domain.Entities
{
    public class Author
    {
        public string Id { get; private set; } = string.Empty;
        public string FirstName { get; private set; } = string.Empty;
        public string LastName { get; private set; } = string.Empty;
        public string Phone { get; private set; } = string.Empty;
        public string City { get; private set; } = string.Empty;
        public string State { get; private set; } = string.Empty;
        private Author() { }

        public static Author Create(string id, string firstName, string lastName, string phone, string city, string state)

        { Author auteur = new Author();
            auteur.Id = id;
            auteur.FirstName = firstName;
            auteur.LastName = lastName;
            auteur.Phone = phone;
            auteur.City = city;
            auteur.State = state;
            return auteur;
        }
    }
}