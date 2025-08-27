using System.ComponentModel.DataAnnotations;

namespace RegistrationAPI.Dto
{
    public sealed class UserRegistrationRequest
    {
        
        [Key]
        public required int Id { get; set; }
       
        public required string UserId { get; set; } = string.Empty;
        public required string Name { get; set; } = string.Empty;
        public  required string Email { get; set; } = string.Empty;

        public string Password { get; set; } = string.Empty;
    }
}
