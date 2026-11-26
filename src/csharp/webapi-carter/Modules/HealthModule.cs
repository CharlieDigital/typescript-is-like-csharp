using Carter;

namespace WebApiCarter.Modules;

/// <summary>Health status of the server.</summary>
/// <param name="Now">Current UTC timestamp.</param>
/// <param name="ServerName">Host machine name.</param>
public record HealthStatus(DateTimeOffset Now, string ServerName);

public class HealthService {
  public HealthStatus GetStatus() =>
    new(DateTimeOffset.UtcNow, Environment.MachineName);
}

public class HealthModule : ICarterModule {
  public void AddRoutes(IEndpointRouteBuilder app) {
    app.MapGet("/health", (HealthService health) =>
      TypedResults.Ok(health.GetStatus())
    )
    .WithTags("Health")
    .WithSummary("Health Status");
  }
}
