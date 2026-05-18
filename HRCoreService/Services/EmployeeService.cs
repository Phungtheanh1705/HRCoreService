using HRCoreService.DTOs.Employee;
using HRCoreService.Events;
using HRCoreService.Models;
using HRCoreService.Repositories;

namespace HRCoreService.Services;

public class EmployeeService : IEmployeeService
{
    private readonly IEmployeeRepository _repo;
    private readonly IEmployeeEventPublisher _eventPublisher;

    public EmployeeService(IEmployeeRepository repo, IEmployeeEventPublisher eventPublisher)
    {
        _repo = repo;
        _eventPublisher = eventPublisher;
    }

    public async Task<EmployeeListDto> GetAllAsync(
        int? departmentId, string? status, int page, int pageSize)
    {
        var (items, total) = await _repo.GetAllAsync(departmentId, status, page, pageSize);
        return new EmployeeListDto
        {
            Total = total,
            Page = page,
            PageSize = pageSize,
            Items = items.Select(ToDto).ToList()
        };
    }

    public async Task<EmployeeDto?> GetByIdAsync(int id)
    {
        var emp = await _repo.GetByIdAsync(id);
        return emp == null ? null : ToDto(emp);
    }

    public async Task<(EmployeeDto? result, string? error)> CreateAsync(CreateEmployeeDto dto)
    {
        if (await _repo.EmailExistsAsync(dto.Email))
            return (null, "Email đã tồn tại");

        var employee = new Employee
        {
            EmployeeCode = dto.EmployeeCode,
            FullName = dto.FullName,
            Email = dto.Email,
            Phone = dto.Phone,
            DateOfBirth = dto.DateOfBirth,
            Gender = dto.Gender,
            Address = dto.Address,
            DepartmentId = dto.DepartmentId,
            PositionId = dto.PositionId,
            HireDate = dto.HireDate,
            Status = "Active",
            CreatedAt = DateTime.UtcNow
        };

        var created = await _repo.CreateAsync(employee);

        // Publish event sau khi lưu thành công
        await _eventPublisher.PublishEmployeeCreatedAsync(new EmployeeCreatedEvent
        {
            EmployeeId = created.Id,
            EmployeeCode = created.EmployeeCode,
            FullName = created.FullName,
            Email = created.Email,
            DepartmentId = created.DepartmentId,
            PositionId = created.PositionId,
            HireDate = created.HireDate
        });

        return (ToDto(created), null);
    }

    public async Task<(EmployeeDto? result, string? error)> UpdateAsync(int id, UpdateEmployeeDto dto)
    {
        var emp = await _repo.GetByIdAsync(id);
        if (emp == null) return (null, null);

        if (await _repo.EmailExistsAsync(dto.Email, id))
            return (null, "Email đã tồn tại");

        emp.FullName = dto.FullName;
        emp.Email = dto.Email;
        emp.Phone = dto.Phone;
        emp.DateOfBirth = dto.DateOfBirth;
        emp.Gender = dto.Gender;
        emp.Address = dto.Address;
        emp.DepartmentId = dto.DepartmentId;
        emp.PositionId = dto.PositionId;
        emp.HireDate = dto.HireDate;

        var updated = await _repo.UpdateAsync(emp);

        // Publish event sau khi cập nhật thành công
        await _eventPublisher.PublishEmployeeUpdatedAsync(new EmployeeUpdatedEvent
        {
            EmployeeId = updated.Id,
            FullName = updated.FullName,
            Email = updated.Email,
            DepartmentId = updated.DepartmentId,
            PositionId = updated.PositionId,
            Status = updated.Status
        });

        return (ToDto(updated), null);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        return await _repo.DeleteAsync(id);
    }

    private EmployeeDto ToDto(Employee e) => new()
    {
        Id = e.Id,
        EmployeeCode = e.EmployeeCode,
        FullName = e.FullName,
        Email = e.Email,
        Phone = e.Phone,
        DateOfBirth = e.DateOfBirth,
        Gender = e.Gender,
        Address = e.Address,
        Status = e.Status,
        HireDate = e.HireDate,
        Department = e.Department == null ? null : new DepartmentInfo
        {
            Id = e.Department.Id,
            Name = e.Department.Name
        },
        Position = e.Position == null ? null : new PositionInfo
        {
            Id = e.Position.Id,
            Name = e.Position.Name
        }
    };
}