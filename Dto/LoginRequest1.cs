using System.ComponentModel.DataAnnotations;

namespace RegistrationAPI.Dto;

    public sealed class LoginRequest1
{
    [Required]
    public string UserId { get; set; }

    [StringLength(maximumLength: 100, MinimumLength = 2)]
    public string Password { get; set; }

}

