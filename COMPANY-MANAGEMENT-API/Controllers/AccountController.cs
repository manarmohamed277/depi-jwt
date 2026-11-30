using COMPANY_MANAGEMENT_API.DTO;
using COMPANY_MANAGEMENT_API.Model;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace COMPANY_MANAGEMENT_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AccountController : ControllerBase
    {
        private readonly UserManager<Iuser> _userManager;
        private readonly IConfiguration _configuration;

        public AccountController(UserManager<Iuser> userManager, IConfiguration configuration)
        {
            _userManager = userManager;
            _configuration = configuration;


        }
        [HttpPost("Register")]
        public async Task<IActionResult> Registration(RegisterDTO userDTO)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            Iuser applicationUser = new Iuser
            {
                UserName = userDTO.UserName,
                Email = userDTO.Email
            };

            IdentityResult result = await _userManager.CreateAsync(
                applicationUser,
                userDTO.Password
            );

            if (!result.Succeeded)
                return BadRequest(result.Errors);

            // Assign default role to new users
            IdentityResult roleResult =
                await _userManager.AddToRoleAsync(
                    applicationUser,
                    "Employee"
                );

            if (!roleResult.Succeeded)
            {
                // Rollback: delete user if role assignment fails
                await _userManager.DeleteAsync(applicationUser);

                return BadRequest(roleResult.Errors);
            }

            return Ok("User Account Added Successfully.");
        }


        [HttpPost("login")]

        public async Task<IActionResult> Login(LoginDTO userDto)

        {

            if (ModelState.IsValid)

            {

                //Check - Create Token

                Iuser user = await _userManager.FindByNameAsync(userDto.UserName);

                if (user != null)

                {

                    bool found = await _userManager.CheckPasswordAsync(user, userDto.Password);

                    if (found)

                    {

                        //claims:

                        List<Claim> claims = new List<Claim>();

                        claims.Add(new Claim(ClaimTypes.Name, user.UserName));

                        claims.Add(new Claim(ClaimTypes.NameIdentifier, user.Id));

                        claims.Add(new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()));

                        //roles:

                        var roles = await _userManager.GetRolesAsync(user);

                        foreach (var role in roles)

                        {

                            claims.Add(new Claim(ClaimTypes.Role, role));

                        }

                        //signingCredentials

                        SecurityKey securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Jwt:SecrityKey"]));//

                        SigningCredentials signingCredentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

                        // Create Token

                        JwtSecurityToken mytoken = new JwtSecurityToken(

                            issuer: _configuration["Jwt:Issuer"],//swager

                            audience: _configuration["Jwt:Audience"],//Angular

                            claims: claims,

                            expires: DateTime.Now.AddMinutes(30),

                            //signature

                            signingCredentials: signingCredentials

                            );

                        return Ok(

                            new
                            {

                                token = new JwtSecurityTokenHandler().WriteToken(mytoken),

                                expiration = mytoken.ValidTo

                            });

                    }

                }

            }

            return Unauthorized();

        }
    } 
}
