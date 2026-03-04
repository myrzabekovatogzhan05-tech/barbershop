using BarberShop.API.Data;
using BarberShop.API.Models;
using Microsoft.EntityFrameworkCore;

namespace BarberShop.API.Repositories;

public class MasterRepository : IMasterRepository
{
    private readonly ApplicationDbContext _context;

    public MasterRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<Master>> GetAllAsync()
    {
        return await _context.Masters
            .Include(m => m.User)
            .Include(m => m.MasterServices).ThenInclude(ms => ms.Service)
            .Where(m => m.IsActive)
            .ToListAsync();
    }

    public async Task<Master?> GetByIdAsync(int id)
    {
        return await _context.Masters
            .Include(m => m.User)
            .Include(m => m.MasterServices).ThenInclude(ms => ms.Service)
            .FirstOrDefaultAsync(m => m.Id == id);
    }

    public async Task<Master?> GetByUserIdAsync(int userId)
    {
        return await _context.Masters
            .Include(m => m.User)
            .FirstOrDefaultAsync(m => m.UserId == userId);
    }

    public async Task<Master> CreateAsync(Master master)
    {
        _context.Masters.Add(master);
        await _context.SaveChangesAsync();
        return master;
    }

    public async Task<Master> UpdateAsync(Master master)
    {
        _context.Masters.Update(master);
        await _context.SaveChangesAsync();
        return master;
    }

    public async Task DeleteAsync(int id)
    {
        var master = await _context.Masters.FindAsync(id);
        if (master != null)
        {
            _context.Masters.Remove(master);
            await _context.SaveChangesAsync();
        }
    }
}



