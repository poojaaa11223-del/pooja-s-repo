using Microsoft.AspNetCore.Mvc;
using RegistrationAPI.Data;
using RegistrationAPI.Dto;



// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace RegistrationAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public sealed class UserRegistrationController : ControllerBase
    {
        private readonly AppDbContext _context;



        public UserRegistrationController(AppDbContext appDbContext)
        {
            _context = appDbContext ?? throw new ArgumentNullException(nameof(appDbContext));

        }

        [HttpPost]

        public IActionResult Create([FromBody] UserRegistrationRequest model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);

            }

            UserRegistration reg = new UserRegistration()
            {
                Id = model.Id,
                UserId = model.UserId,
                Name = model.Name,
                Password = model.Password,
                Email = model.Email


            };

            _context.UserRegistration.Add(reg);
            _context.SaveChanges();

            return Ok("Registration successful");
        }

    }


}
