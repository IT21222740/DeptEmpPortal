using Microsoft.Data.SqlClient;
using System.Data;

namespace Infra.Utilities
{
    public static class SqlHelper
    {
        /// <summary>
        /// Executes INSERT, UPDATE, DELETE (non-query commands)
        /// Returns number of affected rows
        /// </summary>
        public static async Task<int> ExecuteNonQueryAsync(
            IDbConnection connection,
            string sql,
            CommandType commandType = CommandType.Text,
            params SqlParameter[] parameters)
        {
            using var command = CreateCommand(connection, sql, commandType, parameters);
            EnsureOpen(connection);
            return await ((SqlCommand)command).ExecuteNonQueryAsync();
        }

        /// <summary>
        /// Executes a query that returns a single value (e.g., COUNT, SCOPE_IDENTITY)
        /// </summary>
        public static async Task<object?> ExecuteScalarAsync(
            IDbConnection connection,
            string sql,
            CommandType commandType = CommandType.Text,
            params SqlParameter[] parameters)
        {
            using var command = CreateCommand(connection, sql, commandType, parameters);
            EnsureOpen(connection);
            return await ((SqlCommand)command).ExecuteScalarAsync();
        }

        /// <summary>
        /// Executes a query and maps a single row to a model
        /// Returns default if no record found
        /// </summary>
        public static async Task<T?> ExecuteReaderSingleAsync<T>(
            IDbConnection connection,
            string sql,
            Func<SqlDataReader, T> map,
            CommandType commandType = CommandType.Text,
            params SqlParameter[] parameters)
        {
            using var command = CreateCommand(connection, sql, commandType, parameters);
            EnsureOpen(connection);

            using var reader = await ((SqlCommand)command).ExecuteReaderAsync();
            if (await reader.ReadAsync())
                return map(reader);

            return default;
        }

        /// <summary>
        /// Executes a query and maps multiple rows to a list
        /// </summary>
        public static async Task<List<T>> ExecuteReaderListAsync<T>(
            IDbConnection connection,
            string sql,
            Func<SqlDataReader, T> map,
            CommandType commandType = CommandType.Text,
            params SqlParameter[] parameters)
        {
            var result = new List<T>();

            using var command = CreateCommand(connection, sql, commandType, parameters);
            EnsureOpen(connection);

            using var reader = await ((SqlCommand)command).ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                result.Add(map(reader));
            }

            return result;
        }

        /// <summary>
        /// Creates and configures a database command
        /// </summary>
        private static IDbCommand CreateCommand(
            IDbConnection connection,
            string sql,
            CommandType commandType,
            params SqlParameter[] parameters)
        {
            var command = connection.CreateCommand();
            command.CommandText = sql;
            command.CommandType = commandType;

            if (parameters != null)
            {
                foreach (var parameter in parameters)
                    command.Parameters.Add(parameter);
            }

            return command;
        }

        /// <summary>
        /// Ensures the database connection is open
        /// </summary>
        private static void EnsureOpen(IDbConnection connection)
        {
            if (connection.State != ConnectionState.Open)
                connection.Open();
        }
    }
}
