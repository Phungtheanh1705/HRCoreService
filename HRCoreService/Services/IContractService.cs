using HRCoreService.DTOs.Contract;

namespace HRCoreService.Services;

public interface IContractService
{
    Task<List<ContractDto>> GetAllAsync(int? employeeId);
    Task<ContractDto?> GetByIdAsync(int id);
    Task<(ContractDto? result, string? error)> CreateAsync(CreateContractDto dto);
    Task<(ContractDto? result, string? error)> UpdateAsync(int id, UpdateContractDto dto);
    Task<bool> DeleteAsync(int id);
}