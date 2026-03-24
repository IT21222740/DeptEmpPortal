using Application.Common.Models;
using Application.DTOs.Employee;

namespace Application.Interfaces.Services
{
    public interface IEmployeeService
    {
        Task<Guid> CreateAsync(EmployeeCreateDto dto);
        Task UpdateAsync(Guid id, EmployeeUpdateDto dto);
        Task DeleteAsync(Guid id);
        Task<EmployeeResponseDto> GetByIdAsync(Guid id);
        Task<PaginatedResult<EmployeeResponseDto>> GetPagedAsync(PaginationFilter filter, string? search, Guid? departmentId);
    }
}
