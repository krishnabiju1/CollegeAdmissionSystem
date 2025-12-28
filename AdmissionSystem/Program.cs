using AdmissionSystem.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container
builder.Services.AddControllersWithViews();

// Add DbContext
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Add session support
builder.Services.AddSession();  // <-- important for Admin login

var app = builder.Build();

// Configure the HTTP request pipeline
app.UseStaticFiles();   // serve wwwroot files (CSS, JS)
app.UseSession();       // enable session middleware
app.UseRouting();       // route incoming requests

// Default route
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Admin}/{action=Login}/{id?}");

app.Run();
