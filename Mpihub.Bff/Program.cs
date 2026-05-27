using Mpihub.Bff.Auth;
using Mpihub.Bff.Authorization;
using Mpihub.Bff.Data;
using Mpihub.Bff.Endpoints;
using Mpihub.Bff.MultiTenancy;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.OpenIdConnect;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Protocols.OpenIdConnect;

var builder = WebApplication.CreateBuilder(args);

// DB
builder.Services.AddDbContext<AppDbContext>(o =>
    o.UseNpgsql(builder.Configuration.GetConnectionString("Db")));

// Keycloak options
builder.Services.Configure<KeycloakOptions>(builder.Configuration.GetSection("Keycloak"));
var kc = builder.Configuration.GetSection("Keycloak").Get<KeycloakOptions>()!;

// Middlewares
builder.Services.AddTransient<WorkspaceResolutionMiddleware>();
builder.Services.AddTransient<WorkspaceMembershipMiddleware>();

// AuthN
builder.Services
    .AddAuthentication(o =>
    {
        o.DefaultScheme = CookieAuthenticationDefaults.AuthenticationScheme;
        o.DefaultChallengeScheme = OpenIdConnectDefaults.AuthenticationScheme;
    })
    .AddCookie(o =>
    {
        o.Cookie.Name = "__Host-mpihub";
        o.Cookie.HttpOnly = true;
        o.Cookie.SameSite = SameSiteMode.Lax;
        o.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest; // prod: Always
        o.SlidingExpiration = true;
        o.ExpireTimeSpan = TimeSpan.FromHours(8);
    })
    .AddOpenIdConnect(o =>
    {
        o.Authority = kc.Authority;
        o.RequireHttpsMetadata = kc.RequireHttpsMetadata;
        o.ClientId = kc.ClientId;
        o.ClientSecret = kc.ClientSecret;

        o.ResponseType = OpenIdConnectResponseType.Code;
        o.CallbackPath = kc.CallbackPath;
        o.SignedOutCallbackPath = kc.SignedOutCallbackPath;

        o.SaveTokens = true;
        o.GetClaimsFromUserInfoEndpoint = true;

        o.Scope.Clear();
        o.Scope.Add("openid");
        o.Scope.Add("profile");
        o.Scope.Add("email");
    });

// AuthZ
builder.Services.AddSingleton<IAuthorizationHandler, WorkspaceAuthorizationHandler>();

builder.Services.AddAuthorization(o =>
{
    o.AddPolicy(WorkspacePolicies.Member, p => p.Requirements.Add(new WorkspaceRoleRequirement("Owner", "Admin", "Member", "Guest")));
    o.AddPolicy(WorkspacePolicies.Admin, p => p.Requirements.Add(new WorkspaceRoleRequirement("Owner", "Admin")));
    o.AddPolicy(WorkspacePolicies.Owner, p => p.Requirements.Add(new WorkspaceRoleRequirement("Owner")));
});

var app = builder.Build();

// Order matters
app.UseAuthentication();

app.UseMiddleware<WorkspaceResolutionMiddleware>();
app.UseMiddleware<WorkspaceMembershipMiddleware>();

app.UseAuthorization();

// Global endpoints
app.MapMeEndpoints();
app.MapWorkspaceEndpoints();

// Workspace endpoints (middleware strips /w/{slug})
app.MapChannelEndpoints();
app.MapMessageEndpoints();

// Auth endpoints
app.MapGet("/auth/login", (HttpContext ctx, string? returnUrl) =>
{
    returnUrl = string.IsNullOrWhiteSpace(returnUrl) ? "/" : returnUrl;
    return Results.Challenge(new Microsoft.AspNetCore.Authentication.AuthenticationProperties
    {
        RedirectUri = returnUrl
    });
});

app.MapPost("/auth/logout", async (HttpContext ctx) =>
{
    await ctx.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
    await ctx.SignOutAsync(OpenIdConnectDefaults.AuthenticationScheme);
    return Results.Ok();
});

app.Run();
