using InvestTrack.Api.Data;
using Microsoft.EntityFrameworkCore;

using InvestTrack.Api.Repositories.Assets;
using InvestTrack.Api.Services.Assets;

using InvestTrack.Api.Repositories.Users;
using InvestTrack.Api.Services.Auth;

using InvestTrack.Api.Repositories.Operations;
using InvestTrack.Api.Repositories.Portfolio;
using InvestTrack.Api.Services.Operations;
using InvestTrack.Api.Services.Portfolio;

using InvestTrack.Api.Services.Dashboard;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString)));

builder.Services.AddScoped<IAssetRepository, AssetRepository>();
builder.Services.AddScoped<IAssetService, AssetService>();

builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IAuthService, AuthService>();

builder.Services.AddScoped<IPortfolioRepository, PortfolioRepository>();
builder.Services.AddScoped<IOperationRepository, OperationRepository>();
builder.Services.AddScoped<IOperationService, OperationService>();
builder.Services.AddScoped<IPortfolioService, PortfolioService>();

builder.Services.AddScoped<IDashboardService, DashboardService>();

builder.Services.AddCors(options => {
    options.AddPolicy("AllowFrontend", policy => {
        policy
            .WithOrigins("http://localhost:5173")
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

var app = builder.Build();

app.UseCors("AllowFrontend");

if (app.Environment.IsDevelopment()) {
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();