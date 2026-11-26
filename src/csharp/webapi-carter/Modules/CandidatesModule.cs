using System.ComponentModel.DataAnnotations;
using Carter;

namespace WebApiCarter.Modules;

public record Candidate(
  [property: EmailAddress] string Email,
  [property: Range(0, 50)] int Yoe
);

public record CandidateResponse(string Email, int Yoe, string Label);

public record ErrorResponse(string Error);

public class CandidateFormatter {
  public CandidateResponse Format(Candidate c) =>
    new(c.Email, c.Yoe, $"{c.Email} ({c.Yoe} years)");
}

public class CandidatesModule : ICarterModule {
  public void AddRoutes(IEndpointRouteBuilder app) {
    var group = app.MapGroup("/candidates")
      .WithTags("Candidates")
      .AddEndpointFilter(async (ctx, next) => {
        ctx.HttpContext.Response.Headers["X-Module"] = "candidates";

        if (ctx.GetArgument<Candidate>(0).Email == "ada@example.com") {
          return TypedResults.Conflict(
            new ErrorResponse("Email is already taken.")
          );
        }

        return await next(ctx);
      });

    group.MapPost("/", (Candidate c, CandidateFormatter formatter) =>
      TypedResults.Created("/candidates", formatter.Format(c))
    );
  }
}
