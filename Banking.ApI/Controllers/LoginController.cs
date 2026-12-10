using Microsoft.AspNetCore.Mvc;

namespace Banking.ApI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class LoginController : ControllerBase
    {
        [HttpGet]
        [Route("SignIn")]
        public IActionResult SignIn()
        {
            if (User.Identity?.IsAuthenticated == true)
            {
                return Ok("YOu are already authenticated");
            }
            else
            {
                AuthentictionService authserice = new AuthentictionService();
                string? token = authserice.GenerateToken();
                return Ok(token);
            }
        }
    }
}
