using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
namespace Banking.ApI.Controllers
{
    [Authorize(Roles = "Admin")]
    [ApiController]
    [Route("api/[controller]")] 
    public class FinanceController : ControllerBase
    {

        [HttpGet]
        [Route("GetAccountBalance")]
        public IActionResult GetAccountBalance()
        {
            var isAuthetniction = HttpContext.User.Identity.IsAuthenticated;
            if (isAuthetniction)
            {
                return Ok(new
                {
                    AccountHolder = User.Identity.Name,
                    AccountNumber = "XXXX1234",
                    Balance = 50000
                });
            }
            else
            {
                return Unauthorized("User is not Authenticated");
            }
        }


        //[AllowAnonymous]
        
        
        
        [Authorize(Roles = "Admin")]
        [HttpGet]
        [Route("PublicInfo")]
        public IActionResult PublicInfo()
        {
                return Ok("TESt");
        }
    }
}
