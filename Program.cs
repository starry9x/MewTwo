using Koda.Data;
using Koda.Frontend.Components;
using Koda.Models;
using Koda.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorComponents().AddInteractiveServerComponents();

builder.Services.AddDbContextFactory<AppDbContext>(o =>
    o.UseSqlServer(builder.Configuration.GetConnectionString("Default")));

builder.Services.AddScoped<Email>();
builder.Services.AddSingleton<DashboardService>();

builder.Services.AddAuthentication("KodaCookie")
    .AddCookie("KodaCookie", o => o.LoginPath = "/login");

builder.Services.AddAuthentication("KodaCookie")
    .AddCookie("KodaCookie", o =>
    {
        o.LoginPath = "/login";
        o.ExpireTimeSpan = TimeSpan.FromMinutes(45);
        o.SlidingExpiration = true;
    });

builder.Services.AddCascadingAuthenticationState();
builder.Services.AddScoped<ResetFlow>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();
app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>().AddInteractiveServerRenderMode();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<IDbContextFactory<AppDbContext>>().CreateDbContext();
    var hasher = new PasswordHasher<User>();
    foreach (var u in db.Users.Where(u => u.PasswordHash == "SEED"))
        u.PasswordHash = hasher.HashPassword(u, "Koda@1234");
    db.SaveChanges();
}

app.MapPost("/logout", async (HttpContext ctx) =>
{
    await ctx.SignOutAsync("KodaCookie");
    return Results.Redirect("/login");
}).DisableAntiforgery();

app.Run();