using MassTransit;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using PharmaPOS.Contracts.Events;
using PharmaPOS.Domain.Entities;
using PharmaPOS.Domain.Enums;
using PharmaPOS.Infrastructure.Data;

namespace PharmaPOS.Infrastructure.Messaging.Consumers;

public class EmployeeCreatedConsumer : IConsumer<EmployeeCreatedEvent>
{
    private readonly PharmaPOSDbContext _context;
    private readonly ILogger<EmployeeCreatedConsumer> _logger;

    public EmployeeCreatedConsumer(PharmaPOSDbContext context, ILogger<EmployeeCreatedConsumer> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task Consume(ConsumeContext<EmployeeCreatedEvent> context)
    {
        var msg = context.Message;
        _logger.LogInformation("Received EmployeeCreatedEvent for {Email}", msg.Email);

        if (!Enum.TryParse<UserRole>(msg.Role, true, out var role))
            role = UserRole.Cashier;

        var existing = _context.Users
       .IgnoreQueryFilters()
       .FirstOrDefault(u => u.Id == msg.Id || u.Email == msg.Email);

        if (existing is not null)
        {
            if (existing.IsDeleted)
            {
                existing.IsDeleted = false;
                existing.IsActive = true;
                existing.FullName = msg.FullName;
                existing.PhoneNumber = msg.PhoneNumber;
                existing.Role = role;
                await _context.SaveChangesAsync();
                _logger.LogInformation("Restored deleted user for {Email}", msg.Email);
                return;
            }

            _logger.LogWarning("User for {Email} already exists, skipping create", msg.Email);
            return;
        }

        var user = new User
        {
            Id = msg.Id,
            FullName = msg.FullName,
            Email = msg.Email,
            PhoneNumber = msg.PhoneNumber,
            Role = role,
            PasswordHash = string.Empty,
            IsActive = true
        };

        await _context.Users.AddAsync(user);
        await _context.SaveChangesAsync();

        _logger.LogInformation("User created in PharmaPOS for employee {Email}", msg.Email);
    }
}

public class EmployeeDeletedConsumer : IConsumer<EmployeeDeletedEvent>
{
    private readonly PharmaPOSDbContext _context;
    private readonly ILogger<EmployeeDeletedConsumer> _logger;

    public EmployeeDeletedConsumer(PharmaPOSDbContext context, ILogger<EmployeeDeletedConsumer> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task Consume(ConsumeContext<EmployeeDeletedEvent> context)
    {
        _logger.LogInformation("Received EmployeeDeletedEvent for {Email}", context.Message.Email);

        var user = _context.Users.FirstOrDefault(u => u.Id == context.Message.Id)
           ?? _context.Users.FirstOrDefault(u => u.Email == context.Message.Email);
        if (user is null) return;

        user.IsActive = false;
        user.IsDeleted = true;
        await _context.SaveChangesAsync();

        _logger.LogInformation("User deactivated in PharmaPOS for employee {Email}", context.Message.Email);
    }
}
public class EmployeeUpdatedConsumer : IConsumer<EmployeeUpdatedEvent>
{
    private readonly PharmaPOSDbContext _context;
    private readonly ILogger<EmployeeUpdatedConsumer> _logger;

    public EmployeeUpdatedConsumer(PharmaPOSDbContext context, ILogger<EmployeeUpdatedConsumer> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task Consume(ConsumeContext<EmployeeUpdatedEvent> context)
    {
        var msg = context.Message;
        _logger.LogInformation("Received EmployeeUpdatedEvent for {Email}", msg.Email);

        var user = _context.Users.FirstOrDefault(u => u.Id == msg.Id)
                   ?? _context.Users.FirstOrDefault(u => u.Email == msg.Email);
        if (user is null)
        {
            _logger.LogWarning("No user found for employee {Id}", msg.Id);
            return;
        }

        if (Enum.TryParse<UserRole>(msg.Role, true, out var role))
            user.Role = role;

        user.FullName = msg.FullName;
        user.Email = msg.Email;
        user.PhoneNumber = msg.PhoneNumber;

        await _context.SaveChangesAsync();
        _logger.LogInformation("User updated in PharmaPOS for employee {Email}", msg.Email);
    }
}