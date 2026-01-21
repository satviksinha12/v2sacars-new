package com.v2s.acars.core;

import com.v2s.acars.core.models.PirepDto;
import java.util.ArrayList;
import java.util.List;

/**
 * FlightRecorder (Java) - Handles the backend-side validation 
 * and processing of flight data received from the C# ACARS client.
 */
public class FlightRecorder {
    private List<PirepDto.FlightStats> telemetryLog;
    private PirepDto activePirep;

    public FlightRecorder() {
        this.telemetryLog = new ArrayList<>();
    }

    public void startNewFlight(String flightId, String username) {
        activePirep = new PirepDto();
        activePirep.setFlightId(flightId);
        activePirep.setUsername(username);
        activePirep.setStatus("Active");
        telemetryLog.clear();
    }

    public void recordDataPoint(PirepDto.FlightStats stats) {
        telemetryLog.add(stats);
        // Logic to update live progress in the database could go here
    }

    public void finalizeFlight(String finalLandingRate) {
        if (activePirep != null) {
            PirepDto.FlightStats finalStats = new PirepDto.FlightStats();
            finalStats.landingRate = finalLandingRate;
            // Aggregate logs, calculate fuel, flight time, etc.
            activePirep.setStats(finalStats);
            activePirep.setStatus("Completed");
        }
    }

    public PirepDto getActivePirep() {
        return activePirep;
    }
}
