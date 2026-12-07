using Microsoft.EntityFrameworkCore;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : DbContext(options)
{
    public DbSet<UsedTextbookExchange.Models.Book> Book { get; set; } = default!;
    public DbSet<UsedTextbookExchange.Models.Seller> Seller { get; set; } = default!;
}
