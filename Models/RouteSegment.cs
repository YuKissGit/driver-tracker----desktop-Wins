namespace DeliverySystem.Models
{
    public class RouteSegment
    {
        public string Origin { get; set; } = string.Empty;
        public string Destination { get; set; } = string.Empty;
        public double DistanceKm { get; set; }
        public double DurationMinutes { get; set; }
    }
}
