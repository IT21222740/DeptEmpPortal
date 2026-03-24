using Application.Common.Models;
using Application.Interfaces.Common;
using Application.Interfaces.Repositories;
using Domain.Entities;
using Infra.Utilities;
using Microsoft.Data.SqlClient;
using System.Data;

namespace Infra.Repositories
{
    public class DepartmentRepository : IDepartmentRepository
    {
        private readonly IConnectionFactory _connectionFactory;

        public DepartmentRepository(IConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        public async Task<Guid> AddAsync(Department department)
        {
            const string sql = @"
                INSERT INTO Departments (Id, DepartmentCode, DepartmentName, IsActive, CreatedAt)
                VALUES (@Id, @DepartmentCode, @DepartmentName, @IsActive, @CreatedAt);";

            using var connection = _connectionFactory.GetConnection();

            await SqlHelper.ExecuteNonQueryAsync(connection, sql,
                CommandType.Text,
                new SqlParameter("@Id", department.Id),
                new SqlParameter("@DepartmentCode", department.DepartmentCode),
                new SqlParameter("@DepartmentName", department.DepartmentName),
                new SqlParameter("@IsActive", department.IsActive),
                new SqlParameter("@CreatedAt", department.CreatedAt));

            return department.Id;
        }

        public async Task<int> UpdateAsync(Department department)
        {
            const string sql = @"
                UPDATE Departments
                SET DepartmentCode = @DepartmentCode,
                    DepartmentName = @DepartmentName,
                    UpdatedAt = @UpdatedAt
                WHERE Id = @Id AND IsActive = 1;";

            using var connection = _connectionFactory.GetConnection();

            return await SqlHelper.ExecuteNonQueryAsync(connection, sql,
                CommandType.Text,
                new SqlParameter("@Id", department.Id),
                new SqlParameter("@DepartmentCode", department.DepartmentCode),
                new SqlParameter("@DepartmentName", department.DepartmentName),
                new SqlParameter("@UpdatedAt", department.UpdatedAt ?? (object)DBNull.Value));
        }

        public async Task<int> SoftDeleteAsync(Guid id)
        {
            const string sql = @"
                UPDATE Departments
                SET IsActive = 0,
                    UpdatedAt = @UpdatedAt
                WHERE Id = @Id AND IsActive = 1;";

            using var connection = _connectionFactory.GetConnection();

            return await SqlHelper.ExecuteNonQueryAsync(connection, sql,
                CommandType.Text,
                new SqlParameter("@Id", id),
                new SqlParameter("@UpdatedAt", DateTime.UtcNow));
        }

        public async Task<Department?> GetByIdAsync(Guid id)
        {
            const string sql = @"
                SELECT Id, DepartmentCode, DepartmentName, IsActive, CreatedAt, UpdatedAt
                FROM Departments
                WHERE Id = @Id;";

            using var connection = _connectionFactory.GetConnection();

            return await SqlHelper.ExecuteReaderSingleAsync(connection, sql, MapDepartment,
                CommandType.Text,
                new SqlParameter("@Id", id));
        }

        public async Task<Department?> GetByCodeAsync(string departmentCode)
        {
            const string sql = @"
                SELECT Id, DepartmentCode, DepartmentName, IsActive, CreatedAt, UpdatedAt
                FROM Departments
                WHERE DepartmentCode = @DepartmentCode;";

            using var connection = _connectionFactory.GetConnection();

            return await SqlHelper.ExecuteReaderSingleAsync(connection, sql, MapDepartment,
                CommandType.Text,
                new SqlParameter("@DepartmentCode", departmentCode));
        }

        public async Task<bool> ExistsByCodeAsync(string departmentCode, Guid? excludeId = null)
        {
            const string sql = @"
                SELECT COUNT(1)
                FROM Departments
                WHERE DepartmentCode = @DepartmentCode
                  AND (@ExcludeId IS NULL OR Id <> @ExcludeId);";

            using var connection = _connectionFactory.GetConnection();

            var result = await SqlHelper.ExecuteScalarAsync(connection, sql,
                CommandType.Text,
                new SqlParameter("@DepartmentCode", departmentCode),
                new SqlParameter("@ExcludeId", excludeId ?? (object)DBNull.Value));

            return Convert.ToInt32(result) > 0;
        }

        public async Task<PaginatedResult<Department>> GetPagedAsync(PaginationFilter filter, string? search)
        {
            filter.Normalize();

            var whereClause = @"
                WHERE (@IsActive IS NULL OR IsActive = @IsActive)
                  AND (@Search IS NULL OR DepartmentCode LIKE '%' + @Search + '%' OR DepartmentName LIKE '%' + @Search + '%')";

            var dataSql = $@"
                SELECT Id, DepartmentCode, DepartmentName, IsActive, CreatedAt, UpdatedAt
                FROM Departments
                {whereClause}
                ORDER BY CreatedAt DESC
                OFFSET @Offset ROWS FETCH NEXT @PageSize ROWS ONLY;";

            var countSql = $@"
                SELECT COUNT(1)
                FROM Departments
                {whereClause};";

            using var connection = _connectionFactory.GetConnection();

            var items = await SqlHelper.ExecuteReaderListAsync(connection, dataSql, MapDepartment,
                CommandType.Text,
                new SqlParameter("@IsActive", filter.IsActive.HasValue ? filter.IsActive.Value : (object)DBNull.Value),
                new SqlParameter("@Search", string.IsNullOrWhiteSpace(search) ? DBNull.Value : search),
                new SqlParameter("@Offset", (filter.PageNumber - 1) * filter.PageSize),
                new SqlParameter("@PageSize", filter.PageSize));

            var totalObj = await SqlHelper.ExecuteScalarAsync(connection, countSql,
                CommandType.Text,
                new SqlParameter("@IsActive", filter.IsActive.HasValue ? filter.IsActive.Value : (object)DBNull.Value),
                new SqlParameter("@Search", string.IsNullOrWhiteSpace(search) ? DBNull.Value : search));

            return new PaginatedResult<Department>
            {
                Items = items,
                PageNumber = filter.PageNumber,
                PageSize = filter.PageSize,
                TotalRecords = Convert.ToInt32(totalObj)
            };
        }

        private static Department MapDepartment(SqlDataReader reader)
        {
            return new Department
            {
                Id = reader.GetGuid(reader.GetOrdinal("Id")),
                DepartmentCode = reader["DepartmentCode"].ToString() ?? string.Empty,
                DepartmentName = reader["DepartmentName"].ToString() ?? string.Empty,
                IsActive = Convert.ToBoolean(reader["IsActive"]),
                CreatedAt = Convert.ToDateTime(reader["CreatedAt"]),
                UpdatedAt = reader["UpdatedAt"] == DBNull.Value ? null : Convert.ToDateTime(reader["UpdatedAt"])
            };
        }
    }

}
