using System.ComponentModel.DataAnnotations;

namespace API.Database;

public class City
{
    public int Id { get; set; }
    
    [MaxLength(63)]
    public string CityName { get; set; } = null!;
    
    // Foreign Keys
    public int CountryId { get; set; }
    public Country Country { get; set; } = null!;
    
    // Navigation Properties
    public ICollection<Listing> Listings { get; } = new List<Listing>();
    public ICollection<Profile> Profiles { get; } = new List<Profile>();
    public ICollection<District> Districts { get; } = new List<District>();
}