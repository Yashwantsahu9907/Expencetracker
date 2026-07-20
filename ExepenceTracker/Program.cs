using ExepenceTracker.Data;
using ExepenceTracker.IServices;
using ExepenceTracker.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(option =>
    option.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));   // mapping connection string and AppDbContext


// Jwt Authenticattion and authorizaation
builder.Services.AddAuthentication(options =>     //Register JWT
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;  //whenever a request come in use jWt bearer authentication to identify the user
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;  //Authenticationscheme tel which authentication method you use google, facebook here we selected JWT bearer
})
.AddJwtBearer(options =>
{
    options.RequireHttpsMetadata = false;
    options.SaveToken = true;

    options.TokenValidationParameters = new TokenValidationParameters  // token validation parameter contain all validation rule 
   {
       ValidateIssuer = true,   // who generate token
       ValidateAudience = true,   // who should use token
       ValidateLifetime = true,
       ValidateIssuerSigningKey = true,

        ValidIssuer = builder.Configuration["JWT:Issuer"],
        ValidAudience = builder.Configuration["JWT:Audience"],

        IssuerSigningKey = new SymmetricSecurityKey(
    Encoding.UTF8.GetBytes(builder.Configuration["JWT:Key"]!) // jWt liberary need the key as bytes not a normal string  so utf-8 convert string into bytes
       )
    };
});

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddAuthorization();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddScoped<IAuthService, AuthService>(); 
builder.Services.AddScoped<ICategoryService, CategoryService>();
builder.Services.AddScoped<IExpenceService, ExpenceService>();
builder.Services.AddScoped<IIncomeService, IncomeService>();


var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Configure the HTTP request pipeline.
app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();