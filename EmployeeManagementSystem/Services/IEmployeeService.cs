using EmployeeManagementSystem.DTOs;

namespace EmployeeManagementSystem.Services
{
    public interface IEmployeeService
    {
        Task<PagedResult<EmployeeResponseDto>> GetAllAsync(EmployeeQueryParameters p);
        Task<EmployeeResponseDto?> GetByIdAsync(int id);
        Task<EmployeeResponseDto> CreateAsync(CreateEmployeeDto dto);
        Task<EmployeeResponseDto?> UpdateAsync(int id, UpdateEmployeeDto dto);
        Task<bool> DeleteAsync(int id);
        Task<bool> DepartmentExistsAsync(int departmentId);
        Task<bool> EmailExistsAsync(string email, int? excludeId = null);
    }
}