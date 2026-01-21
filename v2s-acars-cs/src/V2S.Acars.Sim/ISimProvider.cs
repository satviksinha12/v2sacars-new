using V2S.Acars.Core.Models;
using System;

namespace V2S.Acars.Sim
{
    public interface ISimProvider
    {
        event Action<FlightData>? OnDataReceived;
        event Action<bool>? OnConnectionChanged;

        void Connect(IntPtr handle);
        void Disconnect();
        bool IsConnected { get; }
    }
}
