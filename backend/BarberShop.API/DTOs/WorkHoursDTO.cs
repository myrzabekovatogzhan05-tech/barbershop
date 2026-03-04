namespace BarberShop.API.DTOs;

public class WorkHoursDto
{
    public int Id { get; set; }
    public int MasterId { get; set; }
    public DayOfWeek DayOfWeek { get; set; }
    public TimeSpan StartTime { get; set; }
    public TimeSpan EndTime { get; set; }
    public bool IsWorking { get; set; }
}

public class CreateWorkHoursDto
{
    public int MasterId { get; set; }
    public DayOfWeek DayOfWeek { get; set; }
    public TimeSpan StartTime { get; set; }
    public TimeSpan EndTime { get; set; }
    public bool IsWorking { get; set; } = true;
}











