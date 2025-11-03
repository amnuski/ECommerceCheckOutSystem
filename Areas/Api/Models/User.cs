using System;
using System.Collections.Generic;

namespace EcommerceCheckOut.MVC.Models
{
    public class User
    {
        public int Id { get; set; }
        
        public string Role { get; set; } = "User"; // default role


        public string Email { get; set; } = string.Empty;

        public string PasswordHash { get; set; } = string.Empty;

        public string FullName { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation property (relationship with Orders)
        public ICollection<Order> Orders { get; set; } = new List<Order>();
    }
}
