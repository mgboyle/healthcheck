# SOAP Health Check

A modern .NET 8 Blazor Server application for monitoring SOAP web services. Configure endpoints via WSDL, execute health checks with custom parameters, and view detailed SOAP responses in real-time.

## Features

- 🔧 **WSDL Configuration**: Configure SOAP endpoints using WSDL URLs
- 🚀 **Real-time Testing**: Execute health checks on-demand with immediate results
- 📊 **Response Viewing**: View formatted XML SOAP responses
- 💾 **JSON Storage**: Endpoint configurations stored in JSON format
- 🎨 **Modern UI**: Clean, responsive Blazor Server interface
- ✅ **Comprehensive Testing**: MSTest + Moq with code coverage support
- 📈 **SonarQube Integration**: Ready for code quality analysis

## Quick Start

### Prerequisites

- .NET 8.0 SDK or later

### Running the Application

1. Clone the repository:
```bash
git clone https://github.com/mgboyle/healthcheck.git
cd healthcheck
```

2. Build and run:
```bash
dotnet build
cd SoapHealthCheck
dotnet run
```

3. Open your browser and navigate to `https://localhost:5001` or the URL shown in the terminal

### Running Tests

```bash
# Run all tests
dotnet test

# Run with code coverage
dotnet test --collect:"XPlat Code Coverage"
```

## Project Structure

```
healthcheck/
├── SoapHealthCheck/              # Main Blazor Server application
│   ├── Components/
│   │   ├── Pages/               # Blazor pages
│   │   │   ├── Home.razor       # Landing page
│   │   │   ├── Endpoints.razor  # Endpoint management
│   │   │   ├── EndpointEditor.razor  # Add/Edit endpoints
│   │   │   └── EndpointTest.razor    # Test endpoints
│   │   └── Layout/              # Layout components
│   ├── Models/                  # Data models
│   │   ├── SoapEndpoint.cs
│   │   ├── SoapParameter.cs
│   │   └── HealthCheckResult.cs
│   ├── Services/                # Business logic
│   │   ├── ConfigurationService.cs   # JSON config management
│   │   └── SoapClientService.cs      # SOAP client
│   └── Data/                    # JSON configuration files
│       └── endpoints.json       # Sample endpoint data
├── SoapHealthCheck.Tests/       # Test project
│   ├── ConfigurationServiceTests.cs
│   ├── SoapClientServiceTests.cs
│   └── ModelTests.cs
└── SoapHealthCheck.sln          # Solution file
```

## Usage

### Adding a SOAP Endpoint

1. Navigate to **Endpoints** from the main menu
2. Click **Add Endpoint**
3. Fill in the endpoint details:
   - **Name**: Friendly name for the endpoint
   - **WSDL URL**: URL to the WSDL definition
   - **Endpoint URL**: Actual SOAP endpoint URL
   - **Method Name**: SOAP method to call for health check
4. Add parameters as needed
5. Click **Save Endpoint**

### Testing an Endpoint

1. Go to the **Endpoints** page
2. Find your endpoint and click **Test**
3. Click **Execute Health Check**
4. View the results including:
   - Success/failure status
   - Response time
   - Full SOAP response (formatted XML)

### Sample Endpoint

The application comes with a sample calculator endpoint pre-configured:
- **Name**: Sample Weather SOAP Service
- **Endpoint**: http://www.dneonline.com/calculator.asmx
- **Method**: Add
- **Parameters**: intA=5, intB=3

## Configuration

Endpoint configurations are stored in `SoapHealthCheck/Data/endpoints.json`. This file can be:
- Manually edited
- Backed up for disaster recovery
- Version controlled
- Shared across environments

## Testing

The project includes comprehensive unit tests using MSTest and Moq:

- **ConfigurationServiceTests**: Tests for JSON configuration management
- **SoapClientServiceTests**: Tests for SOAP client functionality
- **ModelTests**: Tests for data models

## Code Coverage

Generate code coverage reports:

```bash
dotnet test --collect:"XPlat Code Coverage"
```

Coverage reports are compatible with SonarQube and other analysis tools.

## SonarQube Integration

The project includes `sonar-project.properties` for SonarQube analysis:

```bash
sonar-scanner
```

## Technologies Used

- **.NET 8.0**: Latest .NET framework
- **Blazor Server**: Interactive web UI framework
- **System.ServiceModel**: SOAP/WCF support
- **MSTest**: Unit testing framework
- **Moq**: Mocking framework
- **coverlet**: Code coverage tool
- **Bootstrap 5**: UI framework
- **Bootstrap Icons**: Icon library

## License

This project is licensed under the MIT License.

## Contributing

Contributions are welcome! Please feel free to submit a Pull Request.
