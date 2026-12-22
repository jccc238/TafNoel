using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Options;
using Pubs.Application.Titles;
using Pubs.Domain.Entities;
using Pubs.Infrastructure.Options;
using Pubs.Infrastructure.Shared;

namespace Pubs.Infrastructure.Titles
{
    internal class DapperTitleRepository : ITitleRepository
    {
        private readonly string _connectionString;

        public DapperTitleRepository(IOptions<DatabaseOptions> options)
        {
            DatabaseOptions databaseOptions = options.Value;
            _connectionString = databaseOptions.ConnectionString;
        }

        public async Task<IReadOnlyList<Title>> GetAllAsync(CancellationToken ct)
        {
            string sql = SqlResourceLoader.LoadSql("Pubs.Infrastructure.Sql.Titles_GetAll.sql");

            using SqlConnection connection = new SqlConnection(_connectionString);
            await connection.OpenAsync(ct);

            CommandDefinition command = new CommandDefinition(sql, cancellationToken: ct);
            IEnumerable<TitleDBRow> rows = await connection.QueryAsync<TitleDBRow>(command);

            List<Title> titles = new List<Title>();
            foreach (TitleDBRow row in rows)
            {
                titles.Add(row.ToDomain());
            }

            return titles;
        }

        public async Task<Title?> GetByIdAsync(string id, CancellationToken ct)
        {
            string sql = SqlResourceLoader.LoadSql("Pubs.Infrastructure.Sql.Titles_GetById.sql");

            using SqlConnection connection = new SqlConnection(_connectionString);
            await connection.OpenAsync(ct);

            CommandDefinition command = new CommandDefinition(
                sql,
                new { Id = id },
                cancellationToken: ct);

            TitleDBRow? row = await connection.QuerySingleOrDefaultAsync<TitleDBRow>(command);

            if (row == null)
            {
                return null;
            }

            Title domainTitle = row.ToDomain();
            return domainTitle;
        }
    }
}