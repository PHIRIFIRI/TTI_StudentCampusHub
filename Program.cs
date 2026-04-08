using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using TTI_StudentCampusHub.Components;
using TTI_StudentCampusHub.Data;



var builder = WebApplication.CreateBuilder(args);

// Register Blazor with interactive server-side rendering.
// This enables real-time UI updates without page reloads.
// Register services
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddIdentity<IdentityUser, IdentityRole>()
    .AddEntityFrameworkStores<AppDbContext>()
    .AddDefaultTokenProviders();

builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/login";
    options.AccessDeniedPath = "/denied";
});

// Now build
var app = builder.Build();

// Create scope, ensure DB, seed
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated();
    SeedData.Initialize(db);
}

// Force HTTPS — redirects any http:// request to https://
app.UseHttpsRedirection();

// HSTS — tells browsers to always use HTTPS for this domain (1 year)
app.UseHsts();

// These two lines enforce authentication + role checks on every request
//app.UseAuthentication();
//app.UseAuthorization();
// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
    
    {
        app.UseExceptionHandler("/Error");
        app.UseHsts();
    }

app.UseHttpsRedirection();
app.UseStaticFiles();   // Serves wwwroot files (CSS, images)
app.UseAntiforgery();   // Required for Blazor forms

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();