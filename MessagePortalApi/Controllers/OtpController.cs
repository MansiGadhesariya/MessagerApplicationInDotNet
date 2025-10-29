using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Webapipractice2.interfaces;
using Webapipractice2.Models;

namespace Webapipractice2.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OtpController : ControllerBase
    {
        private readonly Iotpnterface _iotpnterface;
        public OtpController(Iotpnterface iotpnterface)
        {
            this._iotpnterface = iotpnterface;
        }

        [HttpPost("otpgen")]
        [Authorize]
        public async Task<ActionResult> Otpgen([FromBody] OtpgenInput otpgen)
        {
            var userresult = await _iotpnterface.SendOtp(otpgen);

            if (userresult != null)
            {
                return Ok(new { message = "OTP generated successfully to " + userresult });
            }

            return BadRequest(new { message = "Failed to generate OTP. Please try again." });
        }
    }

    }
