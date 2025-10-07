using System.ComponentModel.DataAnnotations;

namespace API.Database;

public class District
{
    public int Id { get; set; }
    
    [MaxLength(63)]
    public string DistrictName { get; set; } = null!;
    
    public int CityId { get; set; }
    public City City { get; set; } = null!;
    
    // Navigation Properties
    public ICollection<Listing> Listings { get; } = new List<Listing>();
    public ICollection<Profile> Profiles { get; } = new List<Profile>();
}