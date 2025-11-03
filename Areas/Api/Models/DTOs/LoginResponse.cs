namespace EcommerceCheckOut.MVC.Models.DTOs
{
    public class LoginResponse
    {
        public string Token { get; set; }
        public string Email { get; set; }
        public string FullName { get; set; }
        public string Role { get; set; }

        public LoginResponse(string token, string email, string fullName, string role)
        {
            Token = token;
            Email = email;
            FullName = fullName;
            Role = role;
        }
    }
}
