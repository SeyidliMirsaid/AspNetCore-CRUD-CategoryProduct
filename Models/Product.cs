using System.Text.Json.Serialization;

namespace AspNetCore_CRUD_CategoryProduct.Models
{
    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int Stock { get; set; }

        public int CategoryId { get; set; }

        [JsonIgnore]
        public Category CategoryNav { get; set; }
    }
}
