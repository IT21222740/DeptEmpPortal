using Application.Common.Models;
using Application.DTOs.Department;

namespace Application.Interfaces.Services
{
    public interface IDepartmentService
    {
        Task<Guid> CreateAsync(DepartmentCreateDto dto);
        Task UpdateAsync(Guid id, DepartmentUpdateDto dto);
        Task DeleteAsync(Guid id);
        Task<DepartmentResponseDto> GetByIdAsync(Guid id);
        Task<PaginatedResult<DepartmentResponseDto>> GetPagedAsync(PaginationFilter filter, string? search);
    }
}
