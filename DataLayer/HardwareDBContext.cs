using BusinessLayer;
using BusinessLayer.Products;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using System.Reflection.Metadata;

namespace DataLayer
{
    public class HardwareDBContext : IdentityDbContext<User>
    {
        public HardwareDBContext()
        {

        }
        public HardwareDBContext(DbContextOptions contextOptions) : base(contextOptions)
        {

        }
        protected override void OnConfiguring(DbContextOptionsBuilder OptionsBuilder)
        {
            if (!OptionsBuilder.IsConfigured)
            {
                //OptionsBuilder.UseSqlServer("Server=DESKTOP-J5Q5EQD;Database=HardwareStore;Trusted_Connection=True;TrustServerCertificate=True;");
                //OptionsBuilder.UseSqlServer("Server=DESKTOP-J5Q5EQD;Database=HardwareStore;User=SQLUser;Password=JustPassword;Trusted_Connection=True;TrustServerCertificate=True;");
                OptionsBuilder.UseSqlServer("Server=DESKTOP-27E2D0J\\SQLEXPRESS;Database=Diplomen;Trusted_Connection=True;TrustServerCertificate=True;");

            }
            base.OnConfiguring(OptionsBuilder);
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Order>().Property(o => o.Status).HasConversion<string>();


            

            base.OnModelCreating(modelBuilder);


            




        }

        
        public DbSet<Order> Orders { get; set; }
        public DbSet<Transaction> Bills { get; set; }
        public DbSet<Cart> Carts { get; set; }



        //Products
        public DbSet<Case> Cases { get; set; }
        public DbSet<CPU> CPUs { get; set; }
        public DbSet<GPU> GPUs { get; set; }
        public DbSet<Motherboard> Motherboards { get; set; }
        public DbSet<PowerSupply> PowerSupplies { get; set; }
        public DbSet<RAM> RAMs { get; set; }
        public DbSet<Storage> Storages { get; set; }

        //Accesories
        public DbSet<Headphones> Headphones { get; set; }
        public DbSet<Mouse> Mouses { get; set; }
        public DbSet<Keyboard> Keyboards { get; set; }


        public DbSet<Image> Images { get; set; }



    }
}