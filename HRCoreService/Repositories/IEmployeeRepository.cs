using HRCoreService.Models;

namespace HRCoreService.Repositories;

public interface IEmployeeRepository
{
    Task<(List<Employee> items, int total)> GetAllAsync(int? departmentId, string? status, int page, int pageSize);
    Task<Employee?> GetByIdAsync(int id);
    Task<bool> EmailExistsAsync(string email, int? excludeId = null);
    Task<Employee> CreateAsync(Employee employee);
    Task<Employee> UpdateAsync(Employee employee);
    Task<bool> DeleteAsync(int id);
}