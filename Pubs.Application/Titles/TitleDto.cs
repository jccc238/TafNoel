using System;
using System.Collections.Generic;
using System.Text;
using Pubs.Domain.Entities;

namespace Pubs.Application.Titles
{
    //Data Transfer Object
    public sealed record TitleDto(string Id, string Name, string Type, decimal? Price, DateTime PublishedOn)
    {
        public static TitleDto FromDomain(Title title)
        {
            TitleDto dto = new TitleDto(
                title.Id,
                title.Name,
                title.Type,
                title.Price,
                title.PublishedOn);
            return dto;
        }
    }
    
}
