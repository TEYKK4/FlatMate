using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace API.Database;


public class User : IdentityUser<Guid>
{
    public override Guid Id { get; set; } = Guid.NewGuid();

    [MaxLength(63)] 
    public string FirstName { get; set; } = null!;
    [MaxLength(63)] 
    public string? LastName { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    
    // Foreign Keys
    public Guid ProfileId { get; set; }
    public Profile? Profile { get; set; }
    
    public int FromCountryId { get; set; }
    public Country? FromCountry { get; set; }
    
    // Navigation Properties
    public ICollection<Listing> Listings { get; } = new List<Listing>();
    public ICollection<Listing> SavedListings { get; } = new List<Listing>();
}