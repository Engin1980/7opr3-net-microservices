using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using OrderBOService.Services;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers(); // enable services for controllers
builder.Services.AddSingleton<OrderService>();

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
      options.TokenValidationParameters = new TokenValidationParameters
      {
        ValidateIssuer = true,
        ValidateAudience = false,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,

        ValidIssuer = KeyProvider.KeyProvider.IdentityProviderIssuer,
        IssuerSigningKey = new SymmetricSecurityKey(KeyProvider.KeyProvider.JwtKey)
      };
    });

builder.Services.AddAuthorization();


var app = builder.Build();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.Run();
