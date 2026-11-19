namespace CompanyManagementAPI.Models;

public class Employee
{
    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public decimal Salary { get; set; }
    public DateTime HireDate { get; set; }

    public int DepartmentId { get; set; }

    // Navigation property: each Employee belongs to one Department.
    public Department? Department { get; set; }
}
