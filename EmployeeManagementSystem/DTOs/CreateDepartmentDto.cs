using System.ComponentModel.DataAnnotations;

namespace EmployeeManagementSystem.DTOs
{
    public class CreateDepartmentDto
    {
        [Required(ErrorMessage = "Department name is required")]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;
    }
}
