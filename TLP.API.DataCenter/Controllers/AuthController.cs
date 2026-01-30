using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Threading.Tasks;
using TLP.API.DataCenter.dbContext;
using TLP.API.DbModels;

namespace TLP.API.DataCenter.Controllers
{
    [Route("apiTLP/[controller]")]
    [ApiController]
    //https://youtu.be/v7q3pEK1EA0
    //https://www.youtube.com/watch?v=TDY_DtTEkes

    public class AuthController : ControllerBase
    {
        private readonly dbDataCenter_Context db;
        private readonly TLP.API.DataCenter.fnDataBiosoft fnDataBiosoft;
        private readonly IConfiguration _configuration;

        public AuthController(IConfiguration configuration, dbDataCenter_Context db)
        {
            _configuration = configuration;

            this.db = db;
            this.fnDataBiosoft = new fnDataBiosoft(db);
        }

        public class clsUserDto
        {
            public string EmployeeID { get; set; } = string.Empty;
            public string Username { get; set; } = string.Empty;
            public string Password { get; set; } = string.Empty;
        }

        [HttpPost("Register")]
        public async Task<ActionResult<DATACENTER_Login>> Register(clsUserDto request)
        {
            if (string.IsNullOrEmpty(request.EmployeeID) || string.IsNullOrEmpty(request.Username) || string.IsNullOrEmpty(request.Password))
            {
                Response.StatusCode = StatusCodes.Status400BadRequest;
                return new JsonResult("ตรวจสอบข้อมูลให้ถูกต้อง !!!");
            }

            var emp = fnDataBiosoft.top1FindEmployee(request.EmployeeID);
            if (emp == null)
            {
                Response.StatusCode = StatusCodes.Status400BadRequest;
                return new JsonResult("ไม่พบรหัสพนักงาน ผู้สมัคร !!!");
            }

            var findUser = db.DATACENTER_Logins.Where(x => x.Username == request.Username).Select(x => x).FirstOrDefault();
            if (findUser != null)
            {
                Response.StatusCode = StatusCodes.Status400BadRequest;
                return new JsonResult("User นี้ถูกใช้แล้ว !!!");
            }

            CreatePasswordHash(request.Password, out byte[] passwordHash, out byte[] passwordSalt);

            DATACENTER_Login user = new DATACENTER_Login();
            DateTime now = DateTime.Now;

            user.EmployeeID = request.EmployeeID;
            user.Username = request.Username;
            user.PasswordHash = passwordHash;
            user.PasswordSalt = passwordSalt;
            user.CreateDate = now;
            user.ActiveUser = true;
            user.ChangeActiveDate = now;

            db.DATACENTER_Logins.Add(user);
            db.SaveChanges();

            Response.StatusCode = StatusCodes.Status200OK;
            return new JsonResult(user);
        }

        [HttpPut("ResetPassword")]
        public async Task<ActionResult<DATACENTER_Login>> ResetPassword(clsUserDto request)
        {
            if (string.IsNullOrEmpty(request.EmployeeID) || string.IsNullOrEmpty(request.Username) || string.IsNullOrEmpty(request.Password))
            {
                Response.StatusCode = StatusCodes.Status400BadRequest;
                return new JsonResult("ตรวจสอบข้อมูลให้ถูกต้อง !!!");
            }

            var emp = fnDataBiosoft.top1FindEmployee(request.EmployeeID);
            if (emp == null)
            {
                Response.StatusCode = StatusCodes.Status400BadRequest;
                return new JsonResult("ไม่พบรหัสพนักงาน ผู้สมัคร !!!");
            }

            var findUser = db.DATACENTER_Logins.Where(x => x.EmployeeID == request.EmployeeID && x.Username == request.Username).Select(x => x).FirstOrDefault();
            if (findUser == null)
            {
                Response.StatusCode = StatusCodes.Status400BadRequest;
                return new JsonResult("ไม่พบข้อมูล EmployeeID และ User นี้!!!");
            }

            CreatePasswordHash(request.Password, out byte[] passwordHash, out byte[] passwordSalt);

            findUser.PasswordHash = passwordHash;
            findUser.PasswordSalt = passwordSalt;
            findUser.ChangeActiveDate = DateTime.Now;

            db.DATACENTER_Logins.Update(findUser);
            db.SaveChanges();

            Response.StatusCode = StatusCodes.Status200OK;
            return new JsonResult(findUser);
        }

        private void CreatePasswordHash(string password, out byte[] passwordHash, out byte[] passwordSalt)
        {
            using (var hmac = new HMACSHA512())
            {
                passwordSalt = hmac.Key;
                passwordHash = hmac.ComputeHash(System.Text.Encoding.UTF8.GetBytes(password));
            }
        }

        [HttpPost("Login")]
        public async Task<ActionResult<string>> Login(clsUserDto request)
        {
            if (string.IsNullOrEmpty(request.EmployeeID) || string.IsNullOrEmpty(request.Username) || string.IsNullOrEmpty(request.Password))
            {
                Response.StatusCode = StatusCodes.Status400BadRequest;
                return new JsonResult("ตรวจสอบข้อมูลให้ถูกต้อง !!!");
            }

            var findUser = db.DATACENTER_Logins.Where(x => x.Username == request.Username).Select(x => x).FirstOrDefault();
            if (findUser == null)
            {
                Response.StatusCode = StatusCodes.Status400BadRequest;
                return new JsonResult("ไม่พบข้อมูล User นี้!!!");
            }

            if (findUser != null && findUser.ActiveUser == false)
            {
                Response.StatusCode = StatusCodes.Status400BadRequest;
                return new JsonResult("User นี้ถูกยกเลิกการใช้งาน!!!");
            }

            if (!VerifyPasswordHash(request.Password, findUser.PasswordHash, findUser.PasswordSalt))
            {
                Response.StatusCode = StatusCodes.Status400BadRequest;
                return new JsonResult("Password ไม่ถูกต้อง!!!");
            }

            string token = CreateToken(findUser);
            Response.StatusCode = StatusCodes.Status200OK;
            return new JsonResult(token);
        }
        private bool VerifyPasswordHash(string password, byte[] passwordHash, byte[] passwordSalt)
        {
            using (var hmac = new HMACSHA512(passwordSalt))
            {
                var computedHash = hmac.ComputeHash(System.Text.Encoding.UTF8.GetBytes(password));
                return computedHash.SequenceEqual(passwordHash);
            }
        }
        private string CreateToken(DATACENTER_Login user)
        {
            var emp = fnDataBiosoft.top1FindEmployee(user.EmployeeID);

            List<Claim> claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.EmployeeID),
                new Claim(ClaimTypes.Name, (emp == null ? "" : emp.Name)),
            };

            var userRoles = db.DATACENTER_PageRoles.Where(x => x.DATACENTER_LoginId == user.Id && x.ActiveUser == true).Select(x => x.DATACENTER_PageMasterId).ToList();

            // Add roles as multiple claims
            foreach (var role in userRoles)
            {
                claims.Add(new Claim(ClaimTypes.Role, role));
            }

            var key = new SymmetricSecurityKey(System.Text.Encoding.UTF8.GetBytes(
                _configuration.GetSection("AppSettings:Token").Value));

            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha512Signature);

            var token = new JwtSecurityToken(
                claims: claims,
                expires: DateTime.Now.AddDays(1),
                signingCredentials: creds);

            var jwt = new JwtSecurityTokenHandler().WriteToken(token);

            return jwt;
        }

        [HttpGet("UserLogin")]
        public IActionResult UserLogin()
        {
            try
            {
                var user = db.DATACENTER_Logins.Select(x => new { Id = x.Id,EmployeeID = x.EmployeeID,Username = x.Username,ActiveUser =x.ActiveUser } ).ToList();

                Response.StatusCode = StatusCodes.Status200OK;
                return new JsonResult(user);
            }
            catch (Exception ex)
            {
                Response.StatusCode = StatusCodes.Status500InternalServerError;
                return new JsonResult(ex);
            }
        }

        [HttpGet("UserDetail")]
        public IActionResult UserDetail(Int64 LoginID)
        {
            try
            {
                var user = db.DATACENTER_Logins.Where(x=>x.Id == LoginID).Select(x => x).FirstOrDefault();
                var role = (from x in db.DATACENTER_PageMasters.Where(xx => xx.SelectPage == true)
                            join y in db.DATACENTER_PageRoles.Where(yy => yy.DATACENTER_LoginId == LoginID) on x.ID equals y.DATACENTER_PageMasterId into z
                            from zz in z.DefaultIfEmpty()
                            select new
                            {
                                ID = x.ID,
                                MenuName = x.MenuName,
                                PageName = x.PageName,
                                PageDescription = x.PageDescription,
                                RoleActive = (zz == null ? false : zz.ActiveUser),
                                ChangeActiveDate = (DateTime?)(zz == null ? null : zz.ChangeActiveDate)
                            }).ToList();

                var userRole = new { user = user, role = role };

                Response.StatusCode = StatusCodes.Status200OK;
                return new JsonResult(userRole);
            }
            catch (Exception ex)
            {
                Response.StatusCode = StatusCodes.Status500InternalServerError;
                return new JsonResult(ex);
            }
        }

        [HttpPut("ChangeActive")]
        public IActionResult ChangeActive(DATACENTER_Login login)
        {
            try
            {
                login.ChangeActiveDate = DateTime.Now;

                db.DATACENTER_Logins.Update(login);
                db.SaveChanges();

                Response.StatusCode = StatusCodes.Status200OK;
                return new JsonResult("Change User Active Success");
            }
            catch (Exception ex)
            {
                Response.StatusCode = StatusCodes.Status500InternalServerError;
                return new JsonResult(ex);
            }
        }

        [HttpPost("ChangeRole")]
        public IActionResult ChangeRole(Int64 LoginID ,string PageMasterID ,bool active, string UserID)
        {
            try
            {
                DateTime now = DateTime.Now;

                var role = db.DATACENTER_PageRoles.Where(x => x.DATACENTER_LoginId == LoginID && x.DATACENTER_PageMasterId == PageMasterID).FirstOrDefault();
                if (role != null)
                {
                    role.ActiveUser = active;
                    role.ChangeActiveDate = now;
                }
                else
                {
                    DATACENTER_PageRole addRole = new DATACENTER_PageRole();
                    addRole.DATACENTER_LoginId = LoginID;
                    addRole.DATACENTER_PageMasterId = PageMasterID;
                    addRole.CreateBy = UserID;
                    addRole.CreateDate = now;
                    addRole.ActiveUser = true;
                    addRole.ChangeActiveDate = now;

                    db.DATACENTER_PageRoles.Add(addRole);
                }

                db.SaveChanges();

                Response.StatusCode = StatusCodes.Status200OK;
                return new JsonResult("Change Role Active Success");
            }
            catch (Exception ex)
            {
                Response.StatusCode = StatusCodes.Status500InternalServerError;
                return new JsonResult(ex);
            }
        }
    }
}
