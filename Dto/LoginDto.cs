namespace RegistrationAPI.Dto
{
    public class LoginDto
    {
        public string UserId { get; set; }
        public string Password { get; set; }

        public LoginDto(string userid, string password)
        {

            UserId = userid;
            Password = password;
        }
    }
}
