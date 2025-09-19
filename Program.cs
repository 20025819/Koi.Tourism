using Koi.Tourism.Data;
using Koi.Tourism.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// --- DB (keep your own connection string name) ---
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// --- Identity (uses your ApplicationUser) ---
builder.Services
    .AddDefaultIdentity<ApplicationUser>(options =>
    {
        // If you are NOT doing email confirmation right now:
        options.SignIn.RequireConfirmedAccount = false;
    })
    .AddRoles<IdentityRole>()
    .AddEntityFrameworkStores<AppDbContext>();

// (Optional but recommended) ensure the auth cookie knows where to go
builder.Services.ConfigureApplicationCookie(opt =>
{
    opt.LoginPath = "/Identity/Account/Login";
    opt.LogoutPath = "/Identity/Account/Logout";
    opt.AccessDeniedPath = "/Identity/Account/AccessDenied";
});

// MVC + Razor Pages
builder.Services.AddControllersWithViews();
builder.Services.AddRazorPages(); // <-- IMPORTANT for /Identity pages

var app = builder.Build();

// Error handling, static files, etc.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication(); // <-- IMPORTANT
app.UseAuthorization();  // <-- IMPORTANT

// MVC default route
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

// Identity Razor Pages (Login/Register/etc.)
app.MapRazorPages(); // <-- IMPORTANT

// (Optional) seed on startup
using (var scope = app.Services.CreateScope())
{
    await Seed.RunAsync(scope.ServiceProvider);
}

app.Run();
