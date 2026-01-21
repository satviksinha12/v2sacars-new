using System;
using System.Windows;
using System.Windows.Input;
using V2S.Acars.Sim;
using V2S.Acars.Core.Models;

namespace V2S.Acars.App
{
    public partial class MainWindow : Window
    {
        private ISimProvider? _simProvider;

        public MainWindow()
        {
            InitializeComponent();
        }

        private void TitleBar_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            DragMove();
        }

        private void Close_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        private void Minimize_Click(object sender, RoutedEventArgs e)
        {
            WindowState = WindowState.Minimized;
        }

        private void Login_Click(object sender, RoutedEventArgs e)
        {
            // Connect to MSFS by default or let user choose
            // For now, let's auto-switch based on what's active
            _simProvider = new SimConnectService(); // or new XPlaneService();
            _simProvider.OnDataReceived += OnSimDataReceived;
            _simProvider.OnConnectionChanged += (connected) => {
                Dispatcher.Invoke(() => {
                    Title = connected ? "V2S ACARS | Connected" : "V2S ACARS | Disconnected";
                });
            };
            
            _simProvider.Connect(new System.Windows.Interop.WindowInteropHelper(this).Handle);

            MessageBox.Show("V2S Engine: Monitoring Simulator Telemetry (MSFS/X-Plane)...", "Operations Started", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void OnSimDataReceived(FlightData data)
        {
            // Update UI with live telemetry
            // This would update a Dashboard view in a full implementation
        }
    }
}
