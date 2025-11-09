namespace SoapHealthCheck.Models;

public class HealthCheckResult
{
    public string EndpointId { get; set; } = string.Empty;
    public string EndpointName { get; set; } = string.Empty;
    public bool Success { get; set; }
    public string Response { get; set; } = string.Empty;
    public string ErrorMessage { get; set; } = string.Empty;
    public DateTime CheckedAt { get; set; } = DateTime.UtcNow;
    public long ResponseTimeMs { get; set; }
}
