using System.Security.Cryptography;
using System.Text;
using GymFlow.BLL;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

// No key in appsettings: a random one is used, so restarting the app logs everyone out.
var key = builder.Configuration["Jwt:Key"] ?? Convert.ToBase64String(RandomNumberGenerator.GetBytes(64));
var jwt = new JwtSettings(key, "GymFlow", "GymFlow");

builder.Services.AddBusinessLogic(builder.Configuration.GetConnectionString("DefaultConnection")!, jwt);

builder.Services.AddControllers().ConfigureApiBehaviorOptions(o =>
    o.InvalidModelStateResponseFactory = context => new BadRequestObjectResult(new
    {
        success = false,
        message = "Validation failed.",
        errors = context.ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage)
    }));

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(o =>
    o.TokenValidationParameters = new TokenValidationParameters
    {
        ValidIssuer = jwt.Issuer,
        ValidAudience = jwt.Audience,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt.Key))
    });

builder.Services.AddAuthorization(o =>
{
    o.AddPolicy("AdminOnly", p => p.RequireRole("Admin"));
    o.AddPolicy("TrainerOrAdmin", p => p.RequireRole("Trainer", "Admin"));
    o.AddPolicy("MemberOnly", p => p.RequireRole("Member"));
    o.AddPolicy("Authenticated", p => p.RequireAuthenticatedUser());
});

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(o =>
{
    var scheme = new OpenApiSecurityScheme
    {
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" }
    };
    o.AddSecurityDefinition("Bearer", scheme);
    o.AddSecurityRequirement(new OpenApiSecurityRequirement { [scheme] = Array.Empty<string>() });
});

var app = builder.Build();

app.Use(async (context, next) =>
{
    try
    {
        await next(context);
    }
    catch (Exception ex)
    {
        var known = ex as AppException;
        if (known == null) app.Logger.LogError(ex, "Unhandled error");
        context.Response.StatusCode = known?.StatusCode ?? 500;
        var message = known?.Message ?? "Something went wrong.";
        await context.Response.WriteAsJsonAsync(new { success = false, message, errors = new[] { message } });
    }
});

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.Run();
