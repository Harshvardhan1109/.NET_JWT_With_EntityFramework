using Azure;
using EntityFramework_with_JWT.Enums;
using EntityFramework_with_JWT.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Newtonsoft.Json.Linq;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace EntityFramework_with_JWT.Controllers.Login
{
    [ApiController]
    [Route("login")]
    public class LoginController : Controller
    {
        private readonly ILogger<LoginController> _logger = null;
        private readonly IConfiguration _configuration = null;
        private readonly PersonalContext _context;
        public LoginController(ILogger<LoginController> logger,
            IConfiguration configuration,
            PersonalContext context)
        {
            _logger = logger;
            _configuration = configuration;
            _context = context;
        }

        [HttpPost]
        [Route("login")]
        public async Task<IActionResult> Login([FromBody] LoginModel model)
        {
            User? user = await _context.Users.Where(x =>
            x.EmailId == model.EmailId && x.Password == model.Password).FirstOrDefaultAsync();
            if (user != null)
            {
                var authClaims = new List<Claim>
                {
                    new Claim(ClaimTypes.Name, user.EmailId),
                    new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                };


                //GETTING ENUM KEY FROM A VALUE
                var enumRoleValue = (UserRoles)user.RoleId;
                string roleValue = enumRoleValue.ToString();


                authClaims.Add(new Claim(ClaimTypes.Role, roleValue));
                var token = GetToken(authClaims);

                //Updating the Database with Token
                user.Token = new JwtSecurityTokenHandler().WriteToken(token);
                await _context.SaveChangesAsync();

                return Ok(new
                {
                    token = new JwtSecurityTokenHandler().WriteToken(token),
                    expiration = token.ValidTo
                });
            }
            return Unauthorized();
        }

        [HttpPost]
        [Route("register")]
        public async Task<IActionResult> Register([FromBody] AddUserModel userDetails)
        {
            try
            {
                var userExists = await _context.Users.Where(x => x.EmailId == userDetails.EmailId
                || x.MobileNo == userDetails.MobileNo).FirstOrDefaultAsync();
                if (userExists != null)
                {
                    return StatusCode(StatusCodes.Status500InternalServerError,
                        new ResponseModel { Status = "Error", Message = "User already exists!" });

                }

                var userRoleExists = await _context.Roles.
                                            Where(x => x.Role1 == UserRoles.User.ToString()).
                                            FirstOrDefaultAsync();


                User user = new User();
                user.Id = Guid.NewGuid().ToString();
                user.FirstName = userDetails.FirstName;
                user.LastName = userDetails.LastName;
                user.Gender = userDetails.Gender;
                user.MobileNo = userDetails.MobileNo;
                user.EmailId = userDetails.EmailId;
                user.RoleId = Convert.ToInt32(UserRoles.User);  //FOR REGESTERING REST OF THE USERS
                user.Password = userDetails.Password;

                await _context.Users.AddAsync(user);
                await _context.SaveChangesAsync();

                return Ok(new ResponseModel
                {
                    Status = "Success!",
                    Message = "User successfully created!"
                });
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                        new ResponseModel { Status = "Error", Message = "Some error occured!" });
            }
        }

        [HttpPost]
        [Route("register-admin")]
        public async Task<IActionResult> RegisterAdmin([FromBody] AddUserModel userDetails)
        {

            try
            {
                var userExists = await _context.Users.Where(x => x.EmailId == userDetails.EmailId
              || x.MobileNo == userDetails.MobileNo).FirstOrDefaultAsync();
                if (userExists != null)
                {
                    return StatusCode(StatusCodes.Status500InternalServerError,
                        new ResponseModel { Status = "Error", Message = "User already exists!" });

                }


                User user = new User();
                user.Id = Guid.NewGuid().ToString();
                user.FirstName = userDetails.FirstName;
                user.LastName = userDetails.LastName;
                user.Gender = userDetails.Gender;
                user.MobileNo = userDetails.MobileNo;
                user.EmailId = userDetails.EmailId;
                user.RoleId = Convert.ToInt32(UserRoles.Admin);  //FOR REGESTERING ADMIN/SUPER-ADMIN
                user.Password = userDetails.Password;

                await _context.Users.AddAsync(user);
                await _context.SaveChangesAsync();

                return Ok(new ResponseModel
                {
                    Status = "Success!",
                    Message = "User successfully created!"
                });
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                        new ResponseModel { Status = "Error", Message = "Some error occured!" });
            }

        }



        private JwtSecurityToken GetToken(List<Claim> authClaims)
        {
            var asd = DateTime.Now.ToLocalTime().AddMinutes(5);
            var authSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["JWTSettings:SecretKey"]));

            var token = new JwtSecurityToken(
                issuer: _configuration["JWTSettings:ValidIssuer"],
                audience: _configuration["JWTSettings:ValidAudience"],
                expires: DateTime.Now.ToLocalTime().AddMinutes(5),
                claims: authClaims,
                signingCredentials: new SigningCredentials(authSigningKey, SecurityAlgorithms.HmacSha256)
                );

            return token;
        }
    }
}
