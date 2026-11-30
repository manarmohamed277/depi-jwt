using System.ComponentModel.DataAnnotations;

namespace COMPANY_MANAGEMENT_API.Model
{
    public class Department
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string Name { get; set; }

        public string Description { get; set; }

        public string Location { get; set; }

        public DateTime CreatedAt { get; set; }

        public ICollection<Employee> Employees { get; set; } = new List<Employee>();

    }
}
