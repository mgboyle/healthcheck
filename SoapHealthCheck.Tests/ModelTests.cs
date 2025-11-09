using Microsoft.VisualStudio.TestTools.UnitTesting;
using SoapHealthCheck.Models;

namespace SoapHealthCheck.Tests;

[TestClass]
public class ModelTests
{
    [TestMethod]
    public void SoapEndpoint_InitializesWithDefaults()
    {
        var endpoint = new SoapEndpoint();

        Assert.IsNotNull(endpoint.Id);
        Assert.IsNotNull(endpoint.Parameters);
        Assert.IsTrue(endpoint.IsActive);
        Assert.AreEqual(0, endpoint.Parameters.Count);
    }

    [TestMethod]
    public void SoapParameter_CanBeCreated()
    {
        var parameter = new SoapParameter
        {
            Name = "testParam",
            Value = "testValue",
            Type = "string"
        };

        Assert.AreEqual("testParam", parameter.Name);
        Assert.AreEqual("testValue", parameter.Value);
        Assert.AreEqual("string", parameter.Type);
    }

    [TestMethod]
    public void HealthCheckResult_InitializesCorrectly()
    {
        var result = new HealthCheckResult
        {
            EndpointId = "test-id",
            EndpointName = "Test Endpoint",
            Success = true,
            Response = "Success",
            ResponseTimeMs = 100
        };

        Assert.AreEqual("test-id", result.EndpointId);
        Assert.AreEqual("Test Endpoint", result.EndpointName);
        Assert.IsTrue(result.Success);
        Assert.AreEqual(100, result.ResponseTimeMs);
    }
}
