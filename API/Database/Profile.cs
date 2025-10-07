using System.ComponentModel.DataAnnotations;

namespace API.Database;

public class Profile
{
    public Guid Id { get; set; } = Guid.NewGuid();
    
    public int Budget { get; set; }
    public DateOnly BirthDate { get; set; }
    [MaxLength(255)]
    public string Bio { get; set; } = null!;
    
    // Foreign Keys
    public Guid UserId { get; set; }
    public User User { get; set; } = null!;
    
    public int CountryId { get; set; }
    public Country Country { get; set; } = null!;
    
    public int CityId { get; set; }
    public City City { get; set; } = null!;

    public int DistrictId { get; set; }
    public District District { get; set; } = null!;
}