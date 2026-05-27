using Microsoft.AspNetCore.Authorization;

namespace Mpihub.Bff.Endpoints;

public static class MeEndpoints
{
    public static IEndpointRouteBuilder MapMeEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapGet("/api/me", [Authorize] (HttpContext ctx) =>
        {
            return Results.Ok(new
            {
                sub = ctx.User.FindFirst("sub")?.Value,
                email = ctx.User.FindFirst("email")?.Value,
                name = ctx.User.FindFirst("name")?.Value ?? ctx.User.Identity?.Name
            });
        });

        return app;
    }
}
