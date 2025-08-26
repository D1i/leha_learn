using Microsoft.Extensions.Options;
using System.Security.Cryptography.X509Certificates;

namespace WebApplication3.Domain
{
    public class DataContext : Dbcontext
    {


        public DbSet<User> Users { get; set; }

        public DataContext()
        {
         public DataContext(DbContextOptions<DataContext>) : base(Options)
        }
    }
}
