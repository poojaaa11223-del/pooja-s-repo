using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RegistrationAPI.Data
{
    public class Login
    {
        internal object password;

        public int Id { get; set; }

        [Required]
        [Column(TypeName = "nvarchar(100)")]
        public string UserId { get; set; } = string.Empty;

        [Required]
        public string Password { get; set; } = string.Empty;
    }
}