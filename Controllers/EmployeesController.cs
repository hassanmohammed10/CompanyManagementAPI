using CompanyManagementAPI.Data;
using CompanyManagementAPI.DTOs;
using CompanyManagementAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CompanyManagementAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class EmployeesController(CompanyDbContext context) : ControllerBase
{
    // GET: api/employees?pageNumber=1&pageSize=10
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Employee>>> GetAllEmployees(
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 10)
    {
        if (pageNumber < 1 || pageSize < 1 || pageSize > 100)
            return BadRequest(new { message = "pageNumber must be >= 1 and pageSize must be between 1 and 100." });

        var employees = await context.Employees
            .Include(e => e.Department)
            .AsNoTracking()
            .OrderBy(e => e.Id)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return Ok(employees);
    }

    // GET: api/employees/5
    [HttpGet("{id:int}")]
    public async Task<ActionResult<Employee>> GetEmployeeById(int id)
    {
        var employee = await context.Employees
            .Include(e => e.Department)
            .AsNoTracking()
            .FirstOrDefaultAsync(e => e.Id == id);

        return employee is null ? NotFound(new { message = "Employee not found." }) : Ok(employee);
    }

    // POST: api/employees
    [HttpPost]
    public async Task<ActionResult<Employee>> CreateEmployee(EmployeeCreateDto dto)
    {
        if (!await context.Departments.AnyAsync(d => d.Id == dto.DepartmentId))
            return BadRequest(new { message = "DepartmentId does not reference an existing department." });

        if (await context.Employees.AnyAsync(e => e.Email == dto.Email))
            return BadRequest(new { message = "Email already exists." });

        var employee = new Employee
        {
            FullName = dto.FullName.Trim(),
            Email = dto.Email.Trim(),
            Salary = dto.Salary,
            HireDate = dto.HireDate,
            DepartmentId = dto.DepartmentId
        };

        context.Employees.Add(employee);
        await context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetEmployeeById), new { id = employee.Id }, employee);
    }

    // PUT: api/employees/5
    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdateEmployee(int id, EmployeeUpdateDto dto)
    {
        var employee = await context.Employees.FindAsync(id);
        if (employee is null)
            return NotFound(new { message = "Employee not found." });

        if (!await context.Departments.AnyAsync(d => d.Id == dto.DepartmentId))
            return BadRequest(new { message = "DepartmentId does not reference an existing department." });

        if (await context.Employees.AnyAsync(e => e.Email == dto.Email && e.Id != id))
            return BadRequest(new { message = "Email already exists." });

        employee.FullName = dto.FullName.Trim();
        employee.Email = dto.Email.Trim();
        employee.Salary = dto.Salary;
        employee.HireDate = dto.HireDate;
        employee.DepartmentId = dto.DepartmentId;

        await context.SaveChangesAsync();
        return Ok(employee);
    }

    // DELETE: api/employees/5
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteEmployee(int id)
    {
        var employee = await context.Employees.FindAsync(id);
        if (employee is null)
            return NotFound(new { message = "Employee not found." });

        context.Employees.Remove(employee);
        await context.SaveChangesAsync();
        return NoContent();
    }

    // GET: api/employees/department/2
    [HttpGet("department/{departmentId:int}")]
    public async Task<ActionResult<IEnumerable<Employee>>> GetEmployeesByDepartment(int departmentId)
    {
        var employees = await context.Employees
            .Where(e => e.DepartmentId == departmentId)
            .Include(e => e.Department)
            .AsNoTracking()
            .ToListAsync();

        return Ok(employees);
    }

    // GET: api/employees/salary/10000
    // Decimal route constraint is one of the required additional constraints.
    [HttpGet("salary/{salary:decimal}")]
    public async Task<ActionResult<IEnumerable<Employee>>> GetEmployeesBySalary(decimal salary)
    {
        var employees = await context.Employees
            .Where(e => e.Salary == salary)
            .Include(e => e.Department)
            .AsNoTracking()
            .ToListAsync();

        return Ok(employees);
    }

    // GET: api/employees/search  OR  api/employees/search/ahmed
    [HttpGet("search/{name?}")]
    public async Task<ActionResult<IEnumerable<Employee>>> SearchEmployees(string? name)
    {
        var query = context.Employees.Include(e => e.Department).AsNoTracking();

        if (!string.IsNullOrWhiteSpace(name))
            query = query.Where(e => e.FullName.Contains(name)).Include(e => e.Department).AsNoTracking();

        return Ok(await query.ToListAsync());
    }

    // GET: api/employees/filter?departmentId=2&minSalary=5000&maxSalary=15000
    [HttpGet("filter")]
    public async Task<ActionResult<IEnumerable<Employee>>> FilterEmployees(
        [FromQuery] int? departmentId,
        [FromQuery] decimal? minSalary,
        [FromQuery] decimal? maxSalary)
    {
        if (minSalary < 0 || maxSalary < 0 || (minSalary.HasValue && maxSalary.HasValue && minSalary > maxSalary))
            return BadRequest(new { message = "Salary filters must be non-negative and minSalary cannot exceed maxSalary." });

        var query = context.Employees.Include(e => e.Department).AsNoTracking();

        if (departmentId.HasValue)
            query = query.Where(e => e.DepartmentId == departmentId.Value).Include(e => e.Department).AsNoTracking();

        if (minSalary.HasValue)
            query = query.Where(e => e.Salary >= minSalary.Value).Include(e => e.Department).AsNoTracking();

        if (maxSalary.HasValue)
            query = query.Where(e => e.Salary <= maxSalary.Value).Include(e => e.Department).AsNoTracking();

        return Ok(await query.ToListAsync());
    }

    // GET: api/employees/sort-by-salary?descending=true
    [HttpGet("sort-by-salary")]
    public async Task<ActionResult<IEnumerable<Employee>>> SortEmployeesBySalary(
        [FromQuery] bool descending = false)
    {
        var query = context.Employees.Include(e => e.Department).AsNoTracking();

        var employees = descending
            ? await query.OrderByDescending(e => e.Salary).ToListAsync()
            : await query.OrderBy(e => e.Salary).ToListAsync();

        return Ok(employees);
    }

    // Additional alpha route constraint example: letters only.
    // GET: api/employees/by-name/Ahmed
    [HttpGet("by-name/{name:alpha}")]
    public async Task<ActionResult<IEnumerable<Employee>>> GetEmployeesByAlphaName(string name)
    {
        var employees = await context.Employees
            .Where(e => e.FullName.Contains(name))
            .Include(e => e.Department)
            .AsNoTracking()
            .ToListAsync();

        return Ok(employees);
    }
}
