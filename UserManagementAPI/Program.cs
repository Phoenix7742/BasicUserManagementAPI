using UserManagementAPI.Models;
using UserManagementAPI.Controllers;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;


var builder = WebApplication.CreateBuilder(args);


var key = "your_super_secret_key_here"; // Store securely in production


builder.Services.AddControllers(); // Controllers
builder.Services.AddAuthentication(options => // Authentication
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = false,
        ValidateAudience = false,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key))
    };
});
builder.Services.AddAuthorization(); // Authorization
builder.Logging.ClearProviders(); // Logging
builder.Logging.AddConsole(); // Logging
builder.Logging.AddDebug(); // Logging
builder.Logging.SetMinimumLevel(LogLevel.Information); // Logging

var app = builder.Build();

//Middleware
app.UseMiddleware<ErrorHandlingMiddleware>();
app.UseAuthorization();
app.UseAuthentication();
app.UseMiddleware<RequestResponseLoggingMiddleware>();
app.UseHttpsRedirection();
app.MapControllers();

UsersController.users[1] = new User { Id = 1, Username = "eve", Email = "eve@example.com", FullName = "Eve Evans" };
UsersController.users[2] = new User { Id = 2, Username = "frank", Email = "frank@example.com", FullName = "Frank Foster" };
UsersController.users[3] = new User { Id = 3, Username = "grace", Email = "grace@example.com", FullName = "Grace Green" };
UsersController.nextId = 4;

UserManagementAPI.Controllers.UsersController.nextId = 4;


app.MapGet("/", () => "User Management API is running.");


app.Run();
