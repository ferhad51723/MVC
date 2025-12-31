using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace WebAppMVC.Migrations
{
    /// <inheritdoc />
    public partial class SeedProductsData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Products",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Price = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    ImageUrl = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Products", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "Id", "Description", "ImageUrl", "Name", "Price" },
                values: new object[,]
                {
                    { 1, "Təzə və ətirli qırmızı qızılgüllər.", "rose.jpg", "Zərif Qızılgül", 25.50m },
                    { 2, "Az qulluq tələb edən ofis bitkisi.", "cactus.jpg", "Dekorativ Kaktus", 12.00m },
                    { 3, "Xüsusi günlər üçün zərif seçim.", "peony.jpg", "Ağ Pion", 35.00m },
                    { 4, "Həm dekorativ, həm də faydalı bitki.", "aloe.jpg", "Aloe Vera", 18.20m },
                    { 5, "Eleqant görünüşlü bənövşəyi orxideya.", "orchid.jpg", "Orxideya", 55.00m }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Products");
        }
    }
}
