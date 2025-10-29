using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Webapipractice2.services;
using Webapipractice2.Models;

namespace Webapipractice2.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TokengenController : ControllerBase
    {
        private readonly TokenGenerater _token;

      
        public TokengenController(TokenGenerater token)
        {
            _token = token;
        }

        [HttpPost("GetToken")]
        public ActionResult Post([FromBody] Tokenreq token)
        {
           
            

            

            string access_token = _token.GenerateToken("sudar", "sudar@6543", 2);

            var access_token2 = access_token;

            
            

            return Ok(new { message = access_token2 });
        }

    }
}
