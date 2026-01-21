using System;
using System.Net;
using System.Net.Sockets;
using System.Threading;
using System.Threading.Tasks;
using V2S.Acars.Core.Models;

namespace V2S.Acars.Sim
{
    public class XPlaneService : ISimProvider
    {
        private UdpClient? _udpClient;
        private CancellationTokenSource? _cts;
        private bool _isConnected = false;

        public event Action<FlightData>? OnDataReceived;
        public event Action<bool>? OnConnectionChanged;

        public bool IsConnected => _isConnected;

        public void Connect(IntPtr handle)
        {
            if (_isConnected) return;

            try
            {
                _udpClient = new UdpClient(49000); // Standard X-Plane Data Input Port
                _cts = new CancellationTokenSource();
                
                _isConnected = true;
                OnConnectionChanged?.Invoke(true);

                Task.Run(() => ListenLoop(_cts.Token));
            }
            catch (Exception ex)
            {
                Console.WriteLine($"X-Plane Connection Error: {ex.Message}");
                OnConnectionChanged?.Invoke(false);
            }
        }

        public void Disconnect()
        {
            _cts?.Cancel();
            _udpClient?.Close();
            _isConnected = false;
            OnConnectionChanged?.Invoke(false);
        }

        private async Task ListenLoop(CancellationToken token)
        {
            while (!token.IsCancellationRequested)
            {
                try
                {
                    var result = await _udpClient!.ReceiveAsync();
                    ParsePacket(result.Buffer);
                }
                catch (ObjectDisposedException) { break; }
                catch (Exception e)
                {
                    Console.WriteLine($"UDP Receive Error: {e.Message}");
                }
            }
        }

        private void ParsePacket(byte[] data)
        {
            // Basic X-Plane DATA packet parsing
            // Header (5 bytes): "DATA" + 1 byte
            if (data.Length < 5 || System.Text.Encoding.ASCII.GetString(data, 0, 4) != "DATA") return;

            int offset = 5;
            var flightData = new FlightData();

            while (offset + 36 <= data.Length)
            {
                int index = BitConverter.ToInt32(data, offset);
                float[] values = new float[8];
                for (int i = 0; i < 8; i++)
                {
                    values[i] = BitConverter.ToSingle(data, offset + 4 + (i * 4));
                }

                switch (index)
                {
                    case 3: // Speeds
                        flightData.GroundSpeed = values[3]; // Ground Speed knots
                        break;
                    case 20: // Lat, Lon, Altitude
                        flightData.Latitude = values[0];
                        flightData.Longitude = values[1];
                        flightData.Altitude = values[2]; // feet MSL
                        break;
                    case 17: // Vertical Speed
                        flightData.VerticalSpeed = values[3]; // feet per minute
                        break;
                }
                offset += 36;
            }

            if (flightData.Altitude != 0) // Basic validation
            {
                OnDataReceived?.Invoke(flightData);
            }
        }
    }
}
