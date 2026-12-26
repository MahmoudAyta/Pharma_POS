namespace PharmaPOS.Contracts.Events;

public class EmployeeCreatedEvent
{
    public Guid Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? PhoneNumber { get; set; }
    public decimal Salary { get; set; }
    public string Role { get; set; } = "Cashier";
}

public class EmployeeUpdatedEvent
{
    public Guid Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? PhoneNumber { get; set; }
    public decimal Salary { get; set; }
    public string Role { get; set; } = "Cashier";
}

public class EmployeeDeletedEvent
{
    public Guid Id { get; set; }
    public string Email { get; set; } = string.Empty;
}