namespace HRCoreService.DTOs.Position;

public class PositionDto
{
    public int Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Level { get; set; }
    public bool IsActive { get; set; }
    public int DepartmentId { get; set; }
    public string? DepartmentName { get; set; }
}

public class CreatePositionDto
{
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public int DepartmentId { get; set; }
    public string? Level { get; set; }
}

public class UpdatePositionDto
{
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public int DepartmentId { get; set; }
    public string? Level { get; set; }
    public bool IsActive { get; set; }
}