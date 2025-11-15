using Microsoft.AspNetCore.Identity;

namespace BookStoreWebApi.Models
{
    public class ApplicationUser:IdentityUser
    {
       
    
        public string FullName { get; set; }

   
        public string Address { get; set; }

        // Navigation property
      public virtual Writer Writer { get; set; }
    }
}
