using Pubs.Application.Titles;
using Pubs.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Pubs.Tests
{
    internal sealed class FakeTitleRepository : ITitleRepository
    {
        private readonly Title? _titleToReturn;

        public FakeTitleRepository(Title? titleToReturn)
        {
            _titleToReturn = titleToReturn;
        }

        public Task<IReadOnlyList<Title>> GetAllAsync(CancellationToken ct = default)
        {
            List<Title> list = new List<Title>();
            if (_titleToReturn is not null)
            {
                list.Add(_titleToReturn);
            }
            return Task.FromResult<IReadOnlyList<Title>>(list);
        }

        public Task<Title?> GetByIdAsync(string id, CancellationToken ct = default)
        {
            if (_titleToReturn is not null && _titleToReturn.Id == id)
            {
                return Task.FromResult<Title?>(_titleToReturn);
            }
            return Task.FromResult<Title?>(null);
        }

    }
}
