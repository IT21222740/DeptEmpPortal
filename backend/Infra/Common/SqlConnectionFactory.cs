using Application.Interfaces.Common;
using Microsoft.Data.SqlClient;
using System.Data;

namespace Infra.common
{
    public class SqlConnectionFactory: IConnectionFactory
    {
        private readonly string _connectionString;

        public SqlConnectionFactory(string connectionString)
        {
            _connectionString = connectionString;
        }

        public IDbConnection GetConnection() => new SqlConnection(_connectionString);
    }
}
