using HRCoreService.DTOs.Contract;
using HRCoreService.Models;
using HRCoreService.Repositories;

namespace HRCoreService.Services;

public class ContractService : IContractService
{
    private readonly IContractRepository _repo;
    private readonly IEmployeeRepository _employeeRepo;

    public ContractService(IContractRepository repo, IEmployeeRepository employeeRepo)
    {
        _repo = repo;
        _employeeRepo = employeeRepo;
    }

    public async Task<List<ContractDto>> GetAllAsync(int? employeeId)
    {
        var contracts = await _repo.GetAllAsync(employeeId);
        return contracts.Select(ToDto).ToList();
    }

    public async Task<ContractDto?> GetByIdAsync(int id)
    {
        var contract = await _repo.GetByIdAsync(id);
        return contract == null ? null : ToDto(contract);
    }

    public async Task<(ContractDto? result, string? error)> CreateAsync(CreateContractDto dto)
    {
        var employee = await _employeeRepo.GetByIdAsync(dto.EmployeeId);
        if (employee == null)
            return (null, "Nhân viên không tồn tại");

        if (dto.EndDate.HasValue && dto.EndDate <= dto.StartDate)
            return (null, "Ngày kết thúc phải sau ngày bắt đầu");

        var contract = new Contract
        {
            EmployeeId = dto.EmployeeId,
            ContractType = dto.ContractType,
            StartDate = dto.StartDate,
            EndDate = dto.EndDate,
            BaseSalary = dto.BaseSalary,
            Status = "Active",
            Note = dto.Note,
            CreatedAt = DateTime.UtcNow
        };

        var created = await _repo.CreateAsync(contract);
        return (ToDto(created), null);
    }

    public async Task<(ContractDto? result, string? error)> UpdateAsync(int id, UpdateContractDto dto)
    {
        var contract = await _repo.GetByIdAsync(id);
        if (contract == null) return (null, null);

        if (dto.EndDate.HasValue && dto.EndDate <= dto.StartDate)
            return (null, "Ngày kết thúc phải sau ngày bắt đầu");

        contract.ContractType = dto.ContractType;
        contract.StartDate = dto.StartDate;
        contract.EndDate = dto.EndDate;
        contract.BaseSalary = dto.BaseSalary;
        contract.Status = dto.Status;
        contract.Note = dto.Note;

        var updated = await _repo.UpdateAsync(contract);
        return (ToDto(updated), null);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        return await _repo.DeleteAsync(id);
    }

    private ContractDto ToDto(Contract c) => new()
    {
        Id = c.Id,
        EmployeeId = c.EmployeeId,
        EmployeeName = c.Employee?.FullName,
        ContractType = c.ContractType,
        StartDate = c.StartDate,
        EndDate = c.EndDate,
        BaseSalary = c.BaseSalary,
        Status = c.Status,
        Note = c.Note,
        CreatedAt = c.CreatedAt
    };
}