using System;
using System.Collections.Generic;
using System.Text;
using Pubs.Domain.Entities;

namespace Pubs.Application.Authors
{
    public sealed class GetTitleAuthorsUseCase
    {
        private readonly IAuthorRepository _repository;
        public GetTitleAuthorsUseCase(IAuthorRepository repository)
        {
            _repository = repository;
        }

        public async Task<IReadOnlyList<AuthorDto>> ExecuteAsync(string titleId, CancellationToken ct = default)
        {
            IReadOnlyList<Author> authors = await _repository.GetByTitleIdAsync(titleId, ct);
            List<AuthorDto> result = new List<AuthorDto>();
            foreach(Author author in authors)
            {
                result.Add(AuthorDto.FromDomain(author));
            }
            return result;
        }
    }
}
