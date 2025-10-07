using System.ComponentModel.DataAnnotations;

namespace API.Database;

public class Country
{
    public int Id { get; set; }
    
    [MaxLength(63)]
    public string CountryName { get; set; } = null!;
    
    // Navigation Properties
    public ICollection<Listing> Listings { get; } = new List<Listing>();
    public ICollection<Profile> Profiles { get; } = new List<Profile>();
    public ICollection<City> Cities { get; } = new List<City>();
    public ICollection<User> Users { get; } = new List<User>();
}