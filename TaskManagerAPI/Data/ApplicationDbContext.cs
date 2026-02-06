using Microsoft.EntityFrameworkCore;
using TaskManagerAPI.Models;
namespace TaskManagerAPI.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions options) : base(options)
        {
        }

        protected ApplicationDbContext()
        {
        }

        public DbSet<Models.Task> Tasks { get; set; }  
    }
}
