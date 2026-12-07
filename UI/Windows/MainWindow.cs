using SequenceTracker;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SequenceTracker
{
    public partial class MainWindow : Form
    {
        private int _hourlySequenceProdDate;

        private static readonly MainWindow _Instance = new MainWindow();
        public static MainWindow Instance
        {
            get
            {
                return _Instance;
            }
        }

        public MainWindow()
        {
            InitializeComponent();
            Initialize();
        }

        //Initialization
        //---------------------------------------------
        
        internal void Initialize()
        {
            OracleManager.Instance.Initialize();

            InitializeControls();

            SubscribeEvents();

            DataManager.Instance.Initialize();
        }  

        internal void InitializeControls()
        {
            dtpStartDate.Value = DateTime.Now.AddMonths(-1);
            dtpStartDate.MinDate = DateTime.Now.AddYears(-1);
            dtpStartDate.MaxDate = DateTime.Now;

            dtpEndDate.Value = DateTime.Now;
            dtpEndDate.MinDate = DateTime.Now.AddYears(-1);
            dtpEndDate.MaxDate = DateTime.Now;

            chkAutoRefresh.Checked = false;
            chkAutoRefresh.CheckState = CheckState.Unchecked;

            dgvDailySequence.AutoGenerateColumns = true;
            dgvDailySequence.DataSource = DataManager.Instance._dailySequenceCount;
            dgvDailySequence.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.ColumnHeader;
            dgvDailySequence.RowHeaderMouseDoubleClick += DailySequenceRowHeaderDoubleClick;
        }
        internal void SubscribeEvents()
        {
            DataManager.Instance.Subscribe();
            this.Subscribe();
        }

        internal void Subscribe()
        {
            EventAggregator.Instance.Subscribe<DailySequenceUpdatedEvent>(OnDailySequenceUpdated);
            EventAggregator.Instance.Subscribe<HourlySequenceUpdatedEvent>(OnHourlySequenceUpdated);
            EventAggregator.Instance.Subscribe<AutoRefreshRequestedEvent>(OnAutoRefreshRequested);
        }

        #region Event Handlers

        private void BtnSearch_Click(object sender, EventArgs e)
        {
            Console.WriteLine("Search Btn Pressed");

            EventAggregator.Instance.Publish(new DailySequenceRequestedEvent(this.dtpStartDate.Value, this.dtpEndDate.Value));
        }

        private void DailySequenceRowHeaderDoubleClick(object sener, DataGridViewCellMouseEventArgs e)
        {
            DataRow row = DataManager.Instance._dailySequenceCount.Rows[e.RowIndex];
            int prodDate = Convert.ToInt32(row["PRODDATE"]);

            _hourlySequenceProdDate = prodDate;

            EventAggregator.Instance.Publish(new HourlySequenceRequestedEvent(prodDate));
        }

        private void OnDailySequenceUpdated(DailySequenceUpdatedEvent dailySequenceCountUpdatedEvent)
        {
            if (InvokeRequired)
            {
                BeginInvoke(new Action(() => OnDailySequenceUpdated(dailySequenceCountUpdatedEvent)));
                return;
            }

            dgvDailySequence.DataSource = DataManager.Instance._dailySequenceCount;

            if(dgvDailySequence.Columns["LINE1_TOTAL"] != null)
            {
                dgvDailySequence.Columns["LINE1_TOTAL"].DefaultCellStyle.BackColor = AppConstants.Colors["LINE_1_TOTAL"];
            }
            if (dgvDailySequence.Columns["LINE2_TOTAL"] != null)
            {
                dgvDailySequence.Columns["LINE2_TOTAL"].DefaultCellStyle.BackColor = AppConstants.Colors["LINE_2_TOTAL"];
            }
            if (dgvDailySequence.Columns["TOTAL"] != null)
            {
                dgvDailySequence.Columns["TOTAL"].DefaultCellStyle.BackColor = AppConstants.Colors["TOTAL"];
            }

            if (!DataManager.Instance._autoRefreshService.autoRefreshEnabled)
            {
                tabMain.SelectTab("tbpDailySequence");
            }
        }

        private void OnHourlySequenceUpdated(HourlySequenceUpdatedEvent hourlySequenceUpdatedEvent)
        {
            if (InvokeRequired)
            {
                BeginInvoke(new Action(() => OnHourlySequenceUpdated(hourlySequenceUpdatedEvent)));
                return;
            }

            dgvHourlySequence.DataSource = DataManager.Instance._hourlySequenceCount;

            if (dgvHourlySequence.Columns["LINE1_TOTAL"] != null)
            {
                dgvHourlySequence.Columns["LINE1_TOTAL"].DefaultCellStyle.BackColor = AppConstants.Colors["LINE_1_TOTAL"];
            }
            if (dgvHourlySequence.Columns["LINE2_TOTAL"] != null)
            {
                dgvHourlySequence.Columns["LINE2_TOTAL"].DefaultCellStyle.BackColor = AppConstants.Colors["LINE_2_TOTAL"];
            }
            if (dgvHourlySequence.Columns["TOTAL"] != null)
            {
                dgvHourlySequence.Columns["TOTAL"].DefaultCellStyle.BackColor = AppConstants.Colors["TOTAL"];
            }

            string tabPageName = $"Hourly Sequence - [{_hourlySequenceProdDate}]";
            tabMain.TabPages["tbpHourlySequence"].Text = tabPageName;

            if (!DataManager.Instance._autoRefreshService.autoRefreshEnabled)
            {
                tabMain.SelectTab("tbpHourlySequence");
            }

        }

        private void OnAutoRefreshRequested(AutoRefreshRequestedEvent autoRefreshRequestedEvent)
        {
            EventAggregator.Instance.Publish(new DailySequenceRequestedEvent(dtpStartDate.Value, DateTime.Now));
            EventAggregator.Instance.Publish(new HourlySequenceRequestedEvent(_hourlySequenceProdDate));
        }
        #endregion

        private void ChkAutoRefresh_CheckedChanged(object sender, EventArgs e)
        {
            dtpEndDate.Enabled = !chkAutoRefresh.Checked;
            DataManager.Instance._autoRefreshService.autoRefreshEnabled = chkAutoRefresh.Checked;
        }

        private void lblTitle_Click(object sender, EventArgs e)
        {

        }
    }
}
