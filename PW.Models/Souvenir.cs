using System.Text.Json;

namespace PW.Models
{
    public class Souvenir
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string ShortDescription { get; set; } = string.Empty;
        public string FullDescription { get; set; } = string.Empty;
        public JsonDocument? Specifications { get; set; }
        public Category Category { get; set; } = default!;
        public decimal Price { get; set; }
        public bool InStock { get; set; }
        public int QuantityAvailable { get; set; }
        public string ImageUrl { get; set; } = string.Empty;
    }
}
