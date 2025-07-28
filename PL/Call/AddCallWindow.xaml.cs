using System;
using System.Windows;
using BO;

namespace PL.Call
{
    /// <summary>
    /// Interaction logic for AddCallWindow.xaml.
    /// Handles the creation and validation of a new call.
    /// </summary>
    public partial class AddCallWindow : Window
    {
        private readonly BlApi.IBl s_bl = BlApi.Factory.Get();

        /// <summary>
        /// Dependency property for the call being added.
        /// </summary>
        public BO.Call CurrentCall
        {
            get => (BO.Call)GetValue(CurrentCallProperty);
            set => SetValue(CurrentCallProperty, value);
        }

        /// <summary>
        /// DependencyProperty registration for CurrentCall.
        /// </summary>
        public static readonly DependencyProperty CurrentCallProperty =
            DependencyProperty.Register(nameof(CurrentCall), typeof(BO.Call), typeof(AddCallWindow), new PropertyMetadata(null));

        /// <summary>
        /// Initializes a new instance of the AddCallWindow class with default call values.
        /// </summary>
        public AddCallWindow()
        {
            InitializeComponent();
            CurrentCall = new BO.Call
            {
                CreationTime = DateTime.Now,
                Status = CallStatus.Open,
                CallType = CallType.Other,
                Address = string.Empty,
                Description = string.Empty,
                Latitude = 0,
                Longitude = 0,
                MaxFinishTime = null,
                Assignments = null
            };
            DataContext = this;
        }

        /// <summary>
        /// Handles the Add button click event, validates input, and adds the call.
        /// </summary>
        private void btnAdd_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(CurrentCall.Address))
            {
                MessageBox.Show("Address is required.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(CurrentCall.Description))
            {
                MessageBox.Show("Description is required.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (CurrentCall.Latitude < -90 || CurrentCall.Latitude > 90)
            {
                MessageBox.Show("Latitude must be between -90 and 90.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (CurrentCall.Longitude < -180 || CurrentCall.Longitude > 180)
            {
                MessageBox.Show("Longitude must be between -180 and 180.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (CurrentCall.MaxFinishTime != null)
            {
                if (CurrentCall.MaxFinishTime <= CurrentCall.CreationTime)
                {
                    MessageBox.Show("Max Finish Time must be after the creation time.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
            }

            try
            {
                s_bl.Call.AddCall(CurrentCall);
                MessageBox.Show("Call added successfully.", "Success", MessageBoxButton.OK, MessageBoxImage.Information);

                foreach (Window window in Application.Current.Windows)
                {
                    if (window is CallInListWindow callInListWindow)
                    {
                        callInListWindow.RefreshCalls();
                    }
                }

                Close();
            }
            catch (Exception ex)
            {
                string errorMessage = $"Error adding call: {ex.Message}";

                if (ex.InnerException != null)
                {
                    errorMessage += $"\nDetails: {ex.InnerException.Message}";
                }

                MessageBox.Show(errorMessage, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}