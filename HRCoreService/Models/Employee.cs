namespace HRCoreService.Models;

public class Employee
{
    public int Id { get; set; }
    public string EmployeeCode { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public DateTime? DateOfBirth { get; set; }
    public string? Gender { get; set; }
    public string? Address { get; set; }
    public int DepartmentId { get; set; }
    public Department? Department { get; set; }
    public int PositionId { get; set; }
    public Position? Position { get; set; }
    public DateTime HireDate { get; set; }
    public string Status { get; set; } = "Active";
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public List<Contract> Contracts { get; set; } = new();
}