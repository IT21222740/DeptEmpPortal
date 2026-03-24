using Application.Common.Models;
using Application.Interfaces.Common;
using Application.Interfaces.Repositories;
using Domain.Entities;
using Infra.Utilities;
using Microsoft.Data.SqlClient;
using System.Data;

namespace Infra.Repositories
{
    public class EmployeeRepository : IEmployeeRepository
    {
        private readonly IConnectionFactory _connectionFactory;

        public EmployeeRepository(IConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        public async Task<Guid> AddAsync(Employee employee)
        {
            const string sql = @"
                INSERT INTO Employees
                (
                    Id, FirstName, LastName, EmailAddress, DateOfBirth, Salary,
                    DepartmentId, IsActive, CreatedAt
                )
                VALUES
                (
                    @Id, @FirstName, @LastName, @EmailAddress, @DateOfBirth, @Salary,
                    @DepartmentId, @IsActive, @CreatedAt
                );";

            using var connection = _connectionFactory.GetConnection();

            await SqlHelper.ExecuteNonQueryAsync(connection, sql,
                CommandType.Text,
                new SqlParameter("@Id", employee.Id),
                new SqlParameter("@FirstName", employee.FirstName),
                new SqlParameter("@LastName", employee.LastName),
                new SqlParameter("@EmailAddress", employee.EmailAddress),
                new SqlParameter("@DateOfBirth", employee.DateOfBirth),
                new SqlParameter("@Salary", employee.Salary),
                new SqlParameter("@DepartmentId", employee.DepartmentId),
                new SqlParameter("@IsActive", employee.IsActive),
                new SqlParameter("@CreatedAt", employee.CreatedAt));

            return employee.Id;
        }

        public async Task<int> UpdateAsync(Employee employee)
        {
            const string sql = @"
                UPDATE Employees
                SET FirstName = @FirstName,
                    LastName = @LastName,
                    EmailAddress = @EmailAddress,
                    DateOfBirth = @DateOfBirth,
                    Salary = @Salary,
                    DepartmentId = @DepartmentId,
                    UpdatedAt = @UpdatedAt
                WHERE Id = @Id AND IsActive = 1;";

            using var connection = _connectionFactory.GetConnection();

            return await SqlHelper.ExecuteNonQueryAsync(connection, sql,
                CommandType.Text,
                new SqlParameter("@Id", employee.Id),
                new SqlParameter("@FirstName", employee.FirstName),
                new SqlParameter("@LastName", employee.LastName),
                new SqlParameter("@EmailAddress", employee.EmailAddress),
                new SqlParameter("@DateOfBirth", employee.DateOfBirth),
                new SqlParameter("@Salary", employee.Salary),
                new SqlParameter("@DepartmentId", employee.DepartmentId),
                new SqlParameter("@UpdatedAt", employee.UpdatedAt ?? (object)DBNull.Value));
        }

        public async Task<int> SoftDeleteAsync(Guid id)
        {
            const string sql = @"
                UPDATE Employees
                SET IsActive = 0,
                    UpdatedAt = @UpdatedAt
                WHERE Id = @Id AND IsActive = 1;";

            using var connection = _connectionFactory.GetConnection();

            return await SqlHelper.ExecuteNonQueryAsync(connection, sql,
                CommandType.Text,
                new SqlParameter("@Id", id),
                new SqlParameter("@UpdatedAt", DateTime.UtcNow));
        }

        public async Task<Employee?> GetByIdAsync(Guid id)
        {
            const string sql = @"
                SELECT 
                    e.Id, e.FirstName, e.LastName, e.EmailAddress, e.DateOfBirth,
                    e.Salary, e.DepartmentId, e.IsActive, e.CreatedAt, e.UpdatedAt,
                    d.DepartmentName
                FROM Employees e
                INNER JOIN Departments d ON d.Id = e.DepartmentId
                WHERE e.Id = @Id;";

            using var connection = _connectionFactory.GetConnection();

            return await SqlHelper.ExecuteReaderSingleAsync(connection, sql, MapEmployee,
                CommandType.Text,
                new SqlParameter("@Id", id));
        }

        public async Task<bool> ExistsByEmailAsync(string email, Guid? excludeId = null)
        {
            const string sql = @"
                SELECT COUNT(1)
                FROM Employees
                WHERE EmailAddress = @EmailAddress
                  AND (@ExcludeId IS NULL OR Id <> @ExcludeId);";

            using var connection = _connectionFactory.GetConnection();

            var result = await SqlHelper.ExecuteScalarAsync(connection, sql,
                CommandType.Text,
                new SqlParameter("@EmailAddress", email),
                new SqlParameter("@ExcludeId", excludeId ?? (object)DBNull.Value));

            return Convert.ToInt32(result) > 0;
        }

        public async Task<PaginatedResult<Employee>> GetPagedAsync(PaginationFilter filter, string? search, Guid? departmentId)
        {
            filter.Normalize();

            var whereClause = @"
                WHERE (@IsActive IS NULL OR e.IsActive = @IsActive)
                  AND (@DepartmentId IS NULL OR e.DepartmentId = @DepartmentId)
                  AND (
                        @Search IS NULL
                        OR e.FirstName LIKE '%' + @Search + '%'
                        OR e.LastName LIKE '%' + @Search + '%'
                        OR e.EmailAddress LIKE '%' + @Search + '%'
                      )";

            var dataSql = $@"
                SELECT 
                    e.Id, e.FirstName, e.LastName, e.EmailAddress, e.DateOfBirth,
                    e.Salary, e.DepartmentId, e.IsActive, e.CreatedAt, e.UpdatedAt,
                    d.DepartmentName
                FROM Employees e
                INNER JOIN Departments d ON d.Id = e.DepartmentId
                {whereClause}
                ORDER BY e.CreatedAt DESC
                OFFSET @Offset ROWS FETCH NEXT @PageSize ROWS ONLY;";

            var countSql = $@"
                SELECT COUNT(1)
                FROM Employees e
                {whereClause};";

            using var connection = _connectionFactory.GetConnection();

            var parameters = new[]
            {
                new SqlParameter("@IsActive", filter.IsActive.HasValue ? filter.IsActive.Value : (object)DBNull.Value),
                new SqlParameter("@DepartmentId", departmentId ?? (object)DBNull.Value),
                new SqlParameter("@Search", string.IsNullOrWhiteSpace(search) ? DBNull.Value : search),
                new SqlParameter("@Offset", (filter.PageNumber - 1) * filter.PageSize),
                new SqlParameter("@PageSize", filter.PageSize)
            };

            var items = await SqlHelper.ExecuteReaderListAsync(connection, dataSql, MapEmployee, CommandType.Text, parameters);

            var totalObj = await SqlHelper.ExecuteScalarAsync(connection, countSql,
                CommandType.Text,
                new SqlParameter("@IsActive", filter.IsActive.HasValue ? filter.IsActive.Value : (object)DBNull.Value),
                new SqlParameter("@DepartmentId", departmentId ?? (object)DBNull.Value),
                new SqlParameter("@Search", string.IsNullOrWhiteSpace(search) ? DBNull.Value : search));

            return new PaginatedResult<Employee>
            {
                Items = items,
                PageNumber = filter.PageNumber,
                PageSize = filter.PageSize,
                TotalRecords = Convert.ToInt32(totalObj)
            };
        }

        private static Employee MapEmployee(SqlDataReader reader)
        {
            return new Employee
            {
                Id = reader.GetGuid(reader.GetOrdinal("Id")),
                FirstName = reader["FirstName"].ToString() ?? string.Empty,
                LastName = reader["LastName"].ToString() ?? string.Empty,
                EmailAddress = reader["EmailAddress"].ToString() ?? string.Empty,
                DateOfBirth = Convert.ToDateTime(reader["DateOfBirth"]),
                Salary = Convert.ToDecimal(reader["Salary"]),
                DepartmentId = reader.GetGuid(reader.GetOrdinal("DepartmentId")),
                DepartmentName = reader["DepartmentName"].ToString() ?? string.Empty,
                IsActive = Convert.ToBoolean(reader["IsActive"]),
                CreatedAt = Convert.ToDateTime(reader["CreatedAt"]),
                UpdatedAt = reader["UpdatedAt"] == DBNull.Value ? null : Convert.ToDateTime(reader["UpdatedAt"])
            };
        }
    }

}
