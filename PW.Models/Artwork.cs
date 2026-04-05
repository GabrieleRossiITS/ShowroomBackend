namespace PW.Models
{
    public class Artwork
    {
        public int Id { get; set; }
        public string ArchiveId { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public int Year { get; set; }
        public string HistoricalPeriod { get; set; } = string.Empty;
        public string Support { get; set; } = string.Empty;
        public string Camera { get; set; } = string.Empty;
        public string Dimensions { get; set; } = string.Empty;
        public string ImageUrl { get; set; } = string.Empty;
    }
}
