using BlApi;
using BO;
using PL.Call;
using PL.Volunteer;
using System;
using System.ComponentModel;
using System.Windows;
using System.Windows.Input;
using System.Windows.Threading;

namespace PL
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml.
    /// Main application window for managing calls and volunteers.
    /// </summary>
    public partial class MainWindow : Window
    {
        /// <summary>
        /// Business logic instance.
        /// </summary>
        static readonly IBl s_bl = Factory.Get();

        #region Dependency Properties

        /// <summary>
        /// Gets or sets the current time displayed in the UI.
        /// </summary>
        public DateTime CurrentTime
        {
            get { return (DateTime)GetValue(CurrentTimeProperty); }
            set { SetValue(CurrentTimeProperty, value); }
        }
        /// <summary>
        /// Dependency property for <see cref="CurrentTime"/>.
        /// </summary>
        public static readonly DependencyProperty CurrentTimeProperty =
            DependencyProperty.Register("CurrentTime", typeof(DateTime), typeof(MainWindow), new PropertyMetadata(default(DateTime)));

        /// <summary>
        /// Gets or sets the risk time span in minutes.
        /// </summary>
        public int RiskTimeSpan
        {
            get { return (int)GetValue(RiskTimeSpanProperty); }
            set { SetValue(RiskTimeSpanProperty, value); }
        }
        /// <summary>
        /// Dependency property for <see cref="RiskTimeSpan"/>.
        /// </summary>
        public static readonly DependencyProperty RiskTimeSpanProperty =
            DependencyProperty.Register("RiskTimeSpan", typeof(int), typeof(MainWindow), new PropertyMetadata(0));

        /// <summary>
        /// Gets or sets the simulator interval in seconds.
        /// </summary>
        public int Interval
        {
            get { return (int)GetValue(IntervalProperty); }
            set { SetValue(IntervalProperty, value); }
        }
        /// <summary>
        /// Dependency property for <see cref="Interval"/>.
        /// </summary>
        public static readonly DependencyProperty IntervalProperty =
            DependencyProperty.Register("Interval", typeof(int), typeof(MainWindow), new PropertyMetadata(1));

        /// <summary>
        /// Gets or sets a value indicating whether the simulator is running.
        /// </summary>
        public bool IsSimulatorRunning
        {
            get { return (bool)GetValue(IsSimulatorRunningProperty); }
            set { SetValue(IsSimulatorRunningProperty, value); }
        }
        /// <summary>
        /// Dependency property for <see cref="IsSimulatorRunning"/>.
        /// </summary>
        public static readonly DependencyProperty IsSimulatorRunningProperty =
            DependencyProperty.Register("IsSimulatorRunning", typeof(bool), typeof(MainWindow), new PropertyMetadata(false));

        // Call Counts

        /// <summary>
        /// Gets or sets the count of open calls.
        /// </summary>
        public int OpenCallsCount
        {
            get { return (int)GetValue(OpenCallsCountProperty); }
            set { SetValue(OpenCallsCountProperty, value); }
        }
        /// <summary>
        /// Dependency property for <see cref="OpenCallsCount"/>.
        /// </summary>
        public static readonly DependencyProperty OpenCallsCountProperty =
            DependencyProperty.Register("OpenCallsCount", typeof(int), typeof(MainWindow), new PropertyMetadata(0));

        /// <summary>
        /// Gets or sets the count of in-progress calls.
        /// </summary>
        public int InProgressCallsCount
        {
            get { return (int)GetValue(InProgressCallsCountProperty); }
            set { SetValue(InProgressCallsCountProperty, value); }
        }
        /// <summary>
        /// Dependency property for <see cref="InProgressCallsCount"/>.
        /// </summary>
        public static readonly DependencyProperty InProgressCallsCountProperty =
            DependencyProperty.Register("InProgressCallsCount", typeof(int), typeof(MainWindow), new PropertyMetadata(0));

        /// <summary>
        /// Gets or sets the count of closed calls.
        /// </summary>
        public int ClosedCallsCount
        {
            get { return (int)GetValue(ClosedCallsCountProperty); }
            set { SetValue(ClosedCallsCountProperty, value); }
        }
        /// <summary>
        /// Dependency property for <see cref="ClosedCallsCount"/>.
        /// </summary>
        public static readonly DependencyProperty ClosedCallsCountProperty =
            DependencyProperty.Register("ClosedCallsCount", typeof(int), typeof(MainWindow), new PropertyMetadata(0));

        /// <summary>
        /// Gets or sets the count of expired calls.
        /// </summary>
        public int ExpiredCallsCount
        {
            get { return (int)GetValue(ExpiredCallsCountProperty); }
            set { SetValue(ExpiredCallsCountProperty, value); }
        }
        /// <summary>
        /// Dependency property for <see cref="ExpiredCallsCount"/>.
        /// </summary>
        public static readonly DependencyProperty ExpiredCallsCountProperty =
            DependencyProperty.Register("ExpiredCallsCount", typeof(int), typeof(MainWindow), new PropertyMetadata(0));

        /// <summary>
        /// Gets or sets the count of open at-risk calls.
        /// </summary>
        public int OpenAtRiskCallsCount
        {
            get { return (int)GetValue(OpenAtRiskCallsCountProperty); }
            set { SetValue(OpenAtRiskCallsCountProperty, value); }
        }
        /// <summary>
        /// Dependency property for <see cref="OpenAtRiskCallsCount"/>.
        /// </summary>
        public static readonly DependencyProperty OpenAtRiskCallsCountProperty =
            DependencyProperty.Register("OpenAtRiskCallsCount", typeof(int), typeof(MainWindow), new PropertyMetadata(0));

        /// <summary>
        /// Gets or sets the count of in-progress at-risk calls.
        /// </summary>
        public int InProgressAtRiskCallsCount
        {
            get { return (int)GetValue(InProgressAtRiskCallsCountProperty); }
            set { SetValue(InProgressAtRiskCallsCountProperty, value); }
        }
        /// <summary>
        /// Dependency property for <see cref="InProgressAtRiskCallsCount"/>.
        /// </summary>
        public static readonly DependencyProperty InProgressAtRiskCallsCountProperty =
            DependencyProperty.Register("InProgressAtRiskCallsCount", typeof(int), typeof(MainWindow), new PropertyMetadata(0));
        #endregion

        /// <summary>
        /// Reference to the volunteer list window.
        /// </summary>
        private VolunteerListWindow? _volunteerListWindow;

        /// <summary>
        /// Reference to the call list window.
        /// </summary>
        private CallInListWindow? _callListWindow;

        /// <summary>
        /// Initializes a new instance of the <see cref="MainWindow"/> class.
        /// </summary>
        public MainWindow()
        {
            InitializeComponent();
            DataContext = this;

            InitializeState();
            RegisterObservers();
        }

        /// <summary>
        /// Handles the window closing event.
        /// Stops the simulator and unregisters observers.
        /// </summary>
        /// <param name="e">Cancel event arguments.</param>
        protected override void OnClosing(CancelEventArgs e)
        {
            if (IsSimulatorRunning)
            {
                s_bl.Admin.StopSimulator();
            }
            UnregisterObservers();
            base.OnClosing(e);
        }

        /// <summary>
        /// Initializes the state of the main window.
        /// </summary>
        private void InitializeState()
        {
            SetValue(CurrentTimeProperty, s_bl.Admin.GetCurrentTime());
            SetValue(RiskTimeSpanProperty, (int)s_bl.Admin.GetRiskTimeSpan().TotalMinutes);
            UpdateCallStatusCounts();
        }

        /// <summary>
        /// Registers observers for clock, config, and call list changes.
        /// </summary>
        private void RegisterObservers()
        {
            s_bl.Admin.AddClockObserver(ClockObserver);
            s_bl.Admin.AddConfigObserver(ConfigObserver);
            s_bl.Call.AddObserver(CallListObserver);
        }

        /// <summary>
        /// Unregisters observers for clock, config, and call list changes.
        /// </summary>
        private void UnregisterObservers()
        {
            s_bl.Admin.RemoveClockObserver(ClockObserver);
            s_bl.Admin.RemoveConfigObserver(ConfigObserver);
            s_bl.Call.RemoveObserver(CallListObserver);
        }

        #region Observers from BL

        /// <summary>
        /// Dispatcher operation for clock observer.
        /// </summary>
        private volatile DispatcherOperation? _observerOperation = null;

        /// <summary>
        /// Observer for clock changes.
        /// Updates the current time property.
        /// </summary>
        private void ClockObserver()
        {
            if (_observerOperation is null || _observerOperation.Status == DispatcherOperationStatus.Completed)
            {
                _observerOperation = Dispatcher.BeginInvoke(() => SetValue(CurrentTimeProperty, s_bl.Admin.GetCurrentTime()));
            }
        }

        /// <summary>
        /// Dispatcher operation for config observer.
        /// </summary>
        private volatile DispatcherOperation? _observerOperation1 = null;

        /// <summary>
        /// Observer for configuration changes.
        /// Updates the risk time span property.
        /// </summary>
        private void ConfigObserver()
        {
            if (_observerOperation1 is null || _observerOperation1.Status == DispatcherOperationStatus.Completed)
            {
                _observerOperation1 = Dispatcher.BeginInvoke(() => SetValue(RiskTimeSpanProperty, (int)s_bl.Admin.GetRiskTimeSpan().TotalMinutes));
            }
        }

        /// <summary>
        /// Dispatcher operation for call list observer.
        /// </summary>
        private volatile DispatcherOperation? _observerOperation2 = null;

        /// <summary>
        /// Observer for call list changes.
        /// Updates the call status counts.
        /// </summary>
        private void CallListObserver()
        {
            if (_observerOperation2 is null || _observerOperation2.Status == DispatcherOperationStatus.Completed)
            {
                _observerOperation2 = Dispatcher.BeginInvoke(UpdateCallStatusCounts);
            }
        }

        /// <summary>
        /// Dispatcher operation for simulation stopped handler.
        /// </summary>
        private volatile DispatcherOperation? _observerOperation3 = null;

        /// <summary>
        /// Handles the event when the simulation is stopped.
        /// Updates the UI and notifies the user.
        /// </summary>
        /// <param name="sender">Event sender.</param>
        /// <param name="e">Event arguments.</param>
        private void OnSimulationStoppedHandler(object? sender, EventArgs e)
        {
            if (_observerOperation3 is null || _observerOperation3.Status == DispatcherOperationStatus.Completed)
            {
                _observerOperation3 = Dispatcher.BeginInvoke(() =>
                {
                    IsSimulatorRunning = false;
                    MessageBox.Show("הסימולציה הופסקה.", "הודעת מערכת", MessageBoxButton.OK, MessageBoxImage.Information);
                });
            }
        }
        #endregion

        #region UI Event Handlers

        /// <summary>
        /// Advances the time by one minute.
        /// </summary>
        private void btnAddOneMinute_Click(object sender, RoutedEventArgs e) => s_bl.Admin.AdvanceTime(TimeUnit.Minute);

        /// <summary>
        /// Advances the time by one hour.
        /// </summary>
        private void btnAddOneHour_Click(object sender, RoutedEventArgs e) => s_bl.Admin.AdvanceTime(TimeUnit.Hour);

        /// <summary>
        /// Advances the time by one day.
        /// </summary>
        private void btnAddOneDay_Click(object sender, RoutedEventArgs e) => s_bl.Admin.AdvanceTime(TimeUnit.Day);

        /// <summary>
        /// Advances the time by one month.
        /// </summary>
        private void btnAddOneMonth_Click(object sender, RoutedEventArgs e) => s_bl.Admin.AdvanceTime(TimeUnit.Month);

        /// <summary>
        /// Advances the time by one year.
        /// </summary>
        private void btnAddOneYear_Click(object sender, RoutedEventArgs e) => s_bl.Admin.AdvanceTime(TimeUnit.Year);

        /// <summary>
        /// Starts or stops the simulator.
        /// </summary>
        private void SimulatorButton_Click(object sender, RoutedEventArgs e)
        {
            if (!IsSimulatorRunning)
            {
                s_bl.Admin.StartSimulator(Interval);
                IsSimulatorRunning = true;
            }
            else
            {
                s_bl.Admin.StopSimulator();
                IsSimulatorRunning = false;
            }
        }

        /// <summary>
        /// Updates the risk time span setting.
        /// </summary>
        private void btnUpdateRiskTimeSpan_Click(object sender, RoutedEventArgs e)
        {
            s_bl.Admin.SetRiskTimeSpan(TimeSpan.FromMinutes(RiskTimeSpan));
            MessageBox.Show("הערך עודכן בהצלחה ✅", "עדכון", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        /// <summary>
        /// Updates the treatment time setting.
        /// </summary>
        private void btnUpdateTreatmentTime_Click(object sender, RoutedEventArgs e)
        {
            s_bl.Admin.SetTreatmentTime(TimeSpan.FromMinutes(RiskTimeSpan));
            MessageBox.Show("הערך עודכן בהצלחה ✅", "עדכון", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        /// <summary>
        /// Opens the volunteer list window.
        /// </summary>
        private void BtnVolunteers_Click(object sender, RoutedEventArgs e)
        {
            if (_volunteerListWindow == null || !_volunteerListWindow.IsLoaded)
            {
                _volunteerListWindow = new VolunteerListWindow();
                _volunteerListWindow.Closed += (s, _) => _volunteerListWindow = null;
                _volunteerListWindow.Show();
            }
            else
            {
                _volunteerListWindow.Activate();
            }
        }

        /// <summary>
        /// Opens the call list window with no filter.
        /// </summary>
        private void BtnCalls_Click(object sender, RoutedEventArgs e) => OpenCallListWindow(null);

        /// <summary>
        /// Initializes the database after user confirmation.
        /// </summary>
        private void BtnInitializeDb_Click(object sender, RoutedEventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to initialize the database?", "Confirm Initialization", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                s_bl.Admin.StopSimulator();
                s_bl.Admin.InitializeDatabase();
                UpdateCallStatusCounts();

                MessageBox.Show("Database initialized successfully.");
            }
        }

        /// <summary>
        /// Resets the database after user confirmation.
        /// </summary>
        private void BtnResetDb_Click(object sender, RoutedEventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to reset the database?", "Confirm Reset", MessageBoxButton.YesNo, MessageBoxImage.Warning) == MessageBoxResult.Yes)
            {
                s_bl.Admin.ResetDatabase();
                UpdateCallStatusCounts();

                MessageBox.Show("Database reset successfully.");
            }
        }

        /// <summary>
        /// Opens the call list window filtered by open calls.
        /// </summary>
        private void BtnOpenCalls_Click(object sender, RoutedEventArgs e) => OpenCallListWindow(BO.CallStatus.Open);

        /// <summary>
        /// Opens the call list window filtered by in-progress calls.
        /// </summary>
        private void BtnInProgressCalls_Click(object sender, RoutedEventArgs e) => OpenCallListWindow(BO.CallStatus.InProgress);

        /// <summary>
        /// Opens the call list window filtered by closed calls.
        /// </summary>
        private void BtnClosedCalls_Click(object sender, RoutedEventArgs e) => OpenCallListWindow(BO.CallStatus.Closed);

        /// <summary>
        /// Opens the call list window filtered by expired calls.
        /// </summary>
        private void BtnExpiredCalls_Click(object sender, RoutedEventArgs e) => OpenCallListWindow(BO.CallStatus.Expired);

        /// <summary>
        /// Opens the call list window filtered by open at-risk calls.
        /// </summary>
        private void BtnOpenAtRiskCalls_Click(object sender, RoutedEventArgs e) => OpenCallListWindow(BO.CallStatus.OpenAtRisk);

        /// <summary>
        /// Opens the call list window filtered by in-progress at-risk calls.
        /// </summary>
        private void BtnInProgressAtRiskCalls_Click(object sender, RoutedEventArgs e) => OpenCallListWindow(BO.CallStatus.InProgressAtRisk);

        #endregion

        #region Helper Methods

        /// <summary>
        /// Updates the call status counts from the business logic.
        /// </summary>
        private void UpdateCallStatusCounts()
        {
            int[] statusCounts = s_bl.Call.GetCallStatusCounts();
            SetValue(OpenCallsCountProperty, statusCounts[(int)BO.CallStatus.Open]);
            SetValue(InProgressCallsCountProperty, statusCounts[(int)BO.CallStatus.InProgress]);
            SetValue(ClosedCallsCountProperty, statusCounts[(int)BO.CallStatus.Closed]);
            SetValue(ExpiredCallsCountProperty, statusCounts[(int)BO.CallStatus.Expired]);
            SetValue(OpenAtRiskCallsCountProperty, statusCounts[(int)BO.CallStatus.OpenAtRisk]);
            SetValue(InProgressAtRiskCallsCountProperty, statusCounts[(int)BO.CallStatus.InProgressAtRisk]);
        }

        /// <summary>
        /// Opens the call list window, optionally filtered by status.
        /// </summary>
        /// <param name="status">The call status to filter by, or null for all.</param>
        private void OpenCallListWindow(BO.CallStatus? status)
        {
            if (_callListWindow == null || !_callListWindow.IsLoaded)
            {
                _callListWindow = new CallInListWindow(status);
                _callListWindow.Closed += (s, _) => _callListWindow = null;
                _callListWindow.Show();
            }
            else
            {
                _callListWindow.Activate();
                _callListWindow.ApplyFilter(status);
            }
        }
        #endregion
    }
}