using HRCoreService.Models;

namespace HRCoreService.Repositories;

public interface IPositionRepository
{
    Task<List<Position>> GetAllAsync();
    Task<Position?> GetByIdAsync(int id);
    Task<Position> CreateAsync(Position position);
    Task<Position> UpdateAsync(Position position);
    Task<bool> DeleteAsync(int id);
}