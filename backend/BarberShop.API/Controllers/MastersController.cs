using BarberShop.API.DTOs;
using BarberShop.API.Data;
using BarberShop.API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BarberShop.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class MastersController : ControllerBase
{
    private readonly IMasterService _masterService;
    private readonly IServiceService _serviceService;
    private readonly ApplicationDbContext _context;

    public MastersController(IMasterService masterService, IServiceService serviceService, ApplicationDbContext context)
    {
        _masterService = masterService;
        _serviceService = serviceService;
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<List<MasterDto>>> GetAllMasters()
    {
        var masters = await _masterService.GetAllMastersAsync();
        return Ok(masters);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<MasterDto>> GetMaster(int id)
    {
        try
        {
            var master = await _masterService.GetMasterByIdAsync(id);
            return Ok(master);
        }
        catch (Exception ex)
        {
            return NotFound(new { message = ex.Message });
        }
    }

    [HttpGet("{id}/services")]
    public async Task<ActionResult<List<ServiceDto>>> GetMasterServices(int id)
    {
        try
        {
            var master = await _masterService.GetMasterByIdAsync(id);
            if (master.ServiceIds == null || !master.ServiceIds.Any())
            {
                return Ok(new List<ServiceDto>());
            }
            var allServices = await _serviceService.GetAllServicesAsync();
            var masterServices = allServices.Where(s => master.ServiceIds.Contains(s.Id)).ToList();
            return Ok(masterServices);
        }
        catch (Exception ex)
        {
            return NotFound(new { message = ex.Message });
        }
    }

    [HttpGet("{id}/reviews")]
    public async Task<ActionResult<List<ReviewDto>>> GetMasterReviews(int id)
    {
        try
        {
            var reviews = await _context.Reviews
                .Include(r => r.Booking)
                    .ThenInclude(b => b.Client)
                .Where(r => r.Booking.MasterId == id)
                .OrderByDescending(r => r.CreatedAt)
                .Select(r => new ReviewDto
                {
                    Id = r.Id,
                    BookingId = r.BookingId,
                    Rating = r.Rating,
                    Comment = r.Comment,
                    ClientName = r.Booking.Client != null 
                        ? $"{r.Booking.Client.FirstName} {r.Booking.Client.LastName}" 
                        : r.Booking.ClientName,
                    CreatedAt = r.CreatedAt
                })
                .ToListAsync();

            return Ok(reviews);
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPost]
    [Authorize(Roles = "admin")]
    public async Task<ActionResult<MasterDto>> CreateMaster([FromBody] CreateMasterDto createMasterDto)
    {
        try
        {
            var master = await _masterService.CreateMasterAsync(createMasterDto);
            return CreatedAtAction(nameof(GetMaster), new { id = master.Id }, master);
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPut("{id}")]
    [Authorize(Roles = "admin,master")]
    public async Task<ActionResult<MasterDto>> UpdateMaster(int id, [FromBody] UpdateMasterDto updateMasterDto)
    {
        try
        {
            var master = await _masterService.UpdateMasterAsync(id, updateMasterDto);
            return Ok(master);
        }
        catch (Exception ex)
        {
            return NotFound(new { message = ex.Message });
        }
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "admin")]
    public async Task<IActionResult> DeleteMaster(int id)
    {
        try
        {
            await _masterService.DeleteMasterAsync(id);
            return NoContent();
        }
        catch (Exception ex)
        {
            return NotFound(new { message = ex.Message });
        }
    }
}



