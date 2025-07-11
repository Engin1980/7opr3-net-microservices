using UserBOService.Services;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddSingleton<AppUserService>();
builder.Services.AddControllers(); // let controllers can use services via constructor injection

var app = builder.Build();
app.MapControllers();
app.Run();
