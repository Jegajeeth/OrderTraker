using BookLet.UI.Models;
using Microsoft.EntityFrameworkCore;

namespace BookLet.UI.Extentions;

public static class AddDBConnectionExtension
{
    private static readonly bool useInMemoryBookDB = false;
    public static IServiceCollection AddBookDBConnection(this IServiceCollection services, IConfiguration Configuration)
    {

        if (useInMemoryBookDB)
        {
            services.AddDbContext<BookDBContext>(options => options.UseInMemoryDatabase(databaseName: "test"));
            Console.WriteLine("Using in-memory database for BookDBContext");
        }
        else
        {
            services.AddDbContext<BookDBContext>(options => options.UseSqlServer(Configuration.GetConnectionString("BooksDB") ?? throw new InvalidOperationException("Connection string 'BooksDB' not found.")));
        }
        return services;
    }
}