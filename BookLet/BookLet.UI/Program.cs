using BookLet.UI.Models;
using BookLet.UI.Components;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// CHANGE THIS TO false WHEN MIGRATING TO AZURE SQL
const bool useInMemory = true;
if (useInMemory)
{
    builder.Services.AddDbContextFactory<BookDBContext>(o => o.UseInMemoryDatabase("test"));
}
else
{
    builder.Services.AddDbContextFactory<BookDBContext>(o =>
        o.UseSqlServer(builder.Configuration.GetConnectionString("BooksDB")));
}

builder.Services.AddHttpClient();

var app = builder.Build();

app.UseStaticFiles();
app.UseAntiforgery();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();

public partial class Program { }
