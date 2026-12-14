using SequenceTracker.Core;
using System;
using System.Data;
using System.Diagnostics;
using System.Drawing;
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
            dgvDailySequence.EnableHeadersVisualStyles = false;
            dgvDailySequence.ColumnHeadersDefaultCellStyle.BackColor = ColorTranslator.FromHtml("#F5F5DC");

            dgvHourlySequence.GetType().GetProperty("DoubleBuffered", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic).SetValue(dgvHourlySequence, true, null);
            dgvHourlySequence.AutoGenerateColumns.Equals(true);
            dgvHourlySequence.AutoResizeColumns(DataGridViewAutoSizeColumnsMode.ColumnHeader);
            dgvHourlySequence.EnableHeadersVisualStyles = false;
            dgvHourlySequence.ColumnHeadersDefaultCellStyle.BackColor = ColorTranslator.FromHtml("#F5F5DC");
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
            dgvDailySequence.DataSourceChanged += OnDataSourceChanged;
            dgvHourlySequence.DataSourceChanged += OnDataSourceChanged;
            CarTypesRequested += Service.Instance.OnCartypesRequested;
        }
        #endregion

        #region Events
        internal event EventHandler<SearchEventArgs> DailySequenceRequested;
        internal event EventHandler<SearchEventArgs> HourlySequenceRequested;
        internal event EventHandler CarTypesRequested;
        #endregion

        #region EventHandlers
        private void btnSearch_Click(object sender, EventArgs e)
        {   
            CarTypesRequested?.Invoke(this, EventArgs.Empty);
            DailySequenceRequested?.Invoke(this, new SearchEventArgs(dtpStartDate.Value, dtpEndDate.Value, false));
        }

        private void OnRowHeaderMouseDoubleClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            int prodDate;

            if (DateTime.TryParseExact(Service.Instance._dtDailySequence.Rows[e.RowIndex]["PRODDATE"].ToString().Substring(0,10), "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime date))
            {   
                prodDate = int.Parse(date.ToString("yyyyMMdd"));
                CarTypesRequested?.Invoke(this, new EventArgs());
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
        internal void OnDataSourceChanged(object sender, EventArgs e)
        {
            if (!(sender.GetType() == typeof(DataGridView)))
            {   
                return;
            }

            DataGridView dgv = (DataGridView)sender;

            if (Service.Instance._dtCarTypes != null)
            {
                foreach (DataRow row in Service.Instance._dtCarTypes.Rows)
                {   
                    dgv.Columns["LINE" + row["JISLINE"] + "_CARTYPE" + row["CARTYPENO"]].HeaderText = row["LINECARTYPE"].ToString();

                    continue;
                }
            }

            foreach (DataGridViewColumn column in dgv.Columns)
            {   
                if (column.ValueType == typeof(System.Decimal))
                {
                    column.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                }

                if (column.HeaderText.Contains("TOTAL") && column.HeaderText.Contains("LINE"))
                {
                    column.DefaultCellStyle.BackColor = ColorTranslator.FromHtml("#e0ffe9");
                }
                else if (column.HeaderText.Contains("TOTAL"))
                {
                    column.DefaultCellStyle.BackColor = ColorTranslator.FromHtml("#9cd6ff");
                }
            }
        }
        #endregion
    }
}
