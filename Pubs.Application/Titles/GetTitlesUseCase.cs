using System;
using System.Collections.Generic;
using System.Text;
using Pubs.Domain.Entities;

namespace Pubs.Application.Titles
{
    public sealed class GetTitlesUseCase
    {
        private readonly ITitleRepository _repository;
        public GetTitlesUseCase(ITitleRepository repository)
        {
            _repository = repository;
        }
       
        public async Task<IReadOnlyList<TitleDto>> ExecuteAsync(CancellationToken ct = default)
        {
            IReadOnlyList<Title> titles = await _repository.GetAllAsync(ct);
            List<TitleDto> result = new List<TitleDto>();
            foreach (Title title in titles)
            {
                result.Add(TitleDto.FromDomain(title));

            }
            return result;
        }
    }
}
