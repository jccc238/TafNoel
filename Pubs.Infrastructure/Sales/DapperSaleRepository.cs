using System;
using System.Collections.Generic;
using System.Text;
using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Options;
using Pubs.Application.Sales;
using Pubs.Domain.Entities;
using Pubs.Infrastructure.Options;
using Pubs.Infrastructure.Shared;


namespace Pubs.Infrastructure.Sales
{
    internal class DapperSaleRepository : ISaleRepository
    {
        private readonly string _connectingString;

        public DapperSaleRepository(IOptions<DatabaseOptions> options)
        {
            DatabaseOptions databaseOptions = options.Value;
            _connectingString = databaseOptions.ConnectionString;
        }

        public async Task<IReadOnlyList<Sale>> GetByTitleIdAsync(string titleId, CancellationToken ct)
        {
            string sql = SqlResourceLoader.LoadSql("Pubs.Infrastructure.Sql.Sales_GetByTitleId.sql");
            using SqlConnection connection = new SqlConnection(_connectingString);
            await connection.OpenAsync(ct);

            CommandDefinition command = new CommandDefinition(sql, new { TitleId = titleId }, cancellationToken: ct);

            IEnumerable<SaleDBRow> rows = await connection.QueryAsync<SaleDBRow>(command);

            List<Sale> Sales = new List<Sale>();
            foreach (SaleDBRow row in rows)
            {
                Sales.Add(row.ToDomain());
            }
            return Sales;

        }
    }
}
