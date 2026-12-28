using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using EmployeeManagementSystem.DTOs;
using EmployeeManagementSystem.Services;

namespace EmployeeManagementSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]   // لازم تسجيل دخول
    public class EmployeesController : ControllerBase
    {
        private readonly IEmployeeService _service;

        public EmployeesController(IEmployeeService service)
        {
            _service = service;
        }

        // GET: api/Employees
        [HttpGet]
        [ProducesResponseType(typeof(PagedResult<EmployeeResponseDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAllEmployees([FromQuery] EmployeeQueryParameters parameters)
        {
            return Ok(await _service.GetAllAsync(parameters));
        }

        // GET: api/Employees/3
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(EmployeeResponseDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetEmployeeById(int id)
        {
            var employee = await _service.GetByIdAsync(id);
            return employee == null ? NotFound() : Ok(employee);
        }

        // POST: api/Employees
        [HttpPost]
        [Authorize(Roles = "Admin")]
        [ProducesResponseType(typeof(EmployeeResponseDto), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public async Task<IActionResult> AddEmployee(CreateEmployeeDto dto)
        {
            if (dto.DepartmentId.HasValue && !await _service.DepartmentExistsAsync(dto.DepartmentId.Value))
            {
                return BadRequest("Department not found");
            }

            if (await _service.EmailExistsAsync(dto.Email))
            {
                return Conflict("Email already exists");
            }

            var employee = await _service.CreateAsync(dto);
            return CreatedAtAction(nameof(GetEmployeeById), new { id = employee.Id }, employee);
        }

        // PUT: api/Employees/3
        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        [ProducesResponseType(typeof(EmployeeResponseDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> UpdateEmployee(int id, UpdateEmployeeDto dto)
        {
            if (dto.DepartmentId.HasValue && !await _service.DepartmentExistsAsync(dto.DepartmentId.Value))
            {
                return BadRequest("Department not found");
            }

            if (await _service.EmailExistsAsync(dto.Email, id))
            {
                return Conflict("Email already exists");
            }

            var employee = await _service.UpdateAsync(id, dto);
            return employee == null ? NotFound() : Ok(employee);
        }

        // DELETE: api/Employees/3
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> DeleteEmployee(int id)
        {
            return await _service.DeleteAsync(id) ? NoContent() : NotFound();
        }
    }
}