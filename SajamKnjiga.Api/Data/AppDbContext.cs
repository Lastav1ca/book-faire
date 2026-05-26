using Microsoft.EntityFrameworkCore;
using SajamKnjiga.Api.Domain;

namespace SajamKnjiga.Api.Data;

public class AppDbContext : DbContext{

    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { } // konstruktor

    public DbSet<Book> Books { get; set; }
}