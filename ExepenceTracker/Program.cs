using ExepenceTracker.Data;
using ExepenceTracker.IServices;
using ExepenceTracker.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(option =>
    option.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));   // mapping connection string and AppDbContext


// Add services to the container.
builder.Services.AddControllers();

builder.Services.AddScoped<IAuthService, AuthService>(); 
builder.Services.AddScoped<ICategoryService, CategoryService>(); 


var app = builder.Build();

// Configure the HTTP request pipeline.
app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();