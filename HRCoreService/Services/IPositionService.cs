using HRCoreService.DTOs.Position;

namespace HRCoreService.Services;

public interface IPositionService
{
    Task<List<PositionDto>> GetAllAsync();
    Task<PositionDto?> GetByIdAsync(int id);
    Task<PositionDto> CreateAsync(CreatePositionDto dto);
    Task<PositionDto?> UpdateAsync(int id, UpdatePositionDto dto);
    Task<bool> DeleteAsync(int id);
}