using System;
using System.Collections.Generic;
using System.Text;
using Pubs.Domain.Entities;


namespace Pubs.Application.Titles
{
    public class GetTitleDetailsUseCase
    {
        private readonly ITitleRepository _repository;

        public GetTitleDetailsUseCase(ITitleRepository repository)
        {
            _repository = repository;
        }
        public async Task<TitleDto?> ExecuteAsync (string id, CancellationToken ct)
        {
            Title? title = await _repository.GetByIdAsync(id, ct);
            if(title==null)
            {
                return null;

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
