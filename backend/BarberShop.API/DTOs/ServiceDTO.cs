namespace BarberShop.API.DTOs;

public class ServiceDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int DurationMinutes { get; set; }
    public string PhotoUrl { get; set; } = string.Empty;
    public bool IsActive { get; set; }
}

public class CreateServiceDto
{
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int DurationMinutes { get; set; }
    public string PhotoUrl { get; set; } = string.Empty;
}

public class UpdateServiceDto
{
    public string? Name { get; set; }
    public string? Description { get; set; }
    public decimal? Price { get; set; }
    public int? DurationMinutes { get; set; }
    public string? PhotoUrl { get; set; }
    public bool? IsActive { get; set; }
}



