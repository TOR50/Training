using Microsoft.EntityFrameworkCore;

namespace BusinessLogicLayer.Models
{
    public class AppDb : DbContext
    {
        public AppDb(DbContextOptions<AppDb> options) : base(options) { }

        public DbSet<Users> Users { get; set; }
        public DbSet<Orders> Orders { get; set; }
        public DbSet<Books> Books { get; set; }
        public DbSet<Products> Products { get; set; }
        public DbSet<Movies> Movies { get; set; }
        public DbSet<Tasks> Tasks { get; set; }
    }
}