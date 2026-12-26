using System.Security.Claims;
using Microsoft.AspNetCore.Authentication.Cookies;
using RolesClaimsPolicies.Api;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme).AddCookie();

// 2- A policy is a rule with a name. All conditions inside must be true.
builder.Services.AddAuthorizationBuilder()
    .AddPolicy("ApproveInvoices", policy => policy
        .RequireRole("manager")
        .RequireClaim("department", "finance"))
    .AddPolicy("SeeSalaries", policy => policy
        .RequireAssertion(context =>
            context.User.IsInRole("admin") || context.User.HasClaim("department", "hr")));

var app = builder.Build();

app.UseAuthentication();
app.UseAuthorization();

app.MapDefaultEndpoints();
app.MapDemoLogin();

// 3- Role: which group does the user belong to? One of the listed roles is enough.
app.MapGet("/reports", () => new { Message = "Monthly report" }).RequireAuthorization(policy => policy.RequireRole("manager", "admin"));

// 4- Claim: one fact about the user. Name and value must match.
app.MapGet("/budget", () => new { Message = "Budget of finance" }).RequireAuthorization(policy => policy.RequireClaim("department", "finance"));

// 5- Policy: the endpoint names the rule, and the rule lives in one place.
app.MapPost("/invoices/approve", () => new { Message = "Invoice approved" }).RequireAuthorization("ApproveInvoices");
app.MapGet("/salaries", () => new { Message = "List of salaries" }).RequireAuthorization("SeeSalaries");

app.Run();
