using Microsoft.OpenApi;
using OpenApiExample;

var builder = WebApplication.CreateBuilder(args);

// Generate OpenAPI 3.1 (broadly supported by TS client generators like Kubb)
builder.Services
  .AddOpenApi(options => {
    options.OpenApiVersion = OpenApiSpecVersion.OpenApi3_1;
  })
  .Scan(scan => scan
    .FromApplicationDependencies()
    .AddClasses(c => c.AssignableTo<IEndpoint>())
    .AsImplementedInterfaces()
    .WithTransientLifetime()
    .AddClasses(c => c.AssignableTo<IEndpointHandler>())
    .AsSelf()
    .WithTransientLifetime()
  );

var app = builder.Build();

if (app.Environment.IsDevelopment()) {
  app.MapOpenApi();
}

// Register every IEndpoint discovered by Scrutor
foreach (var endpoint in app.Services.GetRequiredService<IEnumerable<IEndpoint>>()) {
  endpoint.MapEndpoints(app);
}

app.Run();
