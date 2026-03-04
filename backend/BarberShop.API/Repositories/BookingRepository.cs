using BarberShop.API.Data;
using BarberShop.API.Models;
using Microsoft.EntityFrameworkCore;

namespace BarberShop.API.Repositories;

public class BookingRepository : IBookingRepository
{
    private readonly ApplicationDbContext _context;

    public BookingRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<Booking>> GetAllAsync()
    {
        return await _context.Bookings
            .Include(b => b.Client)
            .Include(b => b.Master).ThenInclude(m => m.User)
            .Include(b => b.Service)
            .ToListAsync();
    }

    public async Task<Booking?> GetByIdAsync(int id)
    {
        return await _context.Bookings
            .Include(b => b.Client)
            .Include(b => b.Master).ThenInclude(m => m.User)
            .Include(b => b.Service)
            .FirstOrDefaultAsync(b => b.Id == id);
    }

    public async Task<List<Booking>> GetByClientIdAsync(int clientId)
    {
        return await _context.Bookings
            .Include(b => b.Master).ThenInclude(m => m.User)
            .Include(b => b.Service)
            .Where(b => b.ClientId == clientId)
            .OrderByDescending(b => b.DateTime)
            .ToListAsync();
    }

    public async Task<List<Booking>> GetByMasterIdAsync(int masterId)
    {
        return await _context.Bookings
            .Include(b => b.Client)
            .Include(b => b.Service)
            .Where(b => b.MasterId == masterId)
            .OrderBy(b => b.DateTime)
            .ToListAsync();
    }

    public async Task<List<Booking>> GetByMasterIdAndDateAsync(int masterId, DateTime date)
    {
        var startOfDay = date.Date;
        var endOfDay = startOfDay.AddDays(1);
        
        return await _context.Bookings
            .Include(b => b.Client)
            .Include(b => b.Service)
            .Where(b => b.MasterId == masterId && 
                       b.DateTime >= startOfDay && 
                       b.DateTime < endOfDay &&
                       b.Status != "cancelled")
            .OrderBy(b => b.DateTime)
            .ToListAsync();
    }

    public async Task<bool> IsSlotAvailableAsync(int masterId, DateTime dateTime, int durationMinutes, int? excludeBookingId = null)
    {
        var endTime = dateTime.AddMinutes(durationMinutes);
        
        var conflictingBookings = await _context.Bookings
            .Where(b => b.MasterId == masterId &&
                       b.Status != "cancelled" &&
                       b.Id != excludeBookingId &&
                       ((b.DateTime <= dateTime && b.DateTime.AddMinutes(b.Service.DurationMinutes) > dateTime) ||
                        (b.DateTime < endTime && b.DateTime >= dateTime)))
            .AnyAsync();

        return !conflictingBookings;
    }

    public async Task<Booking> CreateAsync(Booking booking)
    {
        _context.Bookings.Add(booking);
        await _context.SaveChangesAsync();
        return booking;
    }

    public async Task<Booking> UpdateAsync(Booking booking)
    {
        _context.Bookings.Update(booking);
        await _context.SaveChangesAsync();
        return booking;
    }

    public async Task DeleteAsync(int id)
    {
        var booking = await _context.Bookings.FindAsync(id);
        if (booking != null)
        {
            _context.Bookings.Remove(booking);
            await _context.SaveChangesAsync();
        }
    }
}











