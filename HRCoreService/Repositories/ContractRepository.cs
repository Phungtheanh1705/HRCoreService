using HRCoreService.Data;
using HRCoreService.Models;
using Microsoft.EntityFrameworkCore;

namespace HRCoreService.Repositories;

public class ContractRepository : IContractRepository
{
    private readonly HRCoreDbContext _context;

    public ContractRepository(HRCoreDbContext context)
    {
        _context = context;
    }

    public async Task<List<Contract>> GetAllAsync(int? employeeId)
    {
        var query = _context.Contracts
            .Include(c => c.Employee)
            .AsQueryable();

        if (employeeId.HasValue)
            query = query.Where(c => c.EmployeeId == employeeId.Value);

        return await query.OrderByDescending(c => c.StartDate).ToListAsync();
    }

    public async Task<Contract?> GetByIdAsync(int id)
    {
        return await _context.Contracts
            .Include(c => c.Employee)
            .FirstOrDefaultAsync(c => c.Id == id);
    }

    public async Task<Contract> CreateAsync(Contract contract)
    {
        _context.Contracts.Add(contract);
        await _context.SaveChangesAsync();
        return contract;
    }

    public async Task<Contract> UpdateAsync(Contract contract)
    {
        _context.Contracts.Update(contract);
        await _context.SaveChangesAsync();
        return contract;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var contract = await _context.Contracts.FindAsync(id);
        if (contract == null) return false;
        contract.Status = "Cancelled";
        await _context.SaveChangesAsync();
        return true;
    }
}