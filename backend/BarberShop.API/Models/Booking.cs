namespace BarberShop.API.Models;

public class Booking
{
    public int Id { get; set; }
    public int? ClientId { get; set; }
    public User? Client { get; set; }
    public int MasterId { get; set; }
    public Master Master { get; set; } = null!;
    public int ServiceId { get; set; }
    public Service Service { get; set; } = null!;
    public DateTime DateTime { get; set; }
    public string ClientName { get; set; } = string.Empty;
    public string ClientPhone { get; set; } = string.Empty;
    public string Status { get; set; } = "pending"; // pending, confirmed, completed, cancelled
    public string? Notes { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}



