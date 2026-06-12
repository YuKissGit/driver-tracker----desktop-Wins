using System;

namespace DeliverySystem.Models
{
    public class DeliveryPoint
    {
        public Guid CustomerId { get; set; }
        public string CustomerName { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public int StopTimeMinutes { get; set; }
    }
}
