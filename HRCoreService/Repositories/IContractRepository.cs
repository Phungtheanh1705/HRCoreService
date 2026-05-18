using HRCoreService.Models;

namespace HRCoreService.Repositories;

public interface IContractRepository
{
    Task<List<Contract>> GetAllAsync(int? employeeId);
    Task<Contract?> GetByIdAsync(int id);
    Task<Contract> CreateAsync(Contract contract);
    Task<Contract> UpdateAsync(Contract contract);
    Task<bool> DeleteAsync(int id);
}