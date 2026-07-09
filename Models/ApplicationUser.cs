using Microsoft.AspNetCore.Identity;

namespace BookstoreCatalog.Mvc.Models;

public class ApplicationUser : IdentityUser
{
    public string? FullName { get; set; }
}
