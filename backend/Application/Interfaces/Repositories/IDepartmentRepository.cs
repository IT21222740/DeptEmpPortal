using Application.Common.Models;
using Domain.Entities;

namespace Application.Interfaces.Repositories
{
    public interface IDepartmentRepository
    {
        Task<Guid> AddAsync(Department department);
        Task<int> UpdateAsync(Department department);
        Task<int> SoftDeleteAsync(Guid id);
        Task<Department?> GetByIdAsync(Guid id);
        Task<Department?> GetByCodeAsync(string departmentCode);
        Task<PaginatedResult<Department>> GetPagedAsync(PaginationFilter filter, string? search);
        Task<bool> ExistsByCodeAsync(string departmentCode, Guid? excludeId = null);
    }
}
