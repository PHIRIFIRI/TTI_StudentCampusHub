using Microsoft.EntityFrameworkCore;
using TTI_StudentCampusHub.Components;
using TTI_StudentCampusHub.Data;



var builder = WebApplication.CreateBuilder(args);

// Register Blazor with interactive server-side rendering.
// This enables real-time UI updates without page reloads.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// Register the SQLite database using the connection string
// from appsettings.json. "Data Source=TTIStudentHub.db"
// means a single .db file in the app root.
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(
        builder.Configuration.GetConnectionString("DefaultConnection")));

var app = builder.Build();

// On startup: create database tables if they don't exist,
// then populate mock data via SeedData.
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated(); // Creates TTIStudentHub.db automatically
    SeedData.Initialize(db);     // Adds mock students if table is empty
}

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