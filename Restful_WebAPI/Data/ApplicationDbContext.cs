using Microsoft.EntityFrameworkCore;
using Restful_WebAPI.Models;

namespace Restful_WebAPI.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options):base(options)
        {
            
        }
        public DbSet<Student> students {  get; set; }
    }
}
