using Microsoft.AspNetCore.Mvc;

namespace Enterprise.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        [HttpPost("login")]
        public ActionResult Login()
        {
            return Ok("Login");
        }

        [HttpPost("register")]
        public ActionResult Register()
        {
            return Ok("Register");
        }
    }
}