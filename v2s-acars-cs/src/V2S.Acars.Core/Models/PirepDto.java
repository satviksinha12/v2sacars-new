package com.v2s.acars.core.models;

import java.time.LocalDateTime;

public class PirepDto {
    private String username;
    private String flightId;
    private FlightDetails flightDetails;
    private FlightStats stats;
    private String status;
    private String proofType;
    private String aiCritique;

    // Inner classes for structured data
    public static class FlightDetails {
        public String dep;
        public String arr;
        public String aircraft;
        public String distance;
    }

    public static class FlightStats {
        public String fuelUsed;
        public String flightTime;
        public String landingRate;
    }

    // Getters and Setters
    public String getUsername() { return username; }
    public void setUsername(String username) { this.username = username; }

    public String getFlightId() { return flightId; }
    public void setFlightId(String flightId) { this.flightId = flightId; }

    public FlightDetails getFlightDetails() { return flightDetails; }
    public void setFlightDetails(FlightDetails flightDetails) { this.flightDetails = flightDetails; }

    public FlightStats getStats() { return stats; }
    public void setStats(FlightStats stats) { this.stats = stats; }

    public String getStatus() { return status; }
    public void setStatus(String status) { this.status = status; }

    public String getProofType() { return proofType; }
    public void setProofType(String proofType) { this.proofType = proofType; }

    public String getAiCritique() { return aiCritique; }
    public void setAiCritique(String aiCritique) { this.aiCritique = aiCritique; }
}
