using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SimpleApiDemo.Models;
using SimpleApiDemo.Data;

[Route("api/[controller]")]
[ApiController]
public class EmployeesController : ControllerBase
{
    private readonly ApplicationDbContext _context;
    public EmployeesController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: api/Employee
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Employee>>> GetEmployee()
    {
        ResponseModel<Employee> response = new ();


        var allemployees= await _context.Employees.ToListAsync();

        return allemployees;
    }

    // GET: api/Employee/5
    [HttpGet("{id}")]
    public async Task<ActionResult<Employee>> GetEmployee(int id)
    {
        ResponseModel<Employee> response = new();
        try
        {


            

            var employee = await _context.Employees.FindAsync(id);

            if (employee == null)
            {
                response.IsSuccess = false;
                response.Message = "Employee not found";
                response.Exception = "Employee Not Found";
                response.Data = null;
                return NotFound(response);
            }
            response.IsSuccess = true;
            response.Message = "Employee retrieved successfully";
            response.Data = employee;
            return Ok(response);
        }
        catch (Exception ex)
        {
            
            response.IsSuccess = false;
            response.Message = "An error occurred while retrieving the employee.";
            response.Exception = ex.Message;
            response.Data = null;
            return StatusCode(500, response);
        }

    }

    // PUT: api/Employee/5
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPut("{id}")]
    public async Task<IActionResult> PutEmployee(int? id, Employee employee)
    {
        if (id != employee.Id)
        {
            return BadRequest();
        }

        _context.Entry(employee).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!EmployeeExists(id))
            {
                return NotFound();
            }
            else
            {
                throw;
            }
        }

        return NoContent();
    }

    // POST: api/Employee
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPost]
    public async Task<ActionResult<Employee>> PostEmployee(Employee employee)
    {
        ResponseModel<Employee> response = new();

        try
        { 
        _context.Employees.Add(employee);
        await _context.SaveChangesAsync();

        response.IsSuccess = true;
            response.Message = "Employee Created Successfully";
            response.Data = employee;
            return Ok(response);
        }
        catch (Exception ex)
        {
            response.IsSuccess = false;
            response.Message = "An error occurred";
            response.Exception = ex.Message;
            response.Data = null;
            return StatusCode(500, response);
        }
    }

    // DELETE: api/Employee/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteEmployee(int? id)
    {
        var employee = await _context.Employees.FindAsync(id);
        if (employee == null)
        {
            return NotFound();
        }

        _context.Employees.Remove(employee);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    private bool EmployeeExists(int? id)
    {
        return _context.Employees.Any(e => e.Id == id);
    }
}
