using Carter;
using Scalar.AspNetCore;
using WebApiCarter.Modules;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddCarter();
builder.Services.AddOpenApi();
builder.Services.AddValidation();
builder.Services.AddSingleton<HealthService>();
builder.Services.AddSingleton<CandidateFormatter>();

var app = builder.Build();

app.MapGet("/", () => "Hello, World!");
app.MapGet("/increment/{count:int}", (int count, int by = 1) =>
  TypedResults.Ok(new IncrementResult(count + by))
);

app.MapCarter();
app.MapOpenApi();
app.MapScalarApiReference();

app.Run();

public record IncrementResult(int Count);
