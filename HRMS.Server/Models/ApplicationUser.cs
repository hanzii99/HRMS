using Microsoft.AspNetCore.Identity;

namespace HRMS.Server.Models
{
    public class ApplicationUser : IdentityUser
    {
        public string FullName { get; set; } = string.Empty;
    }
}