namespace BarberShop.API.Models;

public class WorkHours
{
    public int Id { get; set; }
    public int MasterId { get; set; }
    public Master Master { get; set; } = null!;
    public DayOfWeek DayOfWeek { get; set; }
    public TimeSpan StartTime { get; set; }
    public TimeSpan EndTime { get; set; }
    public bool IsWorking { get; set; } = true;
}









