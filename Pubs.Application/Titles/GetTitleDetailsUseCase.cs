using System;
using System.Collections.Generic;
using System.Text;
using Pubs.Domain.Entities;
using Pubs.Domain.Exceptions;


namespace Pubs.Application.Titles
{
    public class GetTitleDetailsUseCase
    {
        private readonly ITitleRepository _repository;

        public GetTitleDetailsUseCase(ITitleRepository repository)
        {
            _repository = repository;
        }
        public async Task<TitleDto?> ExecuteAsync (string id, CancellationToken ct=default)
        {
            if(string.IsNullOrWhiteSpace(id))
            {
                throw new ArgumentException("L'identifiant du livre est obligatoire.", nameof(id));
            }



            Title? title = await _repository.GetByIdAsync(id, ct);
            if(title==null)
            {
                throw new TitleNotFoundException(id);

            }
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
