using Microsoft.AspNetCore.Hosting;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using SoapHealthCheck.Models;
using SoapHealthCheck.Services;
using System.IO;
using System.Threading.Tasks;

namespace SoapHealthCheck.Tests;

[TestClass]
public class ConfigurationServiceTests
{
    private Mock<IWebHostEnvironment> _mockEnvironment;
    private string _testDataPath;
    private ConfigurationService _service;

    [TestInitialize]
    public void Setup()
    {
        _testDataPath = Path.Combine(Path.GetTempPath(), "SoapHealthCheckTests", Guid.NewGuid().ToString());
        Directory.CreateDirectory(_testDataPath);

        _mockEnvironment = new Mock<IWebHostEnvironment>();
        _mockEnvironment.Setup(e => e.ContentRootPath).Returns(_testDataPath);

        _service = new ConfigurationService(_mockEnvironment.Object);
    }

    [TestCleanup]
    public void Cleanup()
    {
        if (Directory.Exists(_testDataPath))
        {
            Directory.Delete(_testDataPath, true);
        }
    }

    [TestMethod]
    public async Task GetEndpointsAsync_ReturnsEmptyList_WhenNoFileExists()
    {
        var result = await _service.GetEndpointsAsync();
        Assert.IsNotNull(result);
        Assert.AreEqual(0, result.Count);
    }

    [TestMethod]
    public async Task SaveEndpointAsync_CreatesNewEndpoint()
    {
        var endpoint = new SoapEndpoint
        {
            Name = "Test Endpoint",
            WsdlUrl = "http://test.com/service.wsdl",
            EndpointUrl = "http://test.com/service.asmx",
            MethodName = "TestMethod"
        };

        await _service.SaveEndpointAsync(endpoint);
        var result = await _service.GetEndpointsAsync();

        Assert.AreEqual(1, result.Count);
        Assert.AreEqual("Test Endpoint", result[0].Name);
    }

    [TestMethod]
    public async Task GetEndpointByIdAsync_ReturnsCorrectEndpoint()
    {
        var endpoint = new SoapEndpoint
        {
            Id = "test-123",
            Name = "Test Endpoint"
        };

        await _service.SaveEndpointAsync(endpoint);
        var result = await _service.GetEndpointByIdAsync("test-123");

        Assert.IsNotNull(result);
        Assert.AreEqual("Test Endpoint", result.Name);
    }

    [TestMethod]
    public async Task DeleteEndpointAsync_RemovesEndpoint()
    {
        var endpoint = new SoapEndpoint
        {
            Id = "test-delete",
            Name = "To Delete"
        };

        await _service.SaveEndpointAsync(endpoint);
        await _service.DeleteEndpointAsync("test-delete");
        var result = await _service.GetEndpointsAsync();

        Assert.AreEqual(0, result.Count);
    }

    [TestMethod]
    public async Task SaveEndpointAsync_UpdatesExistingEndpoint()
    {
        var endpoint = new SoapEndpoint
        {
            Id = "test-update",
            Name = "Original Name"
        };

        await _service.SaveEndpointAsync(endpoint);
        
        endpoint.Name = "Updated Name";
        await _service.SaveEndpointAsync(endpoint);

        var result = await _service.GetEndpointByIdAsync("test-update");
        
        Assert.IsNotNull(result);
        Assert.AreEqual("Updated Name", result.Name);
    }
}
