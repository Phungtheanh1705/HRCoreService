using HRCoreService.Data;
using HRCoreService.Models;
using Microsoft.EntityFrameworkCore;

namespace HRCoreService.Repositories;

public class DepartmentRepository : IDepartmentRepository
{
    private readonly HRCoreDbContext _context;

    public DepartmentRepository(HRCoreDbContext context)
    {
        _context = context;
    }

    public async Task<List<Department>> GetAllAsync()
    {
        return await _context.Departments
            .Where(d => d.IsActive)
            .ToListAsync();
    }

    public async Task<Department?> GetByIdAsync(int id)
    {
        return await _context.Departments.FindAsync(id);
    }

    public async Task<Department> CreateAsync(Department department)
    {
        _context.Departments.Add(department);
        await _context.SaveChangesAsync();
        return department;
    }

    public async Task<Department> UpdateAsync(Department department)
    {
        _context.Departments.Update(department);
        await _context.SaveChangesAsync();
        return department;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var dept = await _context.Departments.FindAsync(id);
        if (dept == null) return false;
        dept.IsActive = false;
        await _context.SaveChangesAsync();
        return true;
    }
}