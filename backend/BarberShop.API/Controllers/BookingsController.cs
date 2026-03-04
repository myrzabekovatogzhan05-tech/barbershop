using BarberShop.API.DTOs;
using BarberShop.API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace BarberShop.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class BookingsController : ControllerBase
{
    private readonly IBookingService _bookingService;

    public BookingsController(IBookingService bookingService)
    {
        _bookingService = bookingService;
    }

    [HttpGet("all")]
    [Authorize(Roles = "admin")]
    public async Task<ActionResult<List<BookingDto>>> GetAllBookings()
    {
        try
        {
            var userId = User?.FindFirstValue(ClaimTypes.NameIdentifier);
            var userRole = User?.FindFirstValue(ClaimTypes.Role);
            var userEmail = User?.FindFirstValue(ClaimTypes.Email);
            
            Console.WriteLine($"[GetAllBookings] UserId: {userId}, Role: {userRole}, Email: {userEmail}");
            
            if (string.IsNullOrEmpty(userRole) || userRole != "admin")
            {
                Console.WriteLine($"[GetAllBookings] Access denied. User role: {userRole}");
                return StatusCode(403, new { message = "Тек әкімшілер барлық брондауларға қол жеткізе алады" });
            }
            
            Console.WriteLine("[GetAllBookings] Fetching bookings from service...");
            var bookings = await _bookingService.GetAllBookingsAsync();
            Console.WriteLine($"[GetAllBookings] Found {bookings?.Count ?? 0} bookings");
            
            return Ok(bookings ?? new List<BookingDto>());
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[GetAllBookings] Exception: {ex.Message}");
            Console.WriteLine($"[GetAllBookings] StackTrace: {ex.StackTrace}");
            if (ex.InnerException != null)
            {
                Console.WriteLine($"[GetAllBookings] InnerException: {ex.InnerException.Message}");
            }
            return StatusCode(500, new { message = ex.Message, details = ex.StackTrace });
        }
    }

    [HttpGet("my")]
    public async Task<ActionResult<List<BookingDto>>> GetMyBookings()
    {
        try
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var bookings = await _bookingService.GetUserBookingsAsync(userId);
            return Ok(bookings);
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpGet("masters/{masterId}/slots")]
    [AllowAnonymous]
    public async Task<ActionResult<List<TimeSlotDto>>> GetAvailableSlots(int masterId, [FromQuery] DateTime date)
    {
        try
        {
            var slots = await _bookingService.GetAvailableTimeSlotsAsync(masterId, date);
            return Ok(slots);
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpGet("masters/{masterId}")]
    [Authorize(Roles = "master,admin")]
    public async Task<ActionResult<List<BookingDto>>> GetMasterBookings(int masterId, [FromQuery] DateTime? date = null)
    {
        try
        {
            var bookings = await _bookingService.GetMasterBookingsAsync(masterId, date);
            return Ok(bookings);
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<BookingDto>> GetBooking(int id)
    {
        try
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var userRole = User.FindFirstValue(ClaimTypes.Role)!;
            
            List<BookingDto> bookings;
            if (userRole == "client")
            {
                bookings = await _bookingService.GetUserBookingsAsync(userId);
            }
            else
            {
                // For master/admin, we need to get masterId from userId
                // For simplicity, get all bookings and filter by user access
                bookings = await _bookingService.GetUserBookingsAsync(userId);
            }
            
            var booking = bookings.FirstOrDefault(b => b.Id == id);
            if (booking == null)
            {
                return NotFound(new { message = "Брондау табылмады" });
            }
            
            return Ok(booking);
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPut("{id:int}/status")]
    [Authorize(Roles = "master,admin")]
    public async Task<ActionResult<BookingDto>> UpdateBookingStatus(int id, [FromBody] UpdateBookingStatusDto updateDto)
    {
        try
        {
            var booking = await _bookingService.UpdateBookingStatusAsync(id, updateDto.Status);
            return Ok(booking);
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPost]
    [AllowAnonymous]
    public async Task<ActionResult<BookingDto>> CreateBooking([FromBody] CreateBookingDto createBookingDto)
    {
        try
        {
            int? userId = null;
            if (User.Identity?.IsAuthenticated == true)
            {
                var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
                if (!string.IsNullOrEmpty(userIdClaim))
                {
                    userId = int.Parse(userIdClaim);
                }
            }
            var booking = await _bookingService.CreateBookingAsync(userId, createBookingDto);
            return CreatedAtAction(nameof(GetBooking), new { id = booking.Id }, booking);
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> CancelBooking(int id)
    {
        try
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            await _bookingService.CancelBookingAsync(id, userId);
            return NoContent();
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
}

