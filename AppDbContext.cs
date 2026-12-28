using GreenBank.Models;
using Microsoft.EntityFrameworkCore;

namespace GreenBank;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Customer> customers { get; set; }
    public DbSet<Account> accounts { get; set; }
}
