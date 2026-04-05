using System;
using System.Collections.Generic;
using System.Text;

namespace PW.Models
{
    public class Ticket
    {
        public int Id { get; set; }
        public decimal Price { get; set; }
        public int RemainingTickets { get; set; }
        public bool IsAvailable { get; set; }
        public DateTime DateTime { get; set; }
        public TicketTier Tier { get; set; } = default!;
    }

    public class TicketTier
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
    }

}
