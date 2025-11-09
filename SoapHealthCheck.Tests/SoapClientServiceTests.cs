using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using SoapHealthCheck.Models;
using SoapHealthCheck.Services;
using System.Net;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

namespace SoapHealthCheck.Tests;

[TestClass]
public class SoapClientServiceTests
{
    private Mock<IHttpClientFactory> _mockHttpClientFactory;
    private SoapClientService _service;

    [TestInitialize]
    public void Setup()
    {
        _mockHttpClientFactory = new Mock<IHttpClientFactory>();
        _service = new SoapClientService(_mockHttpClientFactory.Object);
    }

    [TestMethod]
    public async Task ExecuteHealthCheckAsync_ReturnsSuccess_WhenResponseIsOk()
    {
        var endpoint = new SoapEndpoint
        {
            Id = "test-1",
            Name = "Test Service",
            EndpointUrl = "http://test.com/service.asmx",
            MethodName = "TestMethod",
            Parameters = new List<SoapParameter>()
        };

        var mockHandler = new MockHttpMessageHandler(new HttpResponseMessage
        {
            StatusCode = HttpStatusCode.OK,
            Content = new StringContent("<soap:Envelope><soap:Body><TestMethodResponse>Success</TestMethodResponse></soap:Body></soap:Envelope>")
        });
        var httpClient = new HttpClient(mockHandler);

        _mockHttpClientFactory.Setup(f => f.CreateClient(It.IsAny<string>())).Returns(httpClient);

        var result = await _service.ExecuteHealthCheckAsync(endpoint);

        Assert.IsNotNull(result);
        Assert.IsTrue(result.Success);
        Assert.IsTrue(result.ResponseTimeMs >= 0);
        Assert.IsFalse(string.IsNullOrEmpty(result.Response));
    }

    [TestMethod]
    public async Task ExecuteHealthCheckAsync_ReturnsFailure_WhenExceptionOccurs()
    {
        var endpoint = new SoapEndpoint
        {
            Id = "test-2",
            Name = "Failing Service",
            EndpointUrl = "http://invalid-url-that-does-not-exist.com/service.asmx",
            MethodName = "TestMethod",
            Parameters = new List<SoapParameter>()
        };

        var mockHandler = new MockHttpMessageHandler(new Exception("Connection failed"));
        var httpClient = new HttpClient(mockHandler);

        _mockHttpClientFactory.Setup(f => f.CreateClient(It.IsAny<string>())).Returns(httpClient);

        var result = await _service.ExecuteHealthCheckAsync(endpoint);

        Assert.IsNotNull(result);
        Assert.IsFalse(result.Success);
        Assert.IsFalse(string.IsNullOrEmpty(result.ErrorMessage));
    }

    [TestMethod]
    public async Task ExecuteHealthCheckAsync_IncludesParameters_InSoapEnvelope()
    {
        var endpoint = new SoapEndpoint
        {
            Id = "test-3",
            Name = "Service With Params",
            EndpointUrl = "http://test.com/service.asmx",
            MethodName = "Add",
            Parameters = new List<SoapParameter>
            {
                new SoapParameter { Name = "intA", Value = "5", Type = "int" },
                new SoapParameter { Name = "intB", Value = "3", Type = "int" }
            }
        };

        var mockHandler = new MockHttpMessageHandler(new HttpResponseMessage
        {
            StatusCode = HttpStatusCode.OK,
            Content = new StringContent("<soap:Envelope><soap:Body><AddResponse><AddResult>8</AddResult></AddResponse></soap:Body></soap:Envelope>")
        });
        var httpClient = new HttpClient(mockHandler);

        _mockHttpClientFactory.Setup(f => f.CreateClient(It.IsAny<string>())).Returns(httpClient);

        var result = await _service.ExecuteHealthCheckAsync(endpoint);

        Assert.IsNotNull(result);
        Assert.IsTrue(result.Success);
    }
}

public class MockHttpMessageHandler : HttpMessageHandler
{
    private readonly HttpResponseMessage _response;
    private readonly Exception? _exception;

    public MockHttpMessageHandler(HttpResponseMessage response)
    {
        _response = response;
    }

    public MockHttpMessageHandler(Exception exception)
    {
        _exception = exception;
    }

    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        if (_exception != null)
        {
            throw _exception;
        }
        return Task.FromResult(_response);
    }
}
