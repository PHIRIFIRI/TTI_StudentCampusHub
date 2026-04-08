using Microsoft.EntityFrameworkCore;
using TTI_StudentCampusHub.Components;
using TTI_StudentCampusHub.Data;


var builder = WebApplication.CreateBuilder(args);

// ── Blazor with interactive server rendering ──────────
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// ── SignalR tuning for Render.com ─────────────────────
// Render's free tier can have slow connections.
// These settings prevent SignalR from timing out too early,
// which is what causes checkboxes and buttons to stop working.
builder.Services.AddSignalR(options =>
{
    options.ClientTimeoutInterval = TimeSpan.FromSeconds(60);
    options.KeepAliveInterval = TimeSpan.FromSeconds(15);
    options.HandshakeTimeout = TimeSpan.FromSeconds(30);
    options.MaximumReceiveMessageSize = 32 * 1024; // 32 KB
});

// ── Database ──────────────────────────────────────────
// Build a safe, absolute path for the SQLite file.
// On Render this resolves to: /app/TTIStudentHub.db
// (placed in the app folder itself — always exists)
var dbFolder = AppContext.BaseDirectory;
var dbPath = Path.Combine(dbFolder, "TTIStudentHub.db");

// Override whatever is in appsettings with this safe path
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite($"Data Source={dbPath}"));

// ── Auth service (only if you added the login page) ───
/*builder.Services.AddScoped<AdminAuthService>();*/

var app = builder.Build();

// ── Create DB directory and tables on startup ─────────
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

    // Ensure the folder exists before EF tries to create the file
    var folder = Path.GetDirectoryName(dbPath);
    if (!string.IsNullOrEmpty(folder))
        Directory.CreateDirectory(folder);

    // Creates all tables if they do not exist yet
    db.Database.EnsureCreated();

    // Populate mock student data if tables are empty
    SeedData.Initialize(db);
}

// ── Middleware pipeline ───────────────────────────────
    if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseAntiforgery();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
