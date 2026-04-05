namespace PW.Models
{
    public class Exhibition
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Location { get; set; } = string.Empty;
        public string MapsUrl { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public DateOnly StartDate { get; set; }
        public DateOnly EndDate { get; set; }
        public string Description { get; set; } = string.Empty;
        public string ImageUrl { get; set; } = string.Empty;
        public IEnumerable<Ticket> Tickets { get; set; } = Enumerable.Empty<Ticket>();
    }
}
