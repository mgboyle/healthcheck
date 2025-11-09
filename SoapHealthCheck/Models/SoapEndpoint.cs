namespace SoapHealthCheck.Models;

public class SoapEndpoint
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string Name { get; set; } = string.Empty;
    public string WsdlUrl { get; set; } = string.Empty;
    public string EndpointUrl { get; set; } = string.Empty;
    public string MethodName { get; set; } = string.Empty;
    public List<SoapParameter> Parameters { get; set; } = new();
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? LastChecked { get; set; }
    public string? LastStatus { get; set; }
}
