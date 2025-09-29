using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IKIEA.DL.Contexts
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> OptionBulider):base(OptionBulider) 
        {
        }

        //protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)

        //    => optionsBuilder.UseSqlServer("ConnectionString");


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        
         =>   modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);
        

        public DbSet<Department> Departments { get; set; }
    }
}
