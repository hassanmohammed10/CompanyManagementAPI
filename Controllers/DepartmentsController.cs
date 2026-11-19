using CompanyManagementAPI.Data;
using CompanyManagementAPI.DTOs;
using CompanyManagementAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CompanyManagementAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DepartmentsController(CompanyDbContext context) : ControllerBase
{
    // GET: api/departments
    // Include() loads the related employees as required by the challenge.
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Department>>> GetAllDepartments()
    {
        var departments = await context.Departments
            .Include(d => d.Employees)
            .AsNoTracking()
            .ToListAsync();

        return Ok(departments);
    }

    // GET: api/departments/2
    [HttpGet("{id:int}")]
    public async Task<ActionResult<Department>> GetDepartmentById(int id)
    {
        var department = await context.Departments
            .Include(d => d.Employees)
            .AsNoTracking()
            .FirstOrDefaultAsync(d => d.Id == id);

        return department is null ? NotFound(new { message = "Department not found." }) : Ok(department);
    }

    // POST: api/departments
    [HttpPost]
    public async Task<ActionResult<Department>> CreateDepartment(DepartmentCreateDto dto)
    {
        var department = new Department
        {
            Name = dto.Name.Trim(),
            Description = dto.Description,
            Location = dto.Location,
            CreatedAt = DateTime.UtcNow
        };

        context.Departments.Add(department);
        await context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetDepartmentById), new { id = department.Id }, department);
    }

    // PUT: api/departments/2
    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdateDepartment(int id, DepartmentUpdateDto dto)
    {
        var department = await context.Departments.FindAsync(id);
        if (department is null)
            return NotFound(new { message = "Department not found." });

        department.Name = dto.Name.Trim();
        department.Description = dto.Description;
        department.Location = dto.Location;

        await context.SaveChangesAsync();
        return Ok(department);
    }

    // DELETE: api/departments/2
    // A department cannot be deleted while it still has employees.
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteDepartment(int id)
    {
        var department = await context.Departments
            .Include(d => d.Employees)
            .FirstOrDefaultAsync(d => d.Id == id);

        if (department is null)
            return NotFound(new { message = "Department not found." });

        if (department.Employees.Count > 0)
            return BadRequest(new { message = "Cannot delete a department that still has employees." });

        context.Departments.Remove(department);
        await context.SaveChangesAsync();
        return NoContent();
    }

    // GET: api/departments/2/employees
    [HttpGet("{departmentId:int}/employees")]
    public async Task<ActionResult<IEnumerable<Employee>>> GetDepartmentEmployees(int departmentId)
    {
        var exists = await context.Departments.AnyAsync(d => d.Id == departmentId);
        if (!exists)
            return NotFound(new { message = "Department not found." });

        var employees = await context.Employees
            .Where(e => e.DepartmentId == departmentId)
            .Include(e => e.Department)
            .AsNoTracking()
            .ToListAsync();

        return Ok(employees);
    }

    // GET: api/departments/3/employees/10
    // Nested resource route: employee must belong to the specified department.
    [HttpGet("{departmentId:int}/employees/{employeeId:int}")]
    public async Task<ActionResult<Employee>> GetEmployeeInDepartment(int departmentId, int employeeId)
    {
        var employee = await context.Employees
            .Include(e => e.Department)
            .AsNoTracking()
            .FirstOrDefaultAsync(e =>
                e.Id == employeeId && e.DepartmentId == departmentId);

        return employee is null
            ? NotFound(new { message = "Employee was not found in this department." })
            : Ok(employee);
    }
}
