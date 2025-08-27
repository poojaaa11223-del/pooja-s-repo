using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Mvc;
using RegistrationAPI.Data;
using RegistrationAPI.Dto;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace RegistrationAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LoginController : ControllerBase
    {
        private readonly AppDbContext _context;


        public LoginController(AppDbContext appDbcontext)
        {
            _context = appDbcontext ?? throw new ArgumentNullException(nameof(appDbcontext));

        }
        [HttpPost]

        public IActionResult fatch([FromBody] LoginRequest1 model)
        {
            var logincheck = _context.UserRegistration.FirstOrDefault(l=>l.UserId == model.UserId  && l.Password == model.Password); 

            if (logincheck == null)
            {
                return BadRequest("User not found");
            }

            return Ok ("Login Success");   

     


        }
    }
}

