using System.Runtime.CompilerServices;

namespace RegistrationAPI.Dto
{
    public class UserRegistrationDto
    {
        public int Id { get; set; } 
        public string UserId { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;

        public string Password { get; set; } = string.Empty;

        public UserRegistrationDto(string userId, string name , string email, string password)
        {

            Password = password;
            Name = name;
            Email = email;
            UserId = userId;
        }
    }
}
