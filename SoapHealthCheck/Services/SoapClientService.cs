using System.Diagnostics;
using System.Net.Http;
using System.ServiceModel;
using System.ServiceModel.Channels;
using System.Text;
using System.Xml;
using SoapHealthCheck.Models;

namespace SoapHealthCheck.Services;

public interface ISoapClientService
{
    Task<HealthCheckResult> ExecuteHealthCheckAsync(SoapEndpoint endpoint);
}

public class SoapClientService : ISoapClientService
{
    private readonly IHttpClientFactory _httpClientFactory;

    public SoapClientService(IHttpClientFactory httpClientFactory)
    {
        _httpClientFactory = httpClientFactory;
    }

    public async Task<HealthCheckResult> ExecuteHealthCheckAsync(SoapEndpoint endpoint)
    {
        var result = new HealthCheckResult
        {
            EndpointId = endpoint.Id,
            EndpointName = endpoint.Name,
            CheckedAt = DateTime.UtcNow
        };

        var stopwatch = Stopwatch.StartNew();

        try
        {
            var soapEnvelope = BuildSoapEnvelope(endpoint);
            var client = _httpClientFactory.CreateClient();
            
            var content = new StringContent(soapEnvelope, Encoding.UTF8, "text/xml");
            content.Headers.Add("SOAPAction", $"\"{endpoint.MethodName}\"");

            var response = await client.PostAsync(endpoint.EndpointUrl, content);
            stopwatch.Stop();

            result.ResponseTimeMs = stopwatch.ElapsedMilliseconds;
            result.Response = await response.Content.ReadAsStringAsync();
            result.Success = response.IsSuccessStatusCode;

            if (!response.IsSuccessStatusCode)
            {
                result.ErrorMessage = $"HTTP {response.StatusCode}: {response.ReasonPhrase}";
            }
        }
        catch (Exception ex)
        {
            stopwatch.Stop();
            result.ResponseTimeMs = stopwatch.ElapsedMilliseconds;
            result.Success = false;
            result.ErrorMessage = ex.Message;
            result.Response = $"Error: {ex.GetType().Name} - {ex.Message}";
        }

        return result;
    }

    private string BuildSoapEnvelope(SoapEndpoint endpoint)
    {
        var sb = new StringBuilder();
        sb.AppendLine("<?xml version=\"1.0\" encoding=\"utf-8\"?>");
        sb.AppendLine("<soap:Envelope xmlns:soap=\"http://schemas.xmlsoap.org/soap/envelope/\" xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" xmlns:xsd=\"http://www.w3.org/2001/XMLSchema\">");
        sb.AppendLine("  <soap:Body>");
        sb.AppendLine($"    <{endpoint.MethodName} xmlns=\"http://tempuri.org/\">");
        
        foreach (var param in endpoint.Parameters)
        {
            sb.AppendLine($"      <{param.Name}>{EscapeXml(param.Value)}</{param.Name}>");
        }
        
        sb.AppendLine($"    </{endpoint.MethodName}>");
        sb.AppendLine("  </soap:Body>");
        sb.AppendLine("</soap:Envelope>");
        
        return sb.ToString();
    }

    private string EscapeXml(string value)
    {
        if (string.IsNullOrEmpty(value))
            return value;
        
        return value
            .Replace("&", "&amp;")
            .Replace("<", "&lt;")
            .Replace(">", "&gt;")
            .Replace("\"", "&quot;")
            .Replace("'", "&apos;");
    }
}
