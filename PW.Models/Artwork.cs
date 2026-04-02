namespace PW.Models
{
    public class Artwork
    {
        public int Id { get; set; }
        public string ArchiveId { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public int Year { get; set; }
        public bool IsOriginal { get; set; }
        public string ImageUrl { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public bool IsFallback { get; set; }
    }

    public class ArtworkDetail
    {
        public string ArchiveId { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public int Year { get; set; }
        public bool IsOriginal { get; set; }
        public string ImageUrl { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public ArtworkContext Context { get; set; } = new();
        public TechnicalInfo TechnicalInfo { get; set; } = new();
    }

    public class ArtworkContext
    {
        public string Location { get; set; } = string.Empty;
        public string HistoricalPeriod { get; set; } = string.Empty;
    }

    public class TechnicalInfo
    {
        public string Support { get; set; } = string.Empty;
        public string Camera { get; set; } = string.Empty;
        public string Dimensions { get; set; } = string.Empty;
    }
}
