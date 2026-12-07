using Microsoft.AspNetCore.Identity;

namespace Papertrail.Data.Models;

public class ApplicationUser : IdentityUser
{
    public string? BusinessName { get; set; }

    public ICollection<Client> Clients { get; set; } = new List<Client>();
}