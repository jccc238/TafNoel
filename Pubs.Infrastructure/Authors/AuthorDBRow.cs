using Pubs.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Pubs.Infrastructure.Authors
{
    internal record AuthorDBRow
    {
        public string au_id { get; init; }
        public string au_fname { get; init; }
        public string au_lname { get; init; }
        public string phone { get; init; }
        public string city { get; init; }
        public string state { get; init; }

        public AuthorDBRow(string au_id, string au_fname, string au_lname, string phone, string city, string state)
        {
            this.au_id = au_id;
            this.au_fname = au_fname;
            this.au_lname = au_lname;
            this.phone = phone;
            this.city = city;
            this.state = state;
        }

        public Author ToDomain()
        {
            Author domainAuthor = Author.Create(au_id, au_fname, au_lname, phone, city, state);
            return domainAuthor;
        }

    }
}
