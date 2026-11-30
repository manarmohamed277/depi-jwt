using System.ComponentModel.DataAnnotations;

namespace COMPANY_MANAGEMENT_API.DTO
{
    public class LoginDTO
    {

        [Required]

        public string? UserName { get; set; }

        [Required]

        public string? Password { get; set; }
    }
}
