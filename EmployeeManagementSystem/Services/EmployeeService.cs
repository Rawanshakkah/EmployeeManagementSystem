using Microsoft.EntityFrameworkCore;
using EmployeeManagementSystem.Data;
using EmployeeManagementSystem.DTOs;
using EmployeeManagementSystem.Models;

namespace EmployeeManagementSystem.Services
{
    public class EmployeeService : IEmployeeService
    {
        private readonly AppDbContext _context;

        public EmployeeService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<PagedResult<EmployeeResponseDto>> GetAllAsync(EmployeeQueryParameters p)
        {
            var query = Query();

            // البحث
            if (!string.IsNullOrWhiteSpace(p.Search))
            {
                var term = p.Search.Trim();
                query = query.Where(e => e.FirstName.Contains(term)
                                      || e.LastName.Contains(term)
                                      || e.Email.Contains(term));
            }

            // الفلترة
            if (p.DepartmentId.HasValue)
            {
                query = query.Where(e => e.DepartmentId == p.DepartmentId);
            }

            // العدد الكلي قبل التقسيم لصفحات
            var totalCount = await query.CountAsync();

            // الترتيب
            var sorted = p.SortBy?.ToLower() switch
            {
                "name" => p.Descending
                    ? query.OrderByDescending(e => e.FirstName)
                    : query.OrderBy(e => e.FirstName),
                "salary" => p.Descending
                    ? query.OrderByDescending(e => e.Salary)
                    : query.OrderBy(e => e.Salary),
                _ => p.Descending
                    ? query.OrderByDescending(e => e.Id)
                    : query.OrderBy(e => e.Id)
            };

            // Pagination
            var items = await sorted
                .ThenBy(e => e.Id)
                .Skip((p.Page - 1) * p.PageSize)
                .Take(p.PageSize)
                .ToListAsync();

            return new PagedResult<EmployeeResponseDto>
            {
                Items = items,
                Page = p.Page,
                PageSize = p.PageSize,
                TotalCount = totalCount
            };
        }

        public async Task<EmployeeResponseDto?> GetByIdAsync(int id)
        {
            return await Query().FirstOrDefaultAsync(e => e.Id == id);
        }

        public async Task<bool> DepartmentExistsAsync(int departmentId)
        {
            return await _context.Departments.AnyAsync(d => d.Id == departmentId);
        }

        // excludeId: عشان الموظف ما يتعارض مع إيميله هو وقت التعديل
        public async Task<bool> EmailExistsAsync(string email, int? excludeId = null)
        {
            return await _context.Employees
                .AnyAsync(e => e.Email == email && e.Id != excludeId);
        }

        public async Task<EmployeeResponseDto> CreateAsync(CreateEmployeeDto dto)
        {
            var employee = new Employee
            {
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                Email = dto.Email,
                Salary = dto.Salary,
                DepartmentId = dto.DepartmentId
            };

            _context.Employees.Add(employee);
            await _context.SaveChangesAsync();

            return (await GetByIdAsync(employee.Id))!;
        }

        public async Task<EmployeeResponseDto?> UpdateAsync(int id, UpdateEmployeeDto dto)
        {
            var employee = await _context.Employees.FindAsync(id);
            if (employee == null) return null;

            employee.FirstName = dto.FirstName;
            employee.LastName = dto.LastName;
            employee.Email = dto.Email;
            employee.Salary = dto.Salary;
            employee.DepartmentId = dto.DepartmentId;

            await _context.SaveChangesAsync();

            return (await GetByIdAsync(employee.Id))!;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var employee = await _context.Employees.FindAsync(id);
            if (employee == null) return false;

            _context.Employees.Remove(employee);
            await _context.SaveChangesAsync();

            return true;
        }

        // استعلام واحد للعرض، وبجيب اسم القسم من الجدول التاني (JOIN)
        private IQueryable<EmployeeResponseDto> Query() =>
            _context.Employees.Select(e => new EmployeeResponseDto
            {
                Id = e.Id,
                FirstName = e.FirstName,
                LastName = e.LastName,
                Email = e.Email,
                Salary = e.Salary,
                DepartmentId = e.DepartmentId,
                DepartmentName = e.Department != null ? e.Department.Name : null
            });
    }
}