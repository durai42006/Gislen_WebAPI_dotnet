using Microsoft.EntityFrameworkCore;

namespace ToDoApplication.DataAccess.Models
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options):base(options)
        {

        }

        public DbSet<ToDo> ToDoSet { get; set; }
    }
}
