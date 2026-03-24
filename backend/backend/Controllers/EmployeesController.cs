using Application.Common.Models;
using Application.DTOs.Employee;
using Application.Interfaces.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EmployeesController : ControllerBase
    {
        private readonly IEmployeeService _employeeService;

        public EmployeesController(IEmployeeService employeeService)
        {
            _employeeService = employeeService;
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] EmployeeCreateDto dto)
        {
            var id = await _employeeService.CreateAsync(dto);
            return Ok(ApiResponse<Guid>.SuccessResponse(id, "Employee created successfully."));
        }

        [HttpPut("{id:guid}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] EmployeeUpdateDto dto)
        {
            await _employeeService.UpdateAsync(id, dto);
            return Ok(ApiResponse<string>.SuccessResponse("Updated", "Employee updated successfully."));
        }

        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            await _employeeService.DeleteAsync(id);
            return Ok(ApiResponse<string>.SuccessResponse("Deleted", "Employee deleted successfully."));
        }

        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var result = await _employeeService.GetByIdAsync(id);
            return Ok(ApiResponse<EmployeeResponseDto>.SuccessResponse(result));
        }

        [HttpGet]
        public async Task<IActionResult> GetPaged(
            [FromQuery] PaginationFilter filter,
            [FromQuery] string? search,
            [FromQuery] Guid? departmentId)
        {
            var result = await _employeeService.GetPagedAsync(filter, search, departmentId);
            return Ok(ApiResponse<PaginatedResult<EmployeeResponseDto>>.SuccessResponse(result));
        }
    }
}
