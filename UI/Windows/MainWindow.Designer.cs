namespace SequenceTracker
{
    partial class MainWindow
    {
        /// <summary>
        /// 필수 디자이너 변수입니다.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// 사용 중인 모든 리소스를 정리합니다.
        /// </summary>
        /// <param name="disposing">관리되는 리소스를 삭제해야 하면 true이고, 그렇지 않으면 false입니다.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }

            if (OracleManager.Instance.threadRunning)
            {
                OracleManager.Instance.threadRunning = false;
                OracleManager.Instance.Stop();
            }

            base.Dispose(disposing);
        }

        #region Windows Form 디자이너에서 생성한 코드

        /// <summary>
        /// 디자이너 지원에 필요한 메서드입니다. 
        /// 이 메서드의 내용을 코드 편집기로 수정하지 마세요.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.pnlSearchBar = new System.Windows.Forms.Panel();
            this.btnSearch = new System.Windows.Forms.Button();
            this.chkAutoRefresh = new System.Windows.Forms.CheckBox();
            this.lblEndDate = new System.Windows.Forms.Label();
            this.lblStartDate = new System.Windows.Forms.Label();
            this.dtpEndDate = new System.Windows.Forms.DateTimePicker();
            this.dtpStartDate = new System.Windows.Forms.DateTimePicker();
            this.tabMain = new System.Windows.Forms.TabControl();
            this.tbpDailySequence = new System.Windows.Forms.TabPage();
            this.dgvDailySequence = new SequenceTracker.DataGridView_DB();
            this.tbpHourlySequence = new System.Windows.Forms.TabPage();
            this.dgvHourlySequence = new SequenceTracker.DataGridView_DB();
            this.dataManagerBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.dataManagerBindingSource1 = new System.Windows.Forms.BindingSource(this.components);
            this.lblTitle = new System.Windows.Forms.Label();
            this.pnlTitle = new System.Windows.Forms.Panel();
            this.pnlSearchBar.SuspendLayout();
            this.tabMain.SuspendLayout();
            this.tbpDailySequence.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDailySequence)).BeginInit();
            this.tbpHourlySequence.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvHourlySequence)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataManagerBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataManagerBindingSource1)).BeginInit();
            this.pnlTitle.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlSearchBar
            // 
            this.pnlSearchBar.Controls.Add(this.btnSearch);
            this.pnlSearchBar.Controls.Add(this.chkAutoRefresh);
            this.pnlSearchBar.Controls.Add(this.lblEndDate);
            this.pnlSearchBar.Controls.Add(this.lblStartDate);
            this.pnlSearchBar.Controls.Add(this.dtpEndDate);
            this.pnlSearchBar.Controls.Add(this.dtpStartDate);
            this.pnlSearchBar.Controls.Add(this.pnlTitle);
            this.pnlSearchBar.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlSearchBar.Location = new System.Drawing.Point(0, 0);
            this.pnlSearchBar.Name = "pnlSearchBar";
            this.pnlSearchBar.Size = new System.Drawing.Size(901, 112);
            this.pnlSearchBar.TabIndex = 0;
            // 
            // btnSearch
            // 
            this.btnSearch.Location = new System.Drawing.Point(753, 49);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(124, 37);
            this.btnSearch.TabIndex = 4;
            this.btnSearch.Text = "Search";
            this.btnSearch.UseVisualStyleBackColor = true;
            this.btnSearch.Click += new System.EventHandler(this.BtnSearch_Click);
            // 
            // chkAutoRefresh
            // 
            this.chkAutoRefresh.AutoSize = true;
            this.chkAutoRefresh.Location = new System.Drawing.Point(622, 61);
            this.chkAutoRefresh.Name = "chkAutoRefresh";
            this.chkAutoRefresh.Size = new System.Drawing.Size(96, 16);
            this.chkAutoRefresh.TabIndex = 3;
            this.chkAutoRefresh.Text = "Auto Refresh";
            this.chkAutoRefresh.UseVisualStyleBackColor = true;
            this.chkAutoRefresh.CheckedChanged += new System.EventHandler(this.ChkAutoRefresh_CheckedChanged);
            // 
            // lblEndDate
            // 
            this.lblEndDate.AutoSize = true;
            this.lblEndDate.Location = new System.Drawing.Point(321, 61);
            this.lblEndDate.Name = "lblEndDate";
            this.lblEndDate.Size = new System.Drawing.Size(56, 12);
            this.lblEndDate.TabIndex = 2;
            this.lblEndDate.Text = "End Date";
            // 
            // lblStartDate
            // 
            this.lblStartDate.AutoSize = true;
            this.lblStartDate.Location = new System.Drawing.Point(28, 61);
            this.lblStartDate.Name = "lblStartDate";
            this.lblStartDate.Size = new System.Drawing.Size(59, 12);
            this.lblStartDate.TabIndex = 2;
            this.lblStartDate.Text = "Start Date";
            // 
            // dtpEndDate
            // 
            this.dtpEndDate.Location = new System.Drawing.Point(383, 56);
            this.dtpEndDate.Name = "dtpEndDate";
            this.dtpEndDate.Size = new System.Drawing.Size(200, 21);
            this.dtpEndDate.TabIndex = 1;
            // 
            // dtpStartDate
            // 
            this.dtpStartDate.Location = new System.Drawing.Point(93, 56);
            this.dtpStartDate.Name = "dtpStartDate";
            this.dtpStartDate.Size = new System.Drawing.Size(200, 21);
            this.dtpStartDate.TabIndex = 1;
            // 
            // tabMain
            // 
            this.tabMain.Controls.Add(this.tbpDailySequence);
            this.tabMain.Controls.Add(this.tbpHourlySequence);
            this.tabMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabMain.Location = new System.Drawing.Point(0, 112);
            this.tabMain.Name = "tabMain";
            this.tabMain.SelectedIndex = 0;
            this.tabMain.Size = new System.Drawing.Size(901, 509);
            this.tabMain.TabIndex = 1;
            // 
            // tbpDailySequence
            // 
            this.tbpDailySequence.Controls.Add(this.dgvDailySequence);
            this.tbpDailySequence.Location = new System.Drawing.Point(4, 22);
            this.tbpDailySequence.Name = "tbpDailySequence";
            this.tbpDailySequence.Padding = new System.Windows.Forms.Padding(3);
            this.tbpDailySequence.Size = new System.Drawing.Size(893, 483);
            this.tbpDailySequence.TabIndex = 0;
            this.tbpDailySequence.Text = "Daily Sequence";
            this.tbpDailySequence.UseVisualStyleBackColor = true;
            // 
            // dgvDailySequence
            // 
            this.dgvDailySequence.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvDailySequence.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvDailySequence.Location = new System.Drawing.Point(3, 3);
            this.dgvDailySequence.Name = "dgvDailySequence";
            this.dgvDailySequence.RowTemplate.Height = 23;
            this.dgvDailySequence.Size = new System.Drawing.Size(887, 477);
            this.dgvDailySequence.TabIndex = 0;
            // 
            // tbpHourlySequence
            // 
            this.tbpHourlySequence.Controls.Add(this.dgvHourlySequence);
            this.tbpHourlySequence.Location = new System.Drawing.Point(4, 22);
            this.tbpHourlySequence.Name = "tbpHourlySequence";
            this.tbpHourlySequence.Padding = new System.Windows.Forms.Padding(3);
            this.tbpHourlySequence.Size = new System.Drawing.Size(893, 483);
            this.tbpHourlySequence.TabIndex = 1;
            this.tbpHourlySequence.Text = "Hourly Sequence";
            this.tbpHourlySequence.UseVisualStyleBackColor = true;
            // 
            // dgvHourlySequence
            // 
            this.dgvHourlySequence.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvHourlySequence.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvHourlySequence.Location = new System.Drawing.Point(3, 3);
            this.dgvHourlySequence.Name = "dgvHourlySequence";
            this.dgvHourlySequence.RowTemplate.Height = 23;
            this.dgvHourlySequence.Size = new System.Drawing.Size(887, 477);
            this.dgvHourlySequence.TabIndex = 0;
            // 
            // dataManagerBindingSource
            // 
            this.dataManagerBindingSource.DataSource = typeof(SequenceTracker.DataManager);
            // 
            // dataManagerBindingSource1
            // 
            this.dataManagerBindingSource1.DataSource = typeof(SequenceTracker.DataManager);
            // 
            // lblTitle
            // 
            this.lblTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTitle.Font = new System.Drawing.Font("굴림", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lblTitle.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.lblTitle.Location = new System.Drawing.Point(0, 0);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(901, 30);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Sequence Tracker";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblTitle.UseWaitCursor = true;
            this.lblTitle.Click += new System.EventHandler(this.lblTitle_Click);
            // 
            // pnlTitle
            // 
            this.pnlTitle.BackColor = System.Drawing.SystemColors.MenuHighlight;
            this.pnlTitle.Controls.Add(this.lblTitle);
            this.pnlTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTitle.Location = new System.Drawing.Point(0, 0);
            this.pnlTitle.Name = "pnlTitle";
            this.pnlTitle.Size = new System.Drawing.Size(901, 30);
            this.pnlTitle.TabIndex = 0;
            // 
            // MainWindow
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(901, 621);
            this.Controls.Add(this.tabMain);
            this.Controls.Add(this.pnlSearchBar);
            this.Name = "MainWindow";
            this.Text = "Form1";
            this.pnlSearchBar.ResumeLayout(false);
            this.pnlSearchBar.PerformLayout();
            this.tabMain.ResumeLayout(false);
            this.tbpDailySequence.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvDailySequence)).EndInit();
            this.tbpHourlySequence.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvHourlySequence)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataManagerBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataManagerBindingSource1)).EndInit();
            this.pnlTitle.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlSearchBar;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.CheckBox chkAutoRefresh;
        private System.Windows.Forms.Label lblEndDate;
        private System.Windows.Forms.Label lblStartDate;
        private System.Windows.Forms.DateTimePicker dtpEndDate;
        private System.Windows.Forms.DateTimePicker dtpStartDate;
        private System.Windows.Forms.TabControl tabMain;
        private System.Windows.Forms.TabPage tbpDailySequence;
        private System.Windows.Forms.TabPage tbpHourlySequence;
        private DataGridView_DB dgvDailySequence;
        private DataGridView_DB dgvHourlySequence;
        private System.Windows.Forms.BindingSource dataManagerBindingSource;
        private System.Windows.Forms.BindingSource dataManagerBindingSource1;
        private System.Windows.Forms.Panel pnlTitle;
        private System.Windows.Forms.Label lblTitle;
    }
}

