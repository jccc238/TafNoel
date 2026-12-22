using Pubs.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Pubs.Application.Titles
{
    public interface ITitleRepository
    {
        Task<IReadOnlyList<Title>> GetAllAsync(CancellationToken ct = default);
        Task<Title?> GetByIdAsync(string id, CancellationToken ct);
    }
}
