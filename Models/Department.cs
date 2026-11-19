namespace CompanyManagementAPI.Models;

public class Department
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? Location { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navigation property: one Department has many Employees.
    public ICollection<Employee> Employees { get; set; } = new List<Employee>();
}
