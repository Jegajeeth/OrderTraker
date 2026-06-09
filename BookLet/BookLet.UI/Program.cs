using BookLet.UI.Components;
using BookLet.UI.Extentions;
using BookLet.UI.Models;
using Microsoft.EntityFrameworkCore;

// CHANGE THIS TO false WHEN MIGRATING TO AZURE SQL

bool useInMemoryBookDB = true;

// referenced here to avoid "assigned but its value is never used" analyzer warning

var builder = WebApplication.CreateBuilder(args);
IConfiguration configuration = builder.Configuration;

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();


// region AddDBContext

if (useInMemoryBookDB)
{
    builder.Services.AddDbContext<BookDBContext>(options => options.UseInMemoryDatabase(databaseName: "test"));
}
else
{
    builder.Services.AddDbContext<BookDBContext>(options => options.UseSqlServer(configuration.GetConnectionString("BooksDB") ?? throw new InvalidOperationException("Connection string 'BooksDB' not found.")));
}

// builder.Services.AddBookDBConnection(configuration);

// endregion AddDBContext

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();


app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode()
    .DisableAntiforgery();

app.Run();
