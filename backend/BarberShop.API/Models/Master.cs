namespace BarberShop.API.Models;

public class Master
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public User User { get; set; } = null!;
    public string Specialization { get; set; } = string.Empty;
    public string Bio { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string PhotoUrl { get; set; } = string.Empty;
    public string Skills { get; set; } = string.Empty;
    public int ExperienceYears { get; set; }
    public bool IsActive { get; set; } = true;
    public List<MasterService> MasterServices { get; set; } = new();
}



