using System.ComponentModel.DataAnnotations;

namespace WebAppMvc.Models
{
    public class Category
    {
        public int Id { get; set; }
        public bool IsDeleted { get; set; }
        public DateTime CreatedAt { get; set; }
        [MaxLength(20, ErrorMessage = "max 20 symbol!!!")]
        public string Name { get; set; } = "";
        public List<Product>? Products { get; set; }
    }
}