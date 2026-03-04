using BarberShop.API.Models;

namespace BarberShop.API.Repositories;

public interface IBookingRepository
{
    Task<List<Booking>> GetAllAsync();
    Task<Booking?> GetByIdAsync(int id);
    Task<List<Booking>> GetByClientIdAsync(int clientId);
    Task<List<Booking>> GetByMasterIdAsync(int masterId);
    Task<List<Booking>> GetByMasterIdAndDateAsync(int masterId, DateTime date);
    Task<bool> IsSlotAvailableAsync(int masterId, DateTime dateTime, int durationMinutes, int? excludeBookingId = null);
    Task<Booking> CreateAsync(Booking booking);
    Task<Booking> UpdateAsync(Booking booking);
    Task DeleteAsync(int id);
}











