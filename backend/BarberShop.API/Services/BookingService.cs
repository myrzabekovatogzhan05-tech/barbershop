using AutoMapper;
using BarberShop.API.Data;
using BarberShop.API.DTOs;
using BarberShop.API.Models;
using BarberShop.API.Repositories;
using Microsoft.EntityFrameworkCore;

namespace BarberShop.API.Services;

public class BookingService : IBookingService
{
    private readonly IBookingRepository _bookingRepository;
    private readonly IMasterRepository _masterRepository;
    private readonly IServiceRepository _serviceRepository;
    private readonly IWorkHoursRepository _workHoursRepository;
    private readonly ApplicationDbContext _context;
    private readonly IMapper _mapper;

    public BookingService(
        IBookingRepository bookingRepository,
        IMasterRepository masterRepository,
        IServiceRepository serviceRepository,
        IWorkHoursRepository workHoursRepository,
        ApplicationDbContext context,
        IMapper mapper)
    {
        _bookingRepository = bookingRepository;
        _masterRepository = masterRepository;
        _serviceRepository = serviceRepository;
        _workHoursRepository = workHoursRepository;
        _context = context;
        _mapper = mapper;
    }

    public async Task<List<TimeSlotDto>> GetAvailableTimeSlotsAsync(int masterId, DateTime date)
    {
        var master = await _masterRepository.GetByIdAsync(masterId);
        if (master == null)
        {
            throw new Exception("Шебер табылмады");
        }

        var dayOfWeek = date.DayOfWeek;
        var workHours = await _workHoursRepository.GetByMasterIdAsync(masterId);
        var dayWorkHours = workHours.FirstOrDefault(wh => wh.DayOfWeek == dayOfWeek && wh.IsWorking);

        if (dayWorkHours == null)
        {
            return new List<TimeSlotDto>();
        }

        // Check for exceptions
        var exception = await _context.WorkExceptions
            .FirstOrDefaultAsync(e => e.MasterId == masterId && e.Date.Date == date.Date);
        
        if (exception != null && !exception.IsWorking)
        {
            return new List<TimeSlotDto>();
        }

        var slots = new List<TimeSlotDto>();
        var startTime = date.Date.Add(dayWorkHours.StartTime);
        var endTime = date.Date.Add(dayWorkHours.EndTime);
        var slotDuration = TimeSpan.FromMinutes(30); // 30-minute slots

        var currentTime = startTime;
        while (currentTime.AddMinutes(30) <= endTime)
        {
            // Check if slot is available (no existing bookings)
            var isAvailable = await _bookingRepository.IsSlotAvailableAsync(masterId, currentTime, 30);
            
            slots.Add(new TimeSlotDto
            {
                DateTime = currentTime,
                IsAvailable = isAvailable && currentTime > DateTime.Now
            });

            currentTime = currentTime.Add(slotDuration);
        }

        return slots;
    }

    public async Task<BookingDto> CreateBookingAsync(int? clientId, CreateBookingDto createBookingDto)
    {
        var master = await _masterRepository.GetByIdAsync(createBookingDto.MasterId);
        if (master == null || !master.IsActive)
        {
            throw new Exception("Шебер табылмады немесе белсенді емес");
        }

        var service = await _serviceRepository.GetByIdAsync(createBookingDto.ServiceId);
        if (service == null || !service.IsActive)
        {
            throw new Exception("Қызмет табылмады немесе белсенді емес");
        }

        // Check if slot is available
        var isAvailable = await _bookingRepository.IsSlotAvailableAsync(
            createBookingDto.MasterId, 
            createBookingDto.DateTime, 
            service.DurationMinutes);

        if (!isAvailable)
        {
            throw new Exception("Уақыт слоты қолжетімсіз");
        }

        if (string.IsNullOrEmpty(createBookingDto.ClientName) || string.IsNullOrEmpty(createBookingDto.ClientPhone))
        {
            throw new Exception("Клиент аты мен телефоны міндетті");
        }

        var booking = _mapper.Map<Booking>(createBookingDto);
        booking.ClientId = clientId;
        booking.ClientName = createBookingDto.ClientName;
        booking.ClientPhone = createBookingDto.ClientPhone;
        booking.Status = "pending";
        booking.CreatedAt = DateTime.UtcNow;

        booking = await _bookingRepository.CreateAsync(booking);
        var bookingDto = await GetBookingDtoAsync(booking.Id);

        return bookingDto;
    }

    public async Task<List<BookingDto>> GetUserBookingsAsync(int userId)
    {
        var bookings = await _bookingRepository.GetByClientIdAsync(userId);
        return bookings.Select(b => _mapper.Map<BookingDto>(b)).ToList();
    }

    public async Task<List<BookingDto>> GetMasterBookingsAsync(int masterId, DateTime? date = null)
    {
        List<Booking> bookings;
        if (date.HasValue)
        {
            bookings = await _bookingRepository.GetByMasterIdAndDateAsync(masterId, date.Value);
        }
        else
        {
            bookings = await _bookingRepository.GetByMasterIdAsync(masterId);
        }

        return bookings.Select(b => _mapper.Map<BookingDto>(b)).ToList();
    }

    public async Task<List<BookingDto>> GetAllBookingsAsync()
    {
        var bookings = await _bookingRepository.GetAllAsync();
        if (bookings == null || !bookings.Any())
        {
            return new List<BookingDto>();
        }
        
        return bookings
            .Select(b => _mapper.Map<BookingDto>(b))
            .Where(dto => dto != null)
            .OrderByDescending(b => b.DateTime)
            .ToList();
    }

    public async Task<BookingDto> UpdateBookingStatusAsync(int bookingId, string status)
    {
        var booking = await _bookingRepository.GetByIdAsync(bookingId);
        if (booking == null)
        {
            throw new Exception("Брондау табылмады");
        }

        booking.Status = status;
        booking = await _bookingRepository.UpdateAsync(booking);

        return await GetBookingDtoAsync(booking.Id);
    }

    public async Task<bool> CancelBookingAsync(int bookingId, int userId)
    {
        var booking = await _bookingRepository.GetByIdAsync(bookingId);
        if (booking == null)
        {
            throw new Exception("Брондау табылмады");
        }

        if (booking.ClientId != userId && booking.Master.UserId != userId)
        {
            throw new Exception("Бұл брондауды бас тартуға рұқсат жоқ");
        }

        booking.Status = "cancelled";
        await _bookingRepository.UpdateAsync(booking);

        return true;
    }

    private async Task<BookingDto> GetBookingDtoAsync(int bookingId)
    {
        var booking = await _bookingRepository.GetByIdAsync(bookingId);
        if (booking == null)
        {
            throw new Exception("Брондау табылмады");
        }
        return _mapper.Map<BookingDto>(booking);
    }
}


