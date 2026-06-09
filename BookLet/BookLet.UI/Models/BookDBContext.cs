using Microsoft.EntityFrameworkCore;

namespace BookLet.UI.Models;

public class BookDBContext(DbContextOptions<BookDBContext> options) : DbContext(options)
{
    public DbSet<Book> Books { get; set; }
}