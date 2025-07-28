using BO;
using BlApi;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Threading;

namespace PL
{
    /// <summary>
    /// Interaction logic for CallWindow.xaml.
    /// Implements INotifyPropertyChanged for data binding.
    /// Handles real-time updates of call details and status.
    /// </summary>
    public partial class CallWindow : Window, INotifyPropertyChanged
    {
        private readonly IBl _bl = Factory.Get();

        private BO.Call _currentCall = new();
        /// <summary>
        /// The call currently displayed and edited in the window.
        /// </summary>
        public BO.Call CurrentCall
        {
            get => _currentCall;
            set
            {
                _currentCall = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(IsUpdateButtonEnabled));
                OnPropertyChanged(nameof(CurrentCall.Status));
                OnPropertyChanged(nameof(CurrentCall.Assignments));
            }
        }

        /// <summary>
        /// Determines if the update button should be enabled based on the call status.
        /// </summary>
        public bool IsUpdateButtonEnabled
        {
            get
            {
                if (CurrentCall == null) return false;
                return CurrentCall.Status != CallStatus.Closed && CurrentCall.Status != CallStatus.Expired;
            }
        }

        /// <summary>
        /// List of available call types for selection.
        /// </summary>
        public IEnumerable<CallType> CallTypes { get; } = Enum.GetValues(typeof(CallType)).Cast<CallType>();

        public event PropertyChangedEventHandler? PropertyChanged;

        /// <summary>
        /// Initializes the window with the call to update.
        /// </summary>
        /// <param name="callToUpdate">The call to display and edit.</param>
        public CallWindow(BO.Call callToUpdate)
        {
            InitializeComponent();
            CurrentCall = new BO.Call
            {
                Id = callToUpdate.Id,
                CallType = callToUpdate.CallType,
                Description = callToUpdate.Description,
                Address = callToUpdate.Address,
                Latitude = callToUpdate.Latitude,
                Longitude = callToUpdate.Longitude,
                CreationTime = callToUpdate.CreationTime,
                MaxFinishTime = callToUpdate.MaxFinishTime,
                Status = callToUpdate.Status,
                Assignments = callToUpdate.Assignments
            };
            DataContext = this;
        }

        /// <summary>
        /// Handles the update button click event and updates the call.
        /// </summary>
        private void UpdateButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(CurrentCall.Address))
                {
                    MessageBox.Show("כתובת היא שדה חובה.", "שגיאת קלט", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                _bl.Call.UpdateCall(CurrentCall);

                MessageBox.Show("הקריאה עודכנה בהצלחה!", "עדכון הושלם", MessageBoxButton.OK, MessageBoxImage.Information);

                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"אירעה שגיאה בעת עדכון הקריאה:\n{ex.Message}", "שגיאה", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Raises the PropertyChanged event for data binding.
        /// </summary>
        protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        /// <summary>
        /// Registers observers for clock and configuration changes when the window loads.
        /// </summary>
        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            _bl.Admin.AddClockObserver(ClockChanged);
            _bl.Admin.AddConfigObserver(ClockChanged);
        }

        /// <summary>
        /// Unregisters observers when the window is closed.
        /// </summary>
        private void Window_Closed(object sender, EventArgs e)
        {
            _bl.Admin.RemoveClockObserver(ClockChanged);
            _bl.Admin.RemoveConfigObserver(ClockChanged);
        }

        private volatile DispatcherOperation? _refreshOp = null;

        /// <summary>
        /// Refreshes the call details when the clock or configuration changes.
        /// </summary>
        private void ClockChanged()
        {
            if (_refreshOp is null || _refreshOp.Status == DispatcherOperationStatus.Completed)
            {
                _refreshOp = Dispatcher.BeginInvoke(() =>
                {
                    CurrentCall = _bl.Call.GetCallDetails(CurrentCall.Id);
                });
            }
        }
    }
}