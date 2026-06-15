using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// --- MYSQL VERBINDUNG EINRICHTEN ---
var connectionString = "server=localhost;database=projekt_datenbanken;user=root;password=";
var serverVersion = Microsoft.EntityFrameworkCore.ServerVersion.Parse("8.4.3-mysql");

builder.Services.AddDbContext<Projekt_Datenbanken.Models.CrmDbContext>(options =>
    options.UseMySql(connectionString, serverVersion));
// ------------------------------------

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();