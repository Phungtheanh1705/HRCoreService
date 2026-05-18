namespace HRCoreService.Models;

public class Position
{
    public int Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public int DepartmentId { get; set; }
    public Department? Department { get; set; }
    public string? Level { get; set; }
    public bool IsActive { get; set; } = true;
    public List<Employee> Employees { get; set; } = new();
}