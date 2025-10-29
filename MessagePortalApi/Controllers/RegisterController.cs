using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Webapipractice2.services;
using Webapipractice2.interfaces;
using Webapipractice2.Models;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;

namespace Webapipractice2.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class RegisterController : ControllerBase
    {
        private readonly IRegisterinterface registerinterface;
        public RegisterController(IRegisterinterface registerinterface)
        {
            this.registerinterface = registerinterface;
        }

        [HttpPost("register")]
        public async Task<ActionResult> Registeruser([FromBody] Inputregisterdata registerdata) {

            
            if (string.IsNullOrWhiteSpace(registerdata.fullname))
            {
                return BadRequest(new { message = "Enter a Valid Fullname!" });
            }
            else if (!registerdata.age.HasValue || registerdata.age <= 14 || registerdata.age > 100)
            {
                return BadRequest(new { message = "You are not eligeble!" });
            }
            else if (string.IsNullOrWhiteSpace(registerdata.email) ||
         !System.Text.RegularExpressions.Regex.IsMatch(
             registerdata.email,
             @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            {
                return BadRequest(new { message = "Enter a Valid Email!" });
            }
            else if (string.IsNullOrWhiteSpace(registerdata.mobile) || (registerdata.mobile).Length != 10)
            {
                return BadRequest(new { message = "Enter a valid mobile number" });

            }
            else if (string.IsNullOrWhiteSpace(registerdata.fulladdress) || (registerdata.fulladdress).Length < 5)
            {
                return BadRequest(new { message = "Enter a Valid Address!" });
            }
            else if (string.IsNullOrWhiteSpace(registerdata.hashedpasword))
            {
                return BadRequest(new { message = "Enter a valid password!" });
            }
            //else if (string.IsNullOrWhiteSpace(registerdata.identitykey)) {
            //    return BadRequest(new { message = "Enter a valid key!" });
            //}
            try
            {
                var exist = await registerinterface.CheckUseremailAsync(registerdata);
                if (exist)
                {
                    return BadRequest(new { message = "this email is already registered!" });
                }
            }
            catch { 
                
            }
            try
            {
                var exist = await registerinterface.CheckUsermobilenumAsync(registerdata);
                if (exist)
                {
                    return BadRequest(new { meassage = "this phone number is already registered!" });
                }
            }
            catch
            {

            }
            var identitykey = IdentityKeyGen.GenerateIdentityKey();
            

            var UserResult = await registerinterface.addregisterdata(registerdata, identitykey);
            if (UserResult)
                return Ok(new { message = "User registered successfully",yourkey=""+identitykey});
            else
                return StatusCode(500, new { message = "Error registering user" });
        }
    }
}
