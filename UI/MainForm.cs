using SequenceTracker.Core;
using SequenceTracker.Data;
using System;
using System.Diagnostics;
using System.Globalization;
using System.Reflection;
using System.Windows.Forms;

namespace SequenceTracker
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
            InitializeControls();
            SubscribeEvents();
        }

        #region Initialization
        private void InitializeControls()
        {
            dtpStartDate.Value = DateTime.Now.AddDays(-7);
            dtpStartDate.MinDate = DateTime.Now.AddYears(-1);
            dtpStartDate.MaxDate = DateTime.Now;

            dtpEndDate.Value = DateTime.Now;
            dtpEndDate.MinDate = DateTime.Now.AddYears(-1);
            dtpEndDate.MaxDate = DateTime.Now;

            //Set both DGV to double-buffer
            dgvDailySequence.GetType().GetProperty("DoubleBuffered", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic).SetValue(dgvDailySequence, true, null);
            dgvDailySequence.AutoGenerateColumns.Equals(true);
            dgvDailySequence.AutoResizeColumns(DataGridViewAutoSizeColumnsMode.ColumnHeader);
            dgvHourlySequence.GetType().GetProperty("DoubleBuffered", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic).SetValue(dgvHourlySequence, true, null);
            dgvHourlySequence.AutoGenerateColumns.Equals(true);
            dgvHourlySequence.AutoResizeColumns(DataGridViewAutoSizeColumnsMode.ColumnHeader);
        }
        private void SubscribeEvents()
        {
            DailySequenceRequested += Service.Instance.OnDailySequenceRequested;
            HourlySequenceRequested += Service.Instance.OnHourlySequenceRequested;
            Service.Instance.DailySequenceUpdated += OnDailySequenceUpdated;
            Service.Instance.HourlySequenceUpdated += OnHourlySequenceUpdated;
            dgvDailySequence.RowHeaderMouseDoubleClick += OnRowHeaderMouseDoubleClick;
            chkAutoRefresh.CheckStateChanged += OnChkAutoRefreshCheckStateChanged;
            Service.Instance._autoRefreshService.AutoRefreshInvoked += OnAutoRefreshInvoked;
        }
        #endregion

        #region Events
        internal event EventHandler<SearchEventArgs> DailySequenceRequested;
        internal event EventHandler<SearchEventArgs> HourlySequenceRequested;
        #endregion

        #region EventHandlers
        private void btnSearch_Click(object sender, EventArgs e)
        {
            DailySequenceRequested?.Invoke(this, new SearchEventArgs(dtpStartDate.Value, dtpEndDate.Value, false));
        }

        private void OnRowHeaderMouseDoubleClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            int prodDate;

            if (DateTime.TryParseExact(Service.Instance._dtDailySequence.Rows[e.RowIndex]["PRODDATE"].ToString().Substring(0,10), "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime date))
            {   
                prodDate = int.Parse(date.ToString("yyyyMMdd"));
                HourlySequenceRequested?.Invoke(this, new SearchEventArgs(prodDate, false));
                Debug.WriteLine($"{DateTime.Now} | MainForm.{MethodBase.GetCurrentMethod().Name} | Hourly Sequence Requested {prodDate}");
            }
            else
            {
                Debug.WriteLine($"{DateTime.Now} | MainForm.{MethodBase.GetCurrentMethod().Name} | Could not parse PRODDATE{Service.Instance._dtDailySequence.Rows[e.RowIndex]["PRODDATE"].ToString()}");
            }
        }

        internal void OnDailySequenceUpdated(object sender, SearchEventArgs e)
        {
            dgvDailySequence.DataSource = Service.Instance._dtDailySequence;

            if (!e._isAutoRefresh)
            {
                tabMain.SelectTab("tbpDailySequence");
                Debug.WriteLine($"{DateTime.Now} | MainForm.{MethodBase.GetCurrentMethod().Name} | DailySequenceUpdated - [StartDate: {e._startDate} | EndDate: {e._endDate}]");
            }
            else
                Debug.WriteLine($"{DateTime.Now} | MainForm.{MethodBase.GetCurrentMethod().Name} | DailySequenceAutoRefreshed - [StartDate: {e._startDate} | EndDate: {e._endDate}]");
        }
        internal void OnHourlySequenceUpdated(object sender, SearchEventArgs e)
        {
            dgvHourlySequence.DataSource = Service.Instance._dtHourlySequence;

            if (!e._isAutoRefresh)
            {
                tabMain.SelectTab("tbpHourlySequence");
                Debug.WriteLine($"{DateTime.Now} | MainForm.{MethodBase.GetCurrentMethod().Name} | HourlySequenceUpdated - [Date: {e._prodDate}]");
            }
            else
                Debug.WriteLine($"{DateTime.Now} | MainForm.{MethodBase.GetCurrentMethod().Name} | HourlySequenceAutoRefreshed - [Date: {e._prodDate}]");
        }
        internal void OnAutoRefreshInvoked(object sender, EventArgs e)
        {
            DailySequenceRequested?.Invoke(this, new SearchEventArgs(dtpStartDate.Value, DateTime.Now, true));
            
            if(Service.Instance._hourlyProdDate != null)
            {
                HourlySequenceRequested?.Invoke(this, new SearchEventArgs(Convert.ToInt32(Service.Instance._hourlyProdDate), true));
            }
        }
        internal void OnChkAutoRefreshCheckStateChanged(object sender, EventArgs e)
        {
            if (Service.Instance._autoRefreshService.AutoRefreshEnabled != chkAutoRefresh.Checked)
            {
                Service.Instance._autoRefreshService.AutoRefreshEnabled = chkAutoRefresh.Checked;
            }
        }
        #endregion
    }
}
