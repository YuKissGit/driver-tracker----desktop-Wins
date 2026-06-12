using System;
using System.Collections.Generic;

namespace DeliverySystem.Models
{
    public class Trip
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid DriverId { get; set; }
        public string DriverName { get; set; } = string.Empty;
        public DateTime Date { get; set; }
        public List<DeliveryPoint> DeliveryPoints { get; set; } = new();
        public string CompanyAddress { get; set; } = string.Empty;
        public List<RouteSegment> RouteSegments { get; set; } = new();
        
        // Calculated statistics
        public double TotalDistanceKm { get; set; }
        public double TotalDrivingTimeMinutes { get; set; }
        public double TotalStopTimeMinutes { get; set; }
        public double TotalWorkTimeMinutes { get; set; }
        public double AverageSpeedKmh { get; set; }
    }
}
