using Application.Common.Exceptions;
using Application.Common.Models;
using Application.DTOs.Employee;
using Application.Interfaces.Repositories;
using Application.Interfaces.Services;
using Domain.Entities;

namespace Application.Services
{
    public class EmployeeService : IEmployeeService
    {
        private readonly IEmployeeRepository _employeeRepository;
        private readonly IDepartmentRepository _departmentRepository;

        public EmployeeService(
            IEmployeeRepository employeeRepository,
            IDepartmentRepository departmentRepository)
        {
            _employeeRepository = employeeRepository;
            _departmentRepository = departmentRepository;
        }

        public async Task<Guid> CreateAsync(EmployeeCreateDto dto)
        {
            await ValidateAsync(dto.FirstName, dto.LastName, dto.EmailAddress, dto.DateOfBirth, dto.Salary, dto.DepartmentId);

            if (await _employeeRepository.ExistsByEmailAsync(dto.EmailAddress))
                throw new ValidationException("Email address already exists.", new List<string> { "Email address already exists." });

            var entity = new Employee
            {
                Id = Guid.NewGuid(),
                FirstName = dto.FirstName.Trim(),
                LastName = dto.LastName.Trim(),
                EmailAddress = dto.EmailAddress.Trim(),
                DateOfBirth = dto.DateOfBirth,
                Salary = dto.Salary,
                DepartmentId = dto.DepartmentId,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };

            return await _employeeRepository.AddAsync(entity);
        }

        public async Task UpdateAsync(Guid id, EmployeeUpdateDto dto)
        {
            await ValidateAsync(dto.FirstName, dto.LastName, dto.EmailAddress, dto.DateOfBirth, dto.Salary, dto.DepartmentId);

            var existing = await _employeeRepository.GetByIdAsync(id);
            if (existing == null)
                throw new NotFoundException("Employee not found.");

            if (await _employeeRepository.ExistsByEmailAsync(dto.EmailAddress, id))
                throw new ValidationException("Email address already exists", new List<string> { "Email address already exists." });

            existing.FirstName = dto.FirstName.Trim();
            existing.LastName = dto.LastName.Trim();
            existing.EmailAddress = dto.EmailAddress.Trim();
            existing.DateOfBirth = dto.DateOfBirth;
            existing.Salary = dto.Salary;
            existing.DepartmentId = dto.DepartmentId;
            existing.UpdatedAt = DateTime.UtcNow;

            await _employeeRepository.UpdateAsync(existing);
        }

        public async Task DeleteAsync(Guid id)
        {
            var affectedRows = await _employeeRepository.SoftDeleteAsync(id);
            if (affectedRows == 0)
                throw new NotFoundException("Employee not found or already deleted.");
        }

        public async Task<EmployeeResponseDto> GetByIdAsync(Guid id)
        {
            var entity = await _employeeRepository.GetByIdAsync(id);
            if (entity == null)
                throw new NotFoundException("Employee not found.");

            return MapToDto(entity);
        }

        public async Task<PaginatedResult<EmployeeResponseDto>> GetPagedAsync(PaginationFilter filter, string? search, Guid? departmentId)
        {
            var result = await _employeeRepository.GetPagedAsync(filter, search, departmentId);

            return new PaginatedResult<EmployeeResponseDto>
            {
                Items = result.Items.Select(MapToDto),
                PageNumber = result.PageNumber,
                PageSize = result.PageSize,
                TotalRecords = result.TotalRecords
            };
        }

        private async Task ValidateAsync(string firstName, string lastName, string email, DateTime dob, decimal salary, Guid departmentId)
        {
            var errors = new List<string>();

            if (string.IsNullOrWhiteSpace(firstName))
                errors.Add("First name is required.");

            if (string.IsNullOrWhiteSpace(lastName))
                errors.Add("Last name is required.");

            if (string.IsNullOrWhiteSpace(email))
                errors.Add("Email address is required.");

            if (!string.IsNullOrWhiteSpace(email) && !email.Contains("@"))
                errors.Add("Email address is invalid.");

            if (dob >= DateTime.Today)
                errors.Add("Date of birth must be a past date.");

            if (salary <= 0)
                errors.Add("Salary must be greater than zero.");

            var department = await _departmentRepository.GetByIdAsync(departmentId);
            if (department == null || !department.IsActive)
                errors.Add("Selected department is invalid.");

            if (errors.Any())
                throw new ValidationException("Validation failed.", errors);
        }

        private static EmployeeResponseDto MapToDto(Employee entity)
        {
            return new EmployeeResponseDto
            {
                Id = entity.Id,
                FirstName = entity.FirstName,
                LastName = entity.LastName,
                EmailAddress = entity.EmailAddress,
                DateOfBirth = entity.DateOfBirth,
                Age = entity.Age,
                Salary = entity.Salary,
                DepartmentId = entity.DepartmentId,
                DepartmentName = entity.DepartmentName,
                IsActive = entity.IsActive
            };
        }
    }
}

