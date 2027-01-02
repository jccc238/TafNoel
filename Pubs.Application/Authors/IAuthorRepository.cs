using System;
using System.Collections.Generic;
using System.Text;
using Pubs.Domain.Entities;
namespace Pubs.Application.Authors
{
    public interface IAuthorRepository
    {
        Task<IReadOnlyList<Author>> GetByTitleIdAsync(string titleId, CancellationToken ct = default);
    }
}
