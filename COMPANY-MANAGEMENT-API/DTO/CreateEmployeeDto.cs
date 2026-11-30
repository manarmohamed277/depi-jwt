using COMPANY_MANAGEMENT_API.Model;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace COMPANY_MANAGEMENT_API.DTO
{
    public class CreateEmployeeDto
    {

        [Required]
        public string Name { get; set; }

        public string Email { get; set; }


        public decimal Salary { get; set; }

        public DateTime HireDate { get; set; }

       
        public int DepartmentId { get; set; }
    }
    }

