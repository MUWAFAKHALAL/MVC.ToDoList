using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using MVC.ToDoList.Data;
using MVC.ToDoList.Models;
using MVC.ToDoList.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services
builder.Services.AddDbContext<ToDoContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection") ?? "Data Source=todolist.db"));

builder.Services.AddDefaultIdentity<ApplicationUser>(options =>
{
    options.SignIn.RequireConfirmedAccount = false;
    options.Password.RequireDigit = false;
    options.Password.RequireLowercase = false;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequireUppercase = false;
    options.Password.RequiredLength = 6;
})
.AddEntityFrameworkStores<ToDoContext>();

builder.Services.AddScoped<JwtService>();

// Fixed: Configure cookie paths to use custom AccountController
builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Account/Login"; // Redirect to custom login
    options.LogoutPath = "/Account/Logout"; // Custom logout
    options.AccessDeniedPath = "/Account/AccessDenied"; // Optional denied page
    options.ExpireTimeSpan = TimeSpan.FromMinutes(60); // Session timeout
    options.SlidingExpiration = true;
});


builder.Services.AddControllersWithViews();

var app = builder.Build();

// Configure pipeline
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication(); // Before Authorization
app.UseAuthorization();

// Optional: Custom middleware for root path redirect (if needed)
app.Use(async (context, next) =>
{
    if (context.Request.Path == "/")
    {
        if (!context.User.Identity?.IsAuthenticated == true)
        {
            context.Response.Redirect("/Account/Login");
            return;
        }
    }
    await next();
});

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();