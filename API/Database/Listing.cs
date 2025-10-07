using System.ComponentModel.DataAnnotations;

namespace API.Database;

public class Listing
{
    public Guid Id { get; set; } = Guid.NewGuid();
    
    public int Bedrooms { get; set; }
    [MaxLength(255)]
    public string Description { get; set; } = null!;
    public int Price { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    
    // Foreign Keys
    public Guid UserId { get; set; }
    public User User { get; set; } = null!;
    
    public int CountryId { get; set; }
    public Country Country { get; set; } = null!;
    
    public int CityId { get; set; }
    public City City { get; set; } = null!;

    public int DistrictId { get; set; }
    public District District { get; set; } = null!;

    // Navigation Properties
    public ICollection<User> SavedByUsers { get; } = new List<User>();
}