using AutoMapper;
using BarberShop.API.Data;
using BarberShop.API.DTOs;
using BarberShop.API.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BarberShop.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "admin,master")]
public class WorkHoursController : ControllerBase
{
    private readonly IWorkHoursRepository _workHoursRepository;
    private readonly IMapper _mapper;

    public WorkHoursController(IWorkHoursRepository workHoursRepository, IMapper mapper)
    {
        _workHoursRepository = workHoursRepository;
        _mapper = mapper;
    }

    [HttpGet("masters/{masterId}")]
    public async Task<ActionResult<List<WorkHoursDto>>> GetMasterWorkHours(int masterId)
    {
        var workHours = await _workHoursRepository.GetByMasterIdAsync(masterId);
        return Ok(workHours.Select(wh => _mapper.Map<WorkHoursDto>(wh)));
    }

    [HttpPost]
    [Authorize(Roles = "admin")]
    public async Task<ActionResult<WorkHoursDto>> CreateWorkHours([FromBody] CreateWorkHoursDto createDto)
    {
        var workHours = _mapper.Map<BarberShop.API.Models.WorkHours>(createDto);
        workHours = await _workHoursRepository.CreateAsync(workHours);
        return CreatedAtAction(nameof(GetMasterWorkHours), new { masterId = workHours.MasterId }, _mapper.Map<WorkHoursDto>(workHours));
    }

    [HttpPut("{id}")]
    [Authorize(Roles = "admin")]
    public async Task<ActionResult<WorkHoursDto>> UpdateWorkHours(int id, [FromBody] CreateWorkHoursDto updateDto)
    {
        var workHours = await _workHoursRepository.GetByIdAsync(id);
        if (workHours == null)
        {
            return NotFound();
        }

        workHours.DayOfWeek = updateDto.DayOfWeek;
        workHours.StartTime = updateDto.StartTime;
        workHours.EndTime = updateDto.EndTime;
        workHours.IsWorking = updateDto.IsWorking;

        workHours = await _workHoursRepository.UpdateAsync(workHours);
        return Ok(_mapper.Map<WorkHoursDto>(workHours));
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "admin")]
    public async Task<IActionResult> DeleteWorkHours(int id)
    {
        await _workHoursRepository.DeleteAsync(id);
        return NoContent();
    }
}











