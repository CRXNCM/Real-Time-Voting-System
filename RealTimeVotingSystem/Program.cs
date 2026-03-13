using Microsoft.EntityFrameworkCore;
using Pomelo.EntityFrameworkCore.MySql.Infrastructure;
using RealTimeVotingSystem.Data;
using RealTimeVotingSystem.Hubs;
using RealTimeVotingSystem.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorPages();
builder.Services.AddSignalR();

// Configure EF Core with MySQL (XAMPP)
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString)));

// Application services
builder.Services.AddScoped<VotingService>();

var app = builder.Build();

app.UseStaticFiles();

app.MapRazorPages();
app.MapHub<VotingHub>("/votingHub");

app.Run();