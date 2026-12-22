using Microsoft.AspNetCore.Identity;

namespace ECommerce.Infrastructure.Identity.Enitites
{
    public class ApplicationUser : IdentityUser
    {
        public string FirstName { get; set; } = default!;
        public string LastName { get; set; } = default!;
        public Address UserAddress { get; set; }

    }
}
