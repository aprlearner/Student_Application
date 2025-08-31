using Microsoft.EntityFrameworkCore;
using EF_Code_First.Models;

namespace EF_Code_First.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext>options):base(options)
        {
            
        }
        public DbSet<Student> students { get; set; }
    }
}
