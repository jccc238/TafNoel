using System;
using System.Collections.Generic;
using System.Text;

namespace Pubs.Domain.Entities
{
    public class Title
    {
        public string Id { get; private set; } = string.Empty;
        public string Name { get; private set; } = string.Empty;
        public string Type { get; private set; } = string.Empty;
        public decimal? Price { get; private set; }
        public DateTime PublishedOn { get; private set; }
        private Title() { }
        public static Title Create (string id, string name, string type, decimal? price, DateTime publishedOn)
        {
            if (string.IsNullOrWhiteSpace(id))
            {
                throw new ArgumentException("L'identifiant du livre est obligatoire.", nameof(id));
            }

            if (string.IsNullOrWhiteSpace(name))
            {
                throw new ArgumentException("Le titre du livre est obligatoire.", nameof(name));
            }
            Title livre = new Title();
            livre.Id=id;
            livre.Name = name;
            livre.Type = type;
            livre.Price = price;
            livre.PublishedOn = publishedOn;
            return livre;
        }
    }
}
