namespace PW.Models
{
    public class Exhibition
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Location { get; set; } = string.Empty;
        public string MapsUrl { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string Description { get; set; } = string.Empty;
        public List<TicketTier> TicketTiers { get; set; } = new();
    }

    public class TicketTier
    {
        public string Id { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public decimal Price { get; set; }
    }

    public class TimeSlot
    {
        public string Time { get; set; } = string.Empty;
        public int RemainingTickets { get; set; }
        public bool IsAvailable { get; set; }
    }

    public class SlotResponse
    {
        public string RequestedDate { get; set; } = string.Empty;
        public List<TimeSlot> Slots { get; set; } = new();
    }
}
