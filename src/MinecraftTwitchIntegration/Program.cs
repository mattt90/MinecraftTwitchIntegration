using MinecraftTwitchIntegration.Options;
using MinecraftTwitchIntegration.Commanders;
using MinecraftTwitchIntegration.StreamClients;
using MinecraftTwitchIntegration.Data;
using Microsoft.EntityFrameworkCore;
using MinecraftTwitchIntegration;

var builder = WebApplication.CreateBuilder(args);

builder.Configuration
    .AddJsonFile("appsettings.json", false, false)
    .AddJsonFile("appsettings.Development.json", true, false);

builder.Services
    .Configure<MinecraftOptions>(
        builder.Configuration.GetSection(
            MinecraftOptions.Key));

builder.Services
    .Configure<TwitchOptions>(
        builder.Configuration.GetSection(
            TwitchOptions.Key));

//builder.Services.AddTransient<IStreamClient, TwitchStreamClient>();
builder.Services.AddHostedService<TwitchStreamClient>();
builder.Services.AddTransient<IMinecraftServerCommander, MinecraftServerCommander>();

// Add services to the container.
builder.Services.AddRazorPages();

builder.Services.AddDbContextFactory<DataContext>(options => 
{
    options.UseSqlite(
    //options.UseNpgsql(
        builder.Configuration.GetConnectionString("Database"),
        m => m.MigrationsAssembly(typeof(MinecraftItem).Assembly.FullName));
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapRazorPages();

app.Run();
