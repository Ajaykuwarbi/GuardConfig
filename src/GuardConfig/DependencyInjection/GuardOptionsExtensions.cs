using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace GuardConfig.DependencyInjection;

/// <summary>
/// Extension methods for configuring fail-fast options validation in ASP.NET Core.
/// </summary>
public static class GuardOptionsExtensions
{
    /// <summary>
    /// Binds a configuration section to an options class and enables strict fail-fast validation at application startup.
    /// Uses DataAnnotations (e.g. [Required]) to validate the options.
    /// </summary>
    /// <typeparam name="TOptions">The type of options being configured.</typeparam>
    /// <param name="services">The <see cref="IServiceCollection"/> to add the services to.</param>
    /// <param name="sectionName">The name of the configuration section to bind from.</param>
    /// <returns>The <see cref="OptionsBuilder{TOptions}"/> so that additional calls can be chained.</returns>
    public static OptionsBuilder<TOptions> AddGuardedOptions<TOptions>(
        this IServiceCollection services, 
        string sectionName) where TOptions : class
    {
        if (services == null)
        {
            throw new ArgumentNullException(nameof(services));
        }

        if (string.IsNullOrWhiteSpace(sectionName))
        {
            throw new ArgumentException("Configuration section name cannot be null or empty.", nameof(sectionName));
        }

        return services.AddOptions<TOptions>()
            .BindConfiguration(sectionName)
            .ValidateDataAnnotations()
            .ValidateOnStart();
    }
}
