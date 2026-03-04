using BarberShop.API.Models;

namespace BarberShop.API.Repositories;

public interface IMasterRepository
{
    Task<List<Master>> GetAllAsync();
    Task<Master?> GetByIdAsync(int id);
    Task<Master?> GetByUserIdAsync(int userId);
    Task<Master> CreateAsync(Master master);
    Task<Master> UpdateAsync(Master master);
    Task DeleteAsync(int id);
}











