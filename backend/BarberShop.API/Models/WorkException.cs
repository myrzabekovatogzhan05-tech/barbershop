namespace BarberShop.API.Models;

public class WorkException
{
    public int Id { get; set; }
    public int MasterId { get; set; }
    public Master Master { get; set; } = null!;
    public DateTime Date { get; set; }
    public bool IsWorking { get; set; } = false;
    public string? Reason { get; set; }
}











