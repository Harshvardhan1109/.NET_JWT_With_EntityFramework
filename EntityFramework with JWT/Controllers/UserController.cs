using EntityFramework_with_JWT.Enums;
using EntityFramework_with_JWT.Models;
using EntityFramework_with_JWT.Models.JsonOutputs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;

namespace EntityFramework_with_JWT.Controllers
{
    [ApiController]
    [Route("user")]
    [Authorize(Roles = "Admin, Super Admin, User")]
    public class UserController : Controller
    {
        private readonly ILogger<UserController> _logger = null;
        private readonly IConfiguration _configuration = null;
        private readonly PersonalContext _context = null;
        public UserController(ILogger<UserController> logger,
            IConfiguration configuration,
            PersonalContext context)
        {
            _logger = logger;
            _configuration = configuration;
            _context = context;
        }

        [HttpGet]
        [Route("getAllUser")]
        public IActionResult GetAllUsers()
        {
            #region To Delete
            //User user = context.Users.Where(x => x.FirstName == "Harshvardhan").FirstOrDefault();

            //context.Users.Remove(user);
            //await context.SaveChangesAsync();
            #endregion

            List<Models.User> usersDb = _context.Users.ToList();
            List<Role> rolesDb = _context.Roles.ToList();

            List<UserDetailsResponse> lstUsers = new List<UserDetailsResponse>();
            if (usersDb.Any())
            {
                foreach (var user in usersDb)
                {
                    var asd = (from a in usersDb
                               join b in rolesDb
                               on user.RoleId equals b.Id
                               select new
                               {
                                   RoleName = b.Role1
                               }).FirstOrDefault();

                    UserDetailsResponse user1 = new UserDetailsResponse();
                    user1.Gender = user.Gender;
                    user1.Dob = user.Dob;
                    user1.RoleId = user.RoleId;
                    user1.EmailId = user.EmailId;
                    user1.Id = user.Id;
                    user1.FirstName = user.FirstName;
                    user1.LastName = user.LastName;
                    user1.MobileNo = user.MobileNo;
                    user1.RoleName = asd.RoleName;
                    lstUsers.Add(user1);

                }
            }
            #region To Get All Users
            return Ok(JsonConvert.SerializeObject(lstUsers));
            #endregion
        }

        [HttpGet]
        [Route("getUser/{id}")]
        public async Task<IActionResult> GetUser([FromRoute] String id)
        {

            List<User> userDb = _context.Users.Where(x => x.Id == id).ToList();
            List<Role> rolesDb = _context.Roles.ToList();

            

            List<UserDetailsResponse> lstUser = new List<UserDetailsResponse>();
            if(userDb.Any())
            {
                foreach (var user in userDb)
                {
                    var asd = (from a in userDb
                               join b in rolesDb
                               on user.RoleId equals b.Id
                               select new
                               {
                                   RoleName = b.Role1
                               }).FirstOrDefault();

                    UserDetailsResponse user1 = new UserDetailsResponse();
                    user1.Gender = user.Gender;
                    user1.Dob = user.Dob;
                    user1.RoleId = user.RoleId;
                    user1.EmailId = user.EmailId;
                    user1.Id = user.Id;
                    user1.FirstName = user.FirstName;
                    user1.LastName = user.LastName;
                    user1.MobileNo = user.MobileNo;
                    user1.RoleName = asd.RoleName;
                    lstUser.Add(user1);

                }
            }
            

            #region To Get User By Id
            return Ok(JsonConvert.SerializeObject(lstUser));
            #endregion
        }


        [HttpPost]
        [Route("updateUser")]
        public async Task<IActionResult> UpdateUser([FromBody] UpdateUserModel userDetails)
        {
            try
            {
                User user = await _context.Users.Where(x => x.EmailId == userDetails.EmailId).FirstOrDefaultAsync();
                if (user == null)
                {
                    return StatusCode(StatusCodes.Status500InternalServerError,
                        new ResponseModel { Status = "Error!", Message = "User does not exist!" });
                }

                user.FirstName = !String.IsNullOrEmpty(userDetails.FirstName.Trim()) ?
                                    userDetails.FirstName : user.FirstName;
                user.LastName = !String.IsNullOrEmpty(userDetails.LastName.Trim()) ?
                                    userDetails.LastName : user.LastName;
                user.Gender = !String.IsNullOrEmpty(userDetails.Gender.Trim()) ?
                                    userDetails.Gender : user.Gender;

                await _context.SaveChangesAsync();
                return Ok(new ResponseModel { Status = "Success!", Message = "Details updated successfully" });

            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex);
            }


        }

    }
}
