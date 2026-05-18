using System.Text;
using System.Text.Json;

namespace HRCoreService.Events;

public interface IEmployeeEventPublisher
{
    Task PublishEmployeeCreatedAsync(EmployeeCreatedEvent evt);
    Task PublishEmployeeUpdatedAsync(EmployeeUpdatedEvent evt);
}

public class EmployeeEventPublisher : IEmployeeEventPublisher
{
    private readonly HttpClient _httpClient;
    private readonly IConfiguration _config;
    private readonly ILogger<EmployeeEventPublisher> _logger;

    public EmployeeEventPublisher(
        HttpClient httpClient,
        IConfiguration config,
        ILogger<EmployeeEventPublisher> logger)
    {
        _httpClient = httpClient;
        _config = config;
        _logger = logger;
    }

    public async Task PublishEmployeeCreatedAsync(EmployeeCreatedEvent evt)
    {
        await PublishAsync("employee.created", evt);
    }

    public async Task PublishEmployeeUpdatedAsync(EmployeeUpdatedEvent evt)
    {
        await PublishAsync("employee.updated", evt);
    }

    private async Task PublishAsync<T>(string eventType, T payload)
    {
        var services = _config.GetSection("EventTargets").Get<List<string>>() ?? new();

        foreach (var serviceUrl in services)
        {
            try
            {
                var json = JsonSerializer.Serialize(new
                {
                    EventType = eventType,
                    Payload = payload,
                    PublishedAt = DateTime.UtcNow
                });

                var content = new StringContent(json, Encoding.UTF8, "application/json");
                var response = await _httpClient.PostAsync($"{serviceUrl}/api/events", content);

                _logger.LogInformation(
                    "Event {EventType} sent to {ServiceUrl} — Status: {Status}",
                    eventType, serviceUrl, response.StatusCode);
            }
            catch (Exception ex)
            {
                // Không throw — service khác down không ảnh hưởng HR Core
                _logger.LogWarning(
                    "Failed to publish {EventType} to {ServiceUrl}: {Error}",
                    eventType, serviceUrl, ex.Message);
            }
        }
    }
}