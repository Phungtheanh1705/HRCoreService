using HRCoreService.DTOs.Department;
using HRCoreService.Models;
using HRCoreService.Repositories;

namespace HRCoreService.Services;

public class DepartmentService : IDepartmentService
{
    private readonly IDepartmentRepository _repo;

    public DepartmentService(IDepartmentRepository repo)
    {
        _repo = repo;
    }

    public async Task<List<DepartmentDto>> GetAllAsync()
    {
        var departments = await _repo.GetAllAsync();
        return departments.Select(d => ToDto(d)).ToList();
    }

    public async Task<DepartmentTreeDto?> GetTreeAsync()
    {
        var all = await _repo.GetAllAsync();
        var roots = all.Where(d => d.ParentId == null).ToList();
        if (!roots.Any()) return null;
        // Trả về cây từ root đầu tiên, hoặc bọc tất cả root vào list
        return BuildTree(roots.First(), all);
    }

    public async Task<DepartmentDto?> GetByIdAsync(int id)
    {
        var dept = await _repo.GetByIdAsync(id);
        return dept == null ? null : ToDto(dept);
    }

    public async Task<DepartmentDto> CreateAsync(CreateDepartmentDto dto)
    {
        var dept = new Department
        {
            Code = dto.Code,
            Name = dto.Name,
            ParentId = dto.ParentId,
            Description = dto.Description,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };
        var created = await _repo.CreateAsync(dept);
        return ToDto(created);
    }

    public async Task<DepartmentDto?> UpdateAsync(int id, UpdateDepartmentDto dto)
    {
        var dept = await _repo.GetByIdAsync(id);
        if (dept == null) return null;

        dept.Code = dto.Code;
        dept.Name = dto.Name;
        dept.ParentId = dto.ParentId;
        dept.Description = dto.Description;
        dept.IsActive = dto.IsActive;

        var updated = await _repo.UpdateAsync(dept);
        return ToDto(updated);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        return await _repo.DeleteAsync(id);
    }

    // Helper: chuyển Model sang DTO
    private DepartmentDto ToDto(Department d) => new()
    {
        Id = d.Id,
        Code = d.Code,
        Name = d.Name,
        ParentId = d.ParentId,
        Description = d.Description,
        IsActive = d.IsActive
    };

    // Helper: đệ quy xây cây
    private DepartmentTreeDto BuildTree(Department node, List<Department> all)
    {
        return new DepartmentTreeDto
        {
            Id = node.Id,
            Code = node.Code,
            Name = node.Name,
            ParentId = node.ParentId,
            Description = node.Description,
            Children = all
                .Where(d => d.ParentId == node.Id)
                .Select(c => BuildTree(c, all))
                .ToList()
        };
    }
}