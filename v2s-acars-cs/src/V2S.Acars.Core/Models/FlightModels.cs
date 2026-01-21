namespace V2S.Acars.Core.Models
{
    public enum FlightPhase
    {
        Preflight,
        TaxiOut,
        Takeoff,
        Climb,
        Cruise,
        Descent,
        Approach,
        Landed,
        TaxiIn,
        Arrived
    }

    public class FlightData
    {
        public double Altitude { get; set; }
        public double GroundSpeed { get; set; }
        public double VerticalSpeed { get; set; }
        public double Latitude { get; set; }
        public double Longitude { get; set; }
        public double Heading { get; set; }
        public double FuelUsed { get; set; }
        public FlightPhase Phase { get; set; } = FlightPhase.Preflight;
        public DateTime Timestamp { get; set; } = DateTime.UtcNow;
    }
}
