namespace PW.Models
{
    public class Souvenir
    {
        public string Id { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public SouvenirInventory Inventory { get; set; } = new();
        public List<string> Images { get; set; } = new();
        public string ShortDescription { get; set; } = string.Empty;
        public Dictionary<string, object> Specifications { get; set; } = new();
        public List<int> RelatedItems { get; set; } = new();
    }

    public class SouvenirInventory
    {
        public bool InStock { get; set; }
        public int QuantityAvailable { get; set; }
    }
}
