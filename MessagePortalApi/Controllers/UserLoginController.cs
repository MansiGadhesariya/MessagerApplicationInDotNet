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
    public class UserLoginController : ControllerBase
    {
        private readonly ILoginInterface _loginInterface;
        public UserLoginController(ILoginInterface loginInterface)
        {
            _loginInterface = loginInterface;
        }
        [HttpPost("Login")]
        [Authorize]
        public async Task<ActionResult> Loginuser([FromBody] LoginData logindata)
        {
            if (string.IsNullOrWhiteSpace(logindata.emailorphone)) {
                return BadRequest(new { message = "Enter a Valid Mobile Number or Email!" });
            }
            if (string.IsNullOrWhiteSpace(logindata.password))
            {
                return BadRequest(new { message = "Enter a Valid password to login!" });
            }
            var loginres = await _loginInterface.Ckeakuserforlogin(logindata);
            if (loginres)
            {
                return Ok(new { message = "Login Sucessfull!" ,status=true});
            }
            return Ok(new { message = "Please Register before login" });
        }

    }
}
