using Application.Common.Models;
using Domain.Entities;

namespace Application.Interfaces.Repositories
{
    public interface IEmployeeRepository
    {
        Task<Guid> AddAsync(Employee employee);
        Task<int> UpdateAsync(Employee employee);
        Task<int> SoftDeleteAsync(Guid id);
        Task<Employee?> GetByIdAsync(Guid id);
        Task<PaginatedResult<Employee>> GetPagedAsync(PaginationFilter filter, string? search, Guid? departmentId);
        Task<bool> ExistsByEmailAsync(string email, Guid? excludeId = null);
    }
}

