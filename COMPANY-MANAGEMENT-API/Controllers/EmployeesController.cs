using COMPANY_MANAGEMENT_API.Data;
using COMPANY_MANAGEMENT_API.DTO;
using COMPANY_MANAGEMENT_API.Model;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Net.Mail;

namespace COMPANY_MANAGEMENT_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class EmployeesController : ControllerBase
    {
        private Companydbcontext _companydbcontext;

        public EmployeesController(Companydbcontext companydbcontext)
        {
            _companydbcontext = companydbcontext;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllEmployees(int pageNum = 1,int pageSize = 10)
        {
            if (pageNum < 1 || pageSize < 1 || pageSize > 100)
                return BadRequest("Invalid pagination values.");

            var employees = await _companydbcontext.Employees
                .Include(e => e.Department)
                .OrderBy(e => e.Id)
                .Skip((pageNum - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return Ok(employees);
        }

       
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetEmployeeById(int id)
        {
            var emp = await _companydbcontext.Employees
                .Include(e => e.Department)
                .FirstOrDefaultAsync(e=>e.Id==id);

            if (emp==null)
                return NotFound();

            return Ok(emp);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> CreateEmployee(CreateEmployeeDto  emp)
        {
            if (emp.Salary<= 0)
                return BadRequest("Salary must be greater than zero.");

            if (!MailAddress.TryCreate(emp.Email, out _))
                return BadRequest("Invalid email address.");

            var departmentExists = await _companydbcontext.Departments.AnyAsync(d => d.Id == emp.DepartmentId);

            if (!departmentExists)
                return BadRequest("Department does not exist.");

            var emailExists = await _companydbcontext.Employees.AnyAsync(e => e.Email == emp.Email);

            if (emailExists)
                return BadRequest("Email already exists.");

            var emp1 = new Employee
            {
                Name = emp.Name,
                Email = emp.Email,
                Salary = emp.Salary,
                HireDate = emp.HireDate,
                DepartmentId = emp.DepartmentId
            };

            _companydbcontext.Employees.Add(emp1);
            await _companydbcontext.SaveChangesAsync();

            return CreatedAtAction( nameof(GetEmployeeById), new { id = emp1.Id }, emp);
        }

        [Authorize(Roles = "Admin")]
        [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdateEmployee(int id, CreateEmployeeDto updatedEmp)
        {
            var employee = await _companydbcontext.Employees.FindAsync(id);

            if (employee == null)
                return NotFound();

            if (updatedEmp.Salary <= 0)
                return BadRequest("Salary must be greater than zero.");

            var departmentExists = await _companydbcontext.Departments .AnyAsync(d => d.Id == updatedEmp.DepartmentId);

            if (!departmentExists)
                return BadRequest("Department does not exist.");

            var emailExists = await _companydbcontext.Employees.AnyAsync(e => e.Email == updatedEmp.Email
                            && e.Id != id);

            if (emailExists)
                return BadRequest("Email already exists.");

            employee.Name = updatedEmp.Name;
            employee.Email = updatedEmp.Email;
            employee.Salary = updatedEmp.Salary;
            employee.HireDate = updatedEmp.HireDate;
            employee.DepartmentId = updatedEmp.DepartmentId;

            await _companydbcontext.SaveChangesAsync();

            return Ok();
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteEmployee(int id)
        {
            var employee = await _companydbcontext.Employees.FindAsync(id);

            if (employee == null)
                return NotFound();

            _companydbcontext.Employees.Remove(employee);
            await _companydbcontext.SaveChangesAsync();

            return Ok();
        }

        
        [HttpGet("department/{departmentId:int}")]
        public async Task<IActionResult> GetEmployeesByDepartment(int departmentId)
        {
            var departmentExists = await _companydbcontext.Departments.AnyAsync(d => d.Id == departmentId);

            if (!departmentExists)
                return NotFound("Department not found.");

            var employees = await _companydbcontext.Employees.Where(e => e.DepartmentId == departmentId).ToListAsync();

            return Ok(employees);
        }

        
        [HttpGet("salary/{salary:decimal}")]
        public async Task<IActionResult> GetEmployeesBySalary(decimal salary)
        {
            var employees = await _companydbcontext.Employees.Where(e => e.Salary == salary).ToListAsync();

            return Ok(employees);
        }

       
        [HttpGet("search/{name?}")]
        public async Task<IActionResult> SearchEmployees(string? name)
        {
            List<Employee> employees = new List<Employee>();
            var query = _companydbcontext.Employees.Include(e => e.Department).AsQueryable();
            
            if (!string.IsNullOrWhiteSpace(name))
            {
               employees = await query.Where(e =>e.Name.Contains(name)).ToListAsync();
                return Ok(employees);
            }

            return Ok(query);
        }

        // GET: api/employees/filter?departmentId=2&minSalary=5000&maxSalary=15000
        [HttpGet("filter")]
        public async Task<IActionResult> FilterEmployees( [FromQuery] int? departmentId,[FromQuery] decimal? minSalary,
            [FromQuery] decimal? maxSalary)
        {
            if (minSalary < 0||maxSalary < 0)
                return BadRequest("Salary filters cannot be negative.");

            if (minSalary.HasValue &&maxSalary.HasValue &&minSalary > maxSalary)
            {
                return BadRequest("minSalary cannot exceed maxSalary.");
            }

            var query = _companydbcontext.Employees.AsQueryable();

            if (departmentId.HasValue)
            {
                var departmentExists = await _companydbcontext.Departments.AnyAsync(d => d.Id == departmentId.Value);

                if (!departmentExists)
                    return NotFound("Department not found.");

                query = query.Where(e => e.DepartmentId == departmentId.Value);
            }

            if (minSalary.HasValue)
                query = query.Where(e => e.Salary >= minSalary.Value);

            if (maxSalary.HasValue)
                query = query.Where(e => e.Salary <= maxSalary.Value);

            var employees = await query.ToListAsync();

            return Ok(employees);
        }

        // GET: api/employees/sort-salary?descending=true
        [HttpGet("sort-salary")]
        public async Task<IActionResult> SortEmployeesBySalary(
            bool descending = false)
        {
            var query = _companydbcontext.Employees.AsQueryable();

            query = descending? query.OrderByDescending(e => e.Salary): query.OrderBy(e => e.Salary);

            var employees = await query.ToListAsync();

            return Ok(employees);
        }
    }
}
