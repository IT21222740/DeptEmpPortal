using Application.Common.Models;
using Application.DTOs.Department;
using Application.Interfaces.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DepartmentsController : ControllerBase
    {
        private readonly IDepartmentService _departmentService;

        public DepartmentsController(IDepartmentService departmentService)
        {
            _departmentService = departmentService;
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] DepartmentCreateDto dto)
        {
            var id = await _departmentService.CreateAsync(dto);
            return Ok(ApiResponse<Guid>.SuccessResponse(id, "Department created successfully."));
        }

        [HttpPut("{id:guid}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] DepartmentUpdateDto dto)
        {
            await _departmentService.UpdateAsync(id, dto);
            return Ok(ApiResponse<string>.SuccessResponse("Updated", "Department updated successfully."));
        }

        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            await _departmentService.DeleteAsync(id);
            return Ok(ApiResponse<string>.SuccessResponse("Deleted", "Department deleted successfully."));
        }

        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var result = await _departmentService.GetByIdAsync(id);
            return Ok(ApiResponse<DepartmentResponseDto>.SuccessResponse(result));
        }

        [HttpGet]
        public async Task<IActionResult> GetPaged([FromQuery] PaginationFilter filter, [FromQuery] string? search)
        {
            var result = await _departmentService.GetPagedAsync(filter, search);
            return Ok(ApiResponse<PaginatedResult<DepartmentResponseDto>>.SuccessResponse(result));
        }
    }
}
