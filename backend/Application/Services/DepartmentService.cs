using Application.Common.Exceptions;
using Application.Common.Models;
using Application.DTOs.Department;
using Application.Interfaces.Repositories;
using Application.Interfaces.Services;
using Domain.Entities;

namespace Application.Services
{
    public class DepartmentService : IDepartmentService
    {
        private readonly IDepartmentRepository _departmentRepository;

        public DepartmentService(IDepartmentRepository departmentRepository)
        {
            _departmentRepository = departmentRepository;
        }

        public async Task<Guid> CreateAsync(DepartmentCreateDto dto)
        {
            Validate(dto.DepartmentCode, dto.DepartmentName);

            if (await _departmentRepository.ExistsByCodeAsync(dto.DepartmentCode))
                throw new ValidationException("Department code already exists", new List<string> { "Department code already exists." });

            var entity = new Department
            {
                Id = Guid.NewGuid(),
                DepartmentCode = dto.DepartmentCode.Trim(),
                DepartmentName = dto.DepartmentName.Trim(),
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };

            return await _departmentRepository.AddAsync(entity);
        }

        public async Task UpdateAsync(Guid id, DepartmentUpdateDto dto)
        {
            Validate(dto.DepartmentCode, dto.DepartmentName);

            var existing = await _departmentRepository.GetByIdAsync(id);
            if (existing == null)
                throw new NotFoundException("Department not found.");

            if (await _departmentRepository.ExistsByCodeAsync(dto.DepartmentCode, id))
                throw new ValidationException("Department code already exists.", new List<string> { "Department code already exists." });

            existing.DepartmentCode = dto.DepartmentCode.Trim();
            existing.DepartmentName = dto.DepartmentName.Trim();
            existing.UpdatedAt = DateTime.UtcNow;

            await _departmentRepository.UpdateAsync(existing);
        }

        public async Task DeleteAsync(Guid id)
        {
            var affectedRows = await _departmentRepository.SoftDeleteAsync(id);
            if (affectedRows == 0)
                throw new NotFoundException("Department not found or already deleted.");
        }

        public async Task<DepartmentResponseDto> GetByIdAsync(Guid id)
        {
            var entity = await _departmentRepository.GetByIdAsync(id);
            if (entity == null)
                throw new NotFoundException("Department not found.");

            return new DepartmentResponseDto
            {
                Id = entity.Id,
                DepartmentCode = entity.DepartmentCode,
                DepartmentName = entity.DepartmentName,
                IsActive = entity.IsActive
            };
        }

        public async Task<PaginatedResult<DepartmentResponseDto>> GetPagedAsync(PaginationFilter filter, string? search)
        {
            var result = await _departmentRepository.GetPagedAsync(filter, search);

            return new PaginatedResult<DepartmentResponseDto>
            {
                Items = result.Items.Select(x => new DepartmentResponseDto
                {
                    Id = x.Id,
                    DepartmentCode = x.DepartmentCode,
                    DepartmentName = x.DepartmentName,
                    IsActive = x.IsActive
                }),
                PageNumber = result.PageNumber,
                PageSize = result.PageSize,
                TotalRecords = result.TotalRecords
            };
        }

        private static void Validate(string code, string name)
        {
            var errors = new List<string>();

            if (string.IsNullOrWhiteSpace(code))
                errors.Add("Department code is required.");

            if (string.IsNullOrWhiteSpace(name))
                errors.Add("Department name is required.");

            if (errors.Any())
                throw new ValidationException("Validation failed.", errors);
        }
    }
}
