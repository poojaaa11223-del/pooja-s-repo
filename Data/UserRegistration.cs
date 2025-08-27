using System.ComponentModel.DataAnnotations;

namespace RegistrationAPI.Data
{
    public class UserRegistration
    {
        [Key]
        public  required int Id { get; set; }
        public string UserId { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;

        public string Password { get; set; } = string.Empty;

    }
}
