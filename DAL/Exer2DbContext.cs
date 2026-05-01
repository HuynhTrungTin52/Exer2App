using System.Configuration;
using System.Data.Entity;
using System.Data.SqlClient;

namespace DAL
{
    public class Exer2DbContext : DbContext
    {
        public DbSet<User> Users { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Supplier> Suppliers { get; set; }
        public DbSet<Customer> Customers { get; set; }
        public Exer2DbContext() : base("name=MyDataBase")
        {
        }
    }
}