using Microsoft.AspNetCore.Identity;

namespace PIS.Models
{
    public class ApplicationUser : IdentityUser
    {
        public string TCKN { get; set; }=String.Empty;

    }
}
