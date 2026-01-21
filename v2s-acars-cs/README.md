# V2S ACARS Client

A premium, native flight tracking application for the **Virtual2Skies Alliance**.

## Architecture
- **Client**: C# / .NET 6 (WPF) for native Windows performance and SimConnect integration.
- **Processing**: Java 17 for robust flight data validation and shared logic.

## Project Structure
- `V2S.Acars.sln`: Main Visual Studio solution.
- `src/V2S.Acars.App`: WPF Application (UI & SimConnect).
- `src/V2S.Acars.Core`: Shared C# logic and API client.
- `src/V2S.Acars.Sim`: SimConnect implementation services.
- `src/V2S.Acars.Core (Java)`: Java components for backend processing logic.

## Features
- **SmartCars Style UI**: Modern dark theme with high contrast and glassmorphism.
- **Native MSFS Connectivity**: High-frequency telemetry via SimConnect.
- **Real-time Sync**: Direct integration with the V2S Web Portal.

## How to Build
To build the ACARS client, you will need a Windows environment with:
1. Visual Studio 2022 (with .NET Desktop Development).
2. MSFS 2020 SDK (for SimConnect libraries).
3. Java JDK 17 for the core JAR components.

Open `V2S.Acars.sln` in Visual Studio to begin development.
