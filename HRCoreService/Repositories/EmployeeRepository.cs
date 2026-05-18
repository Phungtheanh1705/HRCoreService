using HRCoreService.Data;
using HRCoreService.Models;
using Microsoft.EntityFrameworkCore;

namespace HRCoreService.Repositories;

public class EmployeeRepository : IEmployeeRepository
{
    private readonly HRCoreDbContext _context;

    public EmployeeRepository(HRCoreDbContext context)
    {
        _context = context;
    }

    public async Task<(List<Employee> items, int total)> GetAllAsync(
        int? departmentId, string? status, int page, int pageSize)
    {
        var query = _context.Employees
            .Include(e => e.Department)
            .Include(e => e.Position)
            .AsQueryable();

        if (departmentId.HasValue)
            query = query.Where(e => e.DepartmentId == departmentId.Value);

        if (!string.IsNullOrEmpty(status))
            query = query.Where(e => e.Status == status);

        var total = await query.CountAsync();
        var items = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return (items, total);
    }

    public async Task<Employee?> GetByIdAsync(int id)
    {
        return await _context.Employees
            .Include(e => e.Department)
            .Include(e => e.Position)
            .FirstOrDefaultAsync(e => e.Id == id);
    }

    public async Task<bool> EmailExistsAsync(string email, int? excludeId = null)
    {
        return await _context.Employees
            .AnyAsync(e => e.Email == email && (excludeId == null || e.Id != excludeId));
    }

    public async Task<Employee> CreateAsync(Employee employee)
    {
        _context.Employees.Add(employee);
        await _context.SaveChangesAsync();
        return employee;
    }

    public async Task<Employee> UpdateAsync(Employee employee)
    {
        _context.Employees.Update(employee);
        await _context.SaveChangesAsync();
        return employee;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var emp = await _context.Employees.FindAsync(id);
        if (emp == null) return false;
        emp.Status = "Inactive";
        await _context.SaveChangesAsync();
        return true;
    }
}