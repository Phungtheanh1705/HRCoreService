using HRCoreService.DTOs.Employee;

namespace HRCoreService.Services;

public interface IEmployeeService
{
    Task<EmployeeListDto> GetAllAsync(int? departmentId, string? status, int page, int pageSize);
    Task<EmployeeDto?> GetByIdAsync(int id);
    Task<(EmployeeDto? result, string? error)> CreateAsync(CreateEmployeeDto dto);
    Task<(EmployeeDto? result, string? error)> UpdateAsync(int id, UpdateEmployeeDto dto);
    Task<bool> DeleteAsync(int id);
}