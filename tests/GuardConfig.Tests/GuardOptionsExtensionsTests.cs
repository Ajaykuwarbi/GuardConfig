using System.ComponentModel.DataAnnotations;
using GuardConfig.DependencyInjection;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;
using Xunit;

namespace GuardConfig.Tests;

public class GuardOptionsExtensionsTests
{
    private class TestSettings
    {
        [Required]
        [Url]
        public string ExternalApiUrl { get; set; } = string.Empty;

        [Required]
        [StringLength(10, MinimumLength = 5)]
        public string ApiKey { get; set; } = string.Empty;
    }

    [Fact]
    public void AddGuardedOptions_ValidConfiguration_DoesNotThrow()
    {
        // Arrange
        var inMemorySettings = new Dictionary<string, string?>
        {
            {"TestSettings:ExternalApiUrl", "https://api.example.com"},
            {"TestSettings:ApiKey", "12345678"}
        };

        var hostBuilder = Host.CreateDefaultBuilder()
            .ConfigureAppConfiguration(config => config.AddInMemoryCollection(inMemorySettings))
            .ConfigureServices((context, services) =>
            {
                services.AddGuardedOptions<TestSettings>("TestSettings");
            });

        // Act & Assert (Should not throw)
        var exception = Record.Exception(() => 
        {
            var host = hostBuilder.Build();
            host.Start();
            
            // Additionally, resolving the option directly should work
            var options = host.Services.GetRequiredService<IOptions<TestSettings>>().Value;
            Assert.Equal("https://api.example.com", options.ExternalApiUrl);
            Assert.Equal("12345678", options.ApiKey);
        });

        Assert.Null(exception);
    }

    [Fact]
    public void AddGuardedOptions_InvalidConfiguration_ThrowsOptionsValidationException_OnStartup()
    {
        // Arrange
        var inMemorySettings = new Dictionary<string, string?>
        {
            {"TestSettings:ExternalApiUrl", "not-a-url"}, 
            {"TestSettings:ApiKey", "123"} 
        };

        var hostBuilder = Host.CreateDefaultBuilder()
            .ConfigureAppConfiguration(config => config.AddInMemoryCollection(inMemorySettings))
            .ConfigureServices((context, services) =>
            {
                services.AddGuardedOptions<TestSettings>("TestSettings");
            });

        // Act & Assert
        var exception = Record.Exception(() => hostBuilder.Build().Start());

        Assert.NotNull(exception);
        Assert.IsType<OptionsValidationException>(exception);
        
        var optionsException = (OptionsValidationException)exception;
        Assert.Contains("ExternalApiUrl", optionsException.Message);
        Assert.Contains("ApiKey", optionsException.Message);
    }
}
