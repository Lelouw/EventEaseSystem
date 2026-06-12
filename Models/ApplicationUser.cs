using Microsoft.AspNetCore.Identity;

namespace EventEaseSystem.Models
{
    public class ApplicationUser: IdentityUser 
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string PhoneNumber { get; set; }
    }
}
