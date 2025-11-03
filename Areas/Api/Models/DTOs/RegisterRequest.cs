namespace EcommerceCheckOut.MVC.Models.DTOs
{
    public class RegisterRequest
    {
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string? Role { get; set; } // Optional, defaults to "User"
    }
}
