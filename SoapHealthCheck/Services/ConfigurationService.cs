using System.Text.Json;
using SoapHealthCheck.Models;

namespace SoapHealthCheck.Services;

public interface IConfigurationService
{
    Task<List<SoapEndpoint>> GetEndpointsAsync();
    Task<SoapEndpoint?> GetEndpointByIdAsync(string id);
    Task SaveEndpointAsync(SoapEndpoint endpoint);
    Task DeleteEndpointAsync(string id);
}

public class ConfigurationService : IConfigurationService
{
    private readonly string _configFilePath;
    private readonly SemaphoreSlim _fileLock = new(1, 1);

    public ConfigurationService(IWebHostEnvironment environment)
    {
        var dataPath = Path.Combine(environment.ContentRootPath, "Data");
        if (!Directory.Exists(dataPath))
        {
            Directory.CreateDirectory(dataPath);
        }
        _configFilePath = Path.Combine(dataPath, "endpoints.json");
    }

    public async Task<List<SoapEndpoint>> GetEndpointsAsync()
    {
        await _fileLock.WaitAsync();
        try
        {
            if (!File.Exists(_configFilePath))
            {
                return new List<SoapEndpoint>();
            }

            var json = await File.ReadAllTextAsync(_configFilePath);
            return JsonSerializer.Deserialize<List<SoapEndpoint>>(json) ?? new List<SoapEndpoint>();
        }
        finally
        {
            _fileLock.Release();
        }
    }

    public async Task<SoapEndpoint?> GetEndpointByIdAsync(string id)
    {
        var endpoints = await GetEndpointsAsync();
        return endpoints.FirstOrDefault(e => e.Id == id);
    }

    public async Task SaveEndpointAsync(SoapEndpoint endpoint)
    {
        await _fileLock.WaitAsync();
        try
        {
            var endpoints = await GetEndpointsAsync();
            var existingIndex = endpoints.FindIndex(e => e.Id == endpoint.Id);
            
            if (existingIndex >= 0)
            {
                endpoints[existingIndex] = endpoint;
            }
            else
            {
                endpoints.Add(endpoint);
            }

            var json = JsonSerializer.Serialize(endpoints, new JsonSerializerOptions 
            { 
                WriteIndented = true 
            });
            await File.WriteAllTextAsync(_configFilePath, json);
        }
        finally
        {
            _fileLock.Release();
        }
    }

    public async Task DeleteEndpointAsync(string id)
    {
        await _fileLock.WaitAsync();
        try
        {
            var endpoints = await GetEndpointsAsync();
            endpoints.RemoveAll(e => e.Id == id);

            var json = JsonSerializer.Serialize(endpoints, new JsonSerializerOptions 
            { 
                WriteIndented = true 
            });
            await File.WriteAllTextAsync(_configFilePath, json);
        }
        finally
        {
            _fileLock.Release();
        }
    }
}
