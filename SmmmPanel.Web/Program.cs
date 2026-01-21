using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SmmmPanel.Web.Data;
using SmmmPanel.Web.Models.Auth;
using SmmmPanel.Web.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// Database Context
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlite("Data Source=smmmpanel.db"));

// Identity Configuration
builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
{
    options.Password.RequireDigit = false;
    options.Password.RequireLowercase = false;
    options.Password.RequireUppercase = false;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequiredLength = 6;
})
.AddEntityFrameworkStores<ApplicationDbContext>()
.AddDefaultTokenProviders();

builder.Services.AddScoped<SmmmPanel.Web.Services.CompanyRiskService>();
builder.Services.AddScoped<SmmmPanel.Web.Services.ReportingService>();
builder.Services.AddScoped<SmmmPanel.Web.Services.AuditExportService>();
builder.Services.AddScoped<SmmmPanel.Web.Services.BackupService>();
builder.Services.AddSignalR();

QuestPDF.Settings.License = QuestPDF.Infrastructure.LicenseType.Community;

builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Account/Login";
    options.AccessDeniedPath = "/Account/AccessDenied";
});

var app = builder.Build();

// Seed Data
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        // Auto-migration
        var context = services.GetRequiredService<ApplicationDbContext>();
        context.Database.EnsureCreated(); // Simplified for prototype, normally use Migrations

        await RoleSeeder.SeedRolesAndAdminAsync(services);
    }
    catch (Exception ex)
    {
        var logger = services.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "An error occurred while seeding the database.");
    }
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication(); // Important: Add Authentication before Authorization
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.MapHub<SmmmPanel.Web.Hubs.NotificationHub>("/notificationHub");

// Seed Data
using (var scope = app.Services.CreateScope())
{
    await SmmmPanel.Web.Data.DbSeeder.Seed(scope.ServiceProvider);
}

app.Run();
