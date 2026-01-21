using System;
using System.Runtime.InteropServices;
using Microsoft.FlightSimulator.SimConnect;

namespace V2S.Acars.Sim
{
    public class SimConnectService : ISimProvider
    {
        private SimConnect _simconnect = null;
        private const int WM_USER_SIMCONNECT = 0x0402;
        private bool _isConnected = false;

        public event Action<FlightData>? OnDataReceived;
        public event Action<bool>? OnConnectionChanged;

        public bool IsConnected => _isConnected;

        public enum DEFINITIONS
        {
            FlightData
        }

        public enum REQUESTS
        {
            FlightDataRequest
        }

        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Ansi, Pack = 1)]
        public struct SimData
        {
            public double Altitude;
            public double GroundSpeed;
            public double VerticalSpeed;
            public double Latitude;
            public double Longitude;
            public double Heading;
            public double FuelTotalQuantity;
        }

        public void Connect(IntPtr handle)
        {
            if (_isConnected) return;
            try
            {
                _simconnect = new SimConnect("V2S ACARS", handle, WM_USER_SIMCONNECT, null, 0);
                
                _simconnect.OnRecvOpen += (SimConnect sender, RECV_OPEN data) => {
                     _isConnected = true;
                     OnConnectionChanged?.Invoke(true);
                };
                _simconnect.OnRecvQuit += (SimConnect sender, RECV data) => {
                     _isConnected = false;
                     OnConnectionChanged?.Invoke(false);
                };
                
                _simconnect.AddToDataDefinition(DEFINITIONS.FlightData, "INDICATED ALTITUDE", "feet", SIMCONNECT_DATATYPE.FLOAT64, 0.0f, SimConnect.SIMCONNECT_UNUSED);
                _simconnect.AddToDataDefinition(DEFINITIONS.FlightData, "GROUND VELOCITY", "knots", SIMCONNECT_DATATYPE.FLOAT64, 0.0f, SimConnect.SIMCONNECT_UNUSED);
                _simconnect.AddToDataDefinition(DEFINITIONS.FlightData, "VERTICAL SPEED", "feet per minute", SIMCONNECT_DATATYPE.FLOAT64, 0.0f, SimConnect.SIMCONNECT_UNUSED);
                _simconnect.AddToDataDefinition(DEFINITIONS.FlightData, "PLANE LATITUDE", "degrees", SIMCONNECT_DATATYPE.FLOAT64, 0.0f, SimConnect.SIMCONNECT_UNUSED);
                _simconnect.AddToDataDefinition(DEFINITIONS.FlightData, "PLANE LONGITUDE", "degrees", SIMCONNECT_DATATYPE.FLOAT64, 0.0f, SimConnect.SIMCONNECT_UNUSED);
                _simconnect.RegisterDataDefineStruct<SimData>(DEFINITIONS.FlightData);

                _simconnect.OnRecvSimobjectDataBytype += (SimConnect sender, RECV_SIMOBJECT_DATA_BYTYPE data) =>
                {
                    if (data.dwRequestID == (uint)REQUESTS.FlightDataRequest)
                    {
                        SimData sd = (SimData)data.dwData[0];
                        OnDataReceived?.Invoke(new FlightData {
                            Altitude = sd.Altitude,
                            GroundSpeed = sd.GroundSpeed,
                            VerticalSpeed = sd.VerticalSpeed,
                            Latitude = sd.Latitude,
                            Longitude = sd.Longitude,
                            Heading = sd.Heading
                        });
                    }
                };

                // Request data periodically (e.g., every 1 second)
                _simconnect.RequestDataOnSimObjectType(REQUESTS.FlightDataRequest, DEFINITIONS.FlightData, 0, SIMCONNECT_SIMOBJECT_TYPE.USER);
            }
            catch (COMException ex)
            {
                OnConnectionChanged?.Invoke(false);
            }
        }

        public void Disconnect()
        {
            if (_simconnect != null)
            {
                _simconnect.Dispose();
                _simconnect = null;
                _isConnected = false;
                OnConnectionChanged?.Invoke(false);
            }
        }
    }
}
