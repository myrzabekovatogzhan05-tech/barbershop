using BarberShop.API.Data;
using BarberShop.API.Models;
using Microsoft.EntityFrameworkCore;

namespace BarberShop.API.Repositories;

public class WorkHoursRepository : IWorkHoursRepository
{
    private readonly ApplicationDbContext _context;

    public WorkHoursRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<WorkHours>> GetByMasterIdAsync(int masterId)
    {
        return await _context.WorkHours
            .Where(wh => wh.MasterId == masterId)
            .ToListAsync();
    }

    public async Task<WorkHours?> GetByIdAsync(int id)
    {
        return await _context.WorkHours.FindAsync(id);
    }

    public async Task<WorkHours> CreateAsync(WorkHours workHours)
    {
        _context.WorkHours.Add(workHours);
        await _context.SaveChangesAsync();
        return workHours;
    }

    public async Task<WorkHours> UpdateAsync(WorkHours workHours)
    {
        _context.WorkHours.Update(workHours);
        await _context.SaveChangesAsync();
        return workHours;
    }

    public async Task DeleteAsync(int id)
    {
        var workHours = await _context.WorkHours.FindAsync(id);
        if (workHours != null)
        {
            _context.WorkHours.Remove(workHours);
            await _context.SaveChangesAsync();
        }
    }

    public async Task DeleteByMasterIdAsync(int masterId)
    {
        var workHours = await _context.WorkHours.Where(wh => wh.MasterId == masterId).ToListAsync();
        _context.WorkHours.RemoveRange(workHours);
        await _context.SaveChangesAsync();
    }
}











