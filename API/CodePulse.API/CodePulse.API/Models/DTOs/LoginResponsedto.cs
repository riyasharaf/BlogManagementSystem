namespace CodePulse.API.Models.DTOs
{
    public class LoginResponsedto
    {
        public string Email { get; set; }

        public List<string> Roles { get; set; }
    }
}
