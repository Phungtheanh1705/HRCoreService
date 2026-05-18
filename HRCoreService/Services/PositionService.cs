using HRCoreService.DTOs.Position;
using HRCoreService.Models;
using HRCoreService.Repositories;

namespace HRCoreService.Services;

public class PositionService : IPositionService
{
    private readonly IPositionRepository _repo;

    public PositionService(IPositionRepository repo)
    {
        _repo = repo;
    }

    public async Task<List<PositionDto>> GetAllAsync()
    {
        var positions = await _repo.GetAllAsync();
        return positions.Select(ToDto).ToList();
    }

    public async Task<PositionDto?> GetByIdAsync(int id)
    {
        var pos = await _repo.GetByIdAsync(id);
        return pos == null ? null : ToDto(pos);
    }

    public async Task<PositionDto> CreateAsync(CreatePositionDto dto)
    {
        var position = new Position
        {
            Code = dto.Code,
            Name = dto.Name,
            DepartmentId = dto.DepartmentId,
            Level = dto.Level,
            IsActive = true
        };
        var created = await _repo.CreateAsync(position);
        return ToDto(created);
    }

    public async Task<PositionDto?> UpdateAsync(int id, UpdatePositionDto dto)
    {
        var pos = await _repo.GetByIdAsync(id);
        if (pos == null) return null;

        pos.Code = dto.Code;
        pos.Name = dto.Name;
        pos.DepartmentId = dto.DepartmentId;
        pos.Level = dto.Level;
        pos.IsActive = dto.IsActive;

        var updated = await _repo.UpdateAsync(pos);
        return ToDto(updated);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        return await _repo.DeleteAsync(id);
    }

    private PositionDto ToDto(Position p) => new()
    {
        Id = p.Id,
        Code = p.Code,
        Name = p.Name,
        Level = p.Level,
        IsActive = p.IsActive,
        DepartmentId = p.DepartmentId,
        DepartmentName = p.Department?.Name
    };
}