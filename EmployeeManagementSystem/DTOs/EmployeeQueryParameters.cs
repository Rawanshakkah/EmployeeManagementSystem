using System.ComponentModel.DataAnnotations;

namespace EmployeeManagementSystem.DTOs
{
    public class EmployeeQueryParameters
    {
        public string? Search { get; set; }        // بحث بالاسم أو الإيميل
        public int? DepartmentId { get; set; }     // فلترة حسب القسم
        public string? SortBy { get; set; }        // name أو salary
        public bool Descending { get; set; }

        [Range(1, 100000)]
        public int Page { get; set; } = 1;

        [Range(1, 50)]
        public int PageSize { get; set; } = 10;
    }
}
