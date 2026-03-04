namespace BarberShop.API.Models;

public class Service
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int DurationMinutes { get; set; }
    public string PhotoUrl { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;
    public List<MasterService> MasterServices { get; set; } = new();
}



