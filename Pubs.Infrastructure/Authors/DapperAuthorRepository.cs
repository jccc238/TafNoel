using System;
using System.Collections.Generic;
using System.Text;
using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Options;
using Pubs.Application.Authors;
using Pubs.Domain.Entities;
using Pubs.Infrastructure.Options;
using Pubs.Infrastructure.Shared;


namespace Pubs.Infrastructure.Authors
{
    internal class DapperAuthorRepository: IAuthorRepository
    {
        private readonly string _connectingString;

        public DapperAuthorRepository(IOptions<DatabaseOptions> options)
        {
            DatabaseOptions databaseOptions = options.Value;
            _connectingString = databaseOptions.ConnectionString;
        }

        public async Task<IReadOnlyList<Author>>GetByTitleIdAsync(string titleId,CancellationToken ct)
        {
            string sql=SqlResourceLoader.LoadSql("Pubs.Infrastructure.Sql.Authors_GetByTitleId.sql");
            using SqlConnection connection = new SqlConnection(_connectingString);
            await connection.OpenAsync(ct);

            CommandDefinition command = new CommandDefinition(sql, new {TitleId= titleId }, cancellationToken: ct);

            IEnumerable<AuthorDBRow> rows = await connection.QueryAsync<AuthorDBRow>(command);

            List<Author> authors = new List<Author>();
            foreach(AuthorDBRow row in rows)
            {
               authors.Add(row.ToDomain());
            }
            return authors;
            
        }
    }
}
