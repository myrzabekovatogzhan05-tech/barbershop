using BarberShop.API.Models;

namespace BarberShop.API.Repositories;

public interface IWorkHoursRepository
{
    Task<List<WorkHours>> GetByMasterIdAsync(int masterId);
    Task<WorkHours?> GetByIdAsync(int id);
    Task<WorkHours> CreateAsync(WorkHours workHours);
    Task<WorkHours> UpdateAsync(WorkHours workHours);
    Task DeleteAsync(int id);
    Task DeleteByMasterIdAsync(int masterId);
}











