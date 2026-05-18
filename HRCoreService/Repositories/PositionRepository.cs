using HRCoreService.Data;
using HRCoreService.Models;
using Microsoft.EntityFrameworkCore;

namespace HRCoreService.Repositories;

public class PositionRepository : IPositionRepository
{
    private readonly HRCoreDbContext _context;

    public PositionRepository(HRCoreDbContext context)
    {
        _context = context;
    }

    public async Task<List<Position>> GetAllAsync()
    {
        return await _context.Positions
            .Include(p => p.Department)
            .ToListAsync();
    }

    public async Task<Position?> GetByIdAsync(int id)
    {
        return await _context.Positions
            .Include(p => p.Department)
            .FirstOrDefaultAsync(p => p.Id == id);
    }

    public async Task<Position> CreateAsync(Position position)
    {
        _context.Positions.Add(position);
        await _context.SaveChangesAsync();
        return position;
    }

    public async Task<Position> UpdateAsync(Position position)
    {
        _context.Positions.Update(position);
        await _context.SaveChangesAsync();
        return position;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var pos = await _context.Positions.FindAsync(id);
        if (pos == null) return false;
        pos.IsActive = false;
        await _context.SaveChangesAsync();
        return true;
    }
}