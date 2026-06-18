using Microsoft.AspNetCore.Identity;

namespace BulkyBooks.Models
{
    public class ApplicationUser: IdentityUser
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
       // public string EmailAddress { get; set; }
       // public string Password { get; set; }
    }
}
