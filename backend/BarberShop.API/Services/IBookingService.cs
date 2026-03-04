using BarberShop.API.DTOs;

namespace BarberShop.API.Services;

public interface IBookingService
{
    Task<List<TimeSlotDto>> GetAvailableTimeSlotsAsync(int masterId, DateTime date);
    Task<BookingDto> CreateBookingAsync(int? clientId, CreateBookingDto createBookingDto);
    Task<List<BookingDto>> GetUserBookingsAsync(int userId);
    Task<List<BookingDto>> GetMasterBookingsAsync(int masterId, DateTime? date = null);
    Task<List<BookingDto>> GetAllBookingsAsync();
    Task<BookingDto> UpdateBookingStatusAsync(int bookingId, string status);
    Task<bool> CancelBookingAsync(int bookingId, int userId);
}


