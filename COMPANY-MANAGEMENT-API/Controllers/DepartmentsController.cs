using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using COMPANY_MANAGEMENT_API.Data;
using COMPANY_MANAGEMENT_API.Model;
using Microsoft.EntityFrameworkCore;
using COMPANY_MANAGEMENT_API.DTO;
using Microsoft.AspNetCore.Authorization;
namespace COMPANY_MANAGEMENT_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class DepartmentsController : ControllerBase

    {
        private Companydbcontext _companydbcontext;

        public DepartmentsController(Companydbcontext companydbcontext)
        {
            _companydbcontext = companydbcontext;
        }


        [HttpGet]
        public async Task <IActionResult> GetAllDepartments() {

            var departs = await _companydbcontext.Departments.Include(d => d.Employees).ToListAsync();


            return Ok(departs);
        }

        [HttpGet("{id:int}")]

        public async Task <IActionResult> GetDepartmentById(int id) {

            var dept = await _companydbcontext.Departments.FirstOrDefaultAsync(d => d.Id == id);
            if (dept == null)
                return NotFound();

            return Ok(dept); }

        [Authorize(Roles = "Admin")]
        [HttpPost]

        public async Task <IActionResult> CreateDepartment(departmentDTO department) {

            if (string.IsNullOrWhiteSpace(department.Name))
                return BadRequest("Department name is required.");

            department.CreatedAt = DateTime.UtcNow;

            var dept = new Department
            {
                Name = department.Name,
                Location = department.Location,
                CreatedAt = DateTime.UtcNow,
                Description = department.Description,

            };

            await _companydbcontext.Departments.AddAsync(dept);

            await _companydbcontext.SaveChangesAsync();


            return CreatedAtAction(nameof(GetDepartmentById),new { id = dept.Id },dept);
        }
        [Authorize(Roles = "Admin")]
        [HttpPut("{id:int}")]
        
        public async Task <IActionResult> UpdateDepartment(int id , departmentDTO upDapartment) {

            if (string.IsNullOrWhiteSpace(upDapartment.Name))
                return BadRequest("Department name is required.");

            var dept = await _companydbcontext.Departments.FirstOrDefaultAsync(d => d.Id == id);

            if (dept == null)
                return NotFound();
            dept.Name=upDapartment.Name;
            dept.Description=upDapartment.Description;
            dept.Location=upDapartment.Location;
            await _companydbcontext.SaveChangesAsync();

            return Ok();
        }



        [Authorize(Roles = "Admin")]
        [HttpDelete("{did:int}")]
        public async Task <IActionResult> DeleteDepartment(int did) 
        {
           var dept = await _companydbcontext.Departments.FindAsync(did);
           // var dept = _companydbcontext.Departments.Where(d=>d.Id==did);
            //

            if (dept == null) return NotFound();
            _companydbcontext.Departments.Remove(dept);

            await _companydbcontext.SaveChangesAsync();

            return Ok(); 
        }

        [HttpGet("{id:int}/employees")]

        public async Task <IActionResult> GetDepartmentEmployees(int id) 
        {
            var dept = await _companydbcontext.Departments.FindAsync(id);

            if (dept==null)
                return NotFound("department not found");
            var emps = await _companydbcontext.Employees.Where(e => e.DepartmentId == id).ToListAsync();

            return Ok(emps);

           
        }


        [HttpGet("{departmentId:int}/employees/{employeeId:int}")]
        public async Task<IActionResult> GetEmployeeInDepartment(
           int departmentId, int employeeId)
        {
            var employee = await _companydbcontext.Employees.Include(e => e.Department).FirstOrDefaultAsync
                   (e =>
                    e.Id == employeeId &&
                    e.DepartmentId == departmentId);

            if (employee == null)
                return NotFound();

            return Ok(employee);
        }


    }
}
