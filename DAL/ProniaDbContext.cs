using Microsoft.EntityFrameworkCore;
using WebAppMvc.Models;

namespace WebAppMvc.DAL.Context
{
    // 1. Miras alma
    public class ProniaContext : DbContext
    {
        // 2. Konstruktor (Baza tənzimləmələrini qəbul edir)
        public ProniaContext(DbContextOptions<ProniaContext> options) : base(options)
        {
        }
        public DbSet<Product> Products { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Product>().HasData(
                new Product
                {
                    Id = 1,
                    Name = "Zərif Qızılgül",
                    Price = 25.50m,
                    ImageUrl = "rose.jpg",
                    Description = "Təzə və ətirli qırmızı qızılgüllər."
                },
                new Product
                {
                    Id = 2,
                    Name = "Dekorativ Kaktus",
                    Price = 12.00m,
                    ImageUrl = "cactus.jpg",
                    Description = "Az qulluq tələb edən ofis bitkisi."
                },
                new Product
                {
                    Id = 3,
                    Name = "Ağ Pion",
                    Price = 35.00m,
                    ImageUrl = "peony.jpg",
                    Description = "Xüsusi günlər üçün zərif seçim."
                },
                new Product
                {
                    Id = 4,
                    Name = "Aloe Vera",
                    Price = 18.20m,
                    ImageUrl = "aloe.jpg",
                    Description = "Həm dekorativ, həm də faydalı bitki."
                },
                new Product
                {
                    Id = 5,
                    Name = "Orxideya",
                    Price = 55.00m,
                    ImageUrl = "orchid.jpg",
                    Description = "Eleqant görünüşlü bənövşəyi orxideya."
                }
            );
        }
    }
}