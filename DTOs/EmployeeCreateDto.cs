using System.ComponentModel.DataAnnotations;

namespace CompanyManagementAPI.DTOs;

public class EmployeeCreateDto
{
    [Required]
    [StringLength(150)]
    public string FullName { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    [StringLength(200)]
    public string Email { get; set; } = string.Empty;

    [Range(typeof(decimal), "0.01", "999999999")]
    public decimal Salary { get; set; }

    public DateTime HireDate { get; set; }

    [Range(1, int.MaxValue)]
    public int DepartmentId { get; set; }
}
