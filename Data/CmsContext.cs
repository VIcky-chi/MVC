using Microsoft.EntityFrameworkCore;
using WebApplication1.Models;

namespace WebApplication1.Data
{
    public class CmsContext:DbContext
    {
        public CmsContext(DbContextOptions<CmsContext>options):base(options)
        { 
        
        }

        public DbSet<Animation> Tabletests1121755 { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
           
        }
    }
}
