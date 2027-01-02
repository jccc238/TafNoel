using System;
using System.Collections.Generic;
using System.Text;
using Pubs.Domain.Entities;
namespace Pubs.Application.Authors
{
    //record et les () permet de créer les getters, le constructeur
    public sealed record class AuthorDto(string Id, string FirstName,string LastName,string Phone, string City, string State)
    {
        public static AuthorDto FromDomain(Author author)
        {
            AuthorDto dto = new AuthorDto(
                author.Id,
                author.FirstName,
                author.LastName,
                author.Phone,
                author.City,
                author.State);
            return dto;
        }
    }

    
}
