using Microsoft.EntityFrameworkCore;
using WebAppMVC.Data;

namespace WebAppMVC.Data
{
    public class Pronia : DbContext
    {
        public Pronia(DbContextOptions<Pronia> options) : base(options) { }
        public DbSet<Slider> Sliders { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Slider>().HasData(
                new Slider
                {
                    Id = 1,
                    Title = "Gözəl Bitkilər",
                    Description = "Evini yaşıl et",
                    ImageUrl = "assets/images/website-images//1-1-524x617.png"
                },
                new Slider
                {
                    Id = 2,
                    Title = "Yeni Kolleksiya",
                    Description = "Endirimləri qaçırma",
                    ImageUrl = "assets/images/website-images//1-2-524x617.png"
                }
            );
        }
    }
}