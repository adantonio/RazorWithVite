using Microsoft.EntityFrameworkCore;
namespace razorwithvite.DBContext;

public class ApplicationContext : DbContext
{
    public DbSet<Entities.DemoModel> TestEntities { get; set; }

    public ApplicationContext(DbContextOptions<ApplicationContext> options) : base(options)
    {
    }
}