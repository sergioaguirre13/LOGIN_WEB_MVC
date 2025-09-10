using Microsoft.AspNetCore.Identity;

namespace LOGIN_WEB.Models
{
    public class Users : IdentityUser
    {
        public string fullName { get; set; }
    }
}
