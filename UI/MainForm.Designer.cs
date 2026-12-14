namespace SequenceTracker
{
    partial class MainForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            this.pnlSearchBar = new System.Windows.Forms.Panel();
            this.btnSearch = new System.Windows.Forms.Button();
            this.chkAutoRefresh = new System.Windows.Forms.CheckBox();
            this.lblEndDate = new System.Windows.Forms.Label();
            this.lblStartDate = new System.Windows.Forms.Label();
            this.dtpEndDate = new System.Windows.Forms.DateTimePicker();
            this.dtpStartDate = new System.Windows.Forms.DateTimePicker();
            this.pnlTitle = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.tabMain = new System.Windows.Forms.TabControl();
            this.tbpDailySequence = new System.Windows.Forms.TabPage();
            this.dgvDailySequence = new System.Windows.Forms.DataGridView();
            this.tbpHourlySequence = new System.Windows.Forms.TabPage();
            this.dgvHourlySequence = new System.Windows.Forms.DataGridView();
            this.pnlSearchBar.SuspendLayout();
            this.pnlTitle.SuspendLayout();
            this.tabMain.SuspendLayout();
            this.tbpDailySequence.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDailySequence)).BeginInit();
            this.tbpHourlySequence.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvHourlySequence)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlSearchBar
            // 
            this.pnlSearchBar.BackColor = System.Drawing.SystemColors.ControlLight;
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
            this.pnlSearchBar.Size = new System.Drawing.Size(1074, 121);
            this.pnlSearchBar.TabIndex = 0;
            // 
            // btnSearch
            // 
            this.btnSearch.Font = new System.Drawing.Font("굴림", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btnSearch.Location = new System.Drawing.Point(899, 51);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(133, 50);
            this.btnSearch.TabIndex = 6;
            this.btnSearch.Text = "Search";
            this.btnSearch.UseVisualStyleBackColor = true;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            // 
            // chkAutoRefresh
            // 
            this.chkAutoRefresh.AutoSize = true;
            this.chkAutoRefresh.Font = new System.Drawing.Font("굴림", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.chkAutoRefresh.Location = new System.Drawing.Point(746, 69);
            this.chkAutoRefresh.Name = "chkAutoRefresh";
            this.chkAutoRefresh.Size = new System.Drawing.Size(108, 16);
            this.chkAutoRefresh.TabIndex = 5;
            this.chkAutoRefresh.Text = "Auto Refresh";
            this.chkAutoRefresh.UseVisualStyleBackColor = true;
            // 
            // lblEndDate
            // 
            this.lblEndDate.AutoSize = true;
            this.lblEndDate.Font = new System.Drawing.Font("굴림", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lblEndDate.Location = new System.Drawing.Point(396, 69);
            this.lblEndDate.Name = "lblEndDate";
            this.lblEndDate.Size = new System.Drawing.Size(64, 12);
            this.lblEndDate.TabIndex = 4;
            this.lblEndDate.Text = "End Date";
            // 
            // lblStartDate
            // 
            this.lblStartDate.AutoSize = true;
            this.lblStartDate.Font = new System.Drawing.Font("굴림", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lblStartDate.Location = new System.Drawing.Point(62, 69);
            this.lblStartDate.Name = "lblStartDate";
            this.lblStartDate.Size = new System.Drawing.Size(69, 12);
            this.lblStartDate.TabIndex = 3;
            this.lblStartDate.Text = "Start Date";
            // 
            // dtpEndDate
            // 
            this.dtpEndDate.Location = new System.Drawing.Point(486, 63);
            this.dtpEndDate.Name = "dtpEndDate";
            this.dtpEndDate.Size = new System.Drawing.Size(200, 21);
            this.dtpEndDate.TabIndex = 2;
            // 
            // dtpStartDate
            // 
            this.dtpStartDate.Location = new System.Drawing.Point(149, 63);
            this.dtpStartDate.Name = "dtpStartDate";
            this.dtpStartDate.Size = new System.Drawing.Size(200, 21);
            this.dtpStartDate.TabIndex = 1;
            // 
            // pnlTitle
            // 
            this.pnlTitle.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.pnlTitle.Controls.Add(this.lblTitle);
            this.pnlTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTitle.Location = new System.Drawing.Point(0, 0);
            this.pnlTitle.Name = "pnlTitle";
            this.pnlTitle.Size = new System.Drawing.Size(1074, 32);
            this.pnlTitle.TabIndex = 0;
            // 
            // lblTitle
            // 
            this.lblTitle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(69)))), ((int)(((byte)(123)))), ((int)(((byte)(157)))));
            this.lblTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTitle.Font = new System.Drawing.Font("굴림", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(0, 0);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(1074, 32);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Search Filter";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // tabMain
            // 
            this.tabMain.Controls.Add(this.tbpDailySequence);
            this.tabMain.Controls.Add(this.tbpHourlySequence);
            this.tabMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabMain.Location = new System.Drawing.Point(0, 121);
            this.tabMain.Name = "tabMain";
            this.tabMain.SelectedIndex = 0;
            this.tabMain.Size = new System.Drawing.Size(1074, 650);
            this.tabMain.TabIndex = 1;
            // 
            // tbpDailySequence
            // 
            this.tbpDailySequence.Controls.Add(this.dgvDailySequence);
            this.tbpDailySequence.Font = new System.Drawing.Font("굴림", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.tbpDailySequence.Location = new System.Drawing.Point(4, 22);
            this.tbpDailySequence.Name = "tbpDailySequence";
            this.tbpDailySequence.Padding = new System.Windows.Forms.Padding(3);
            this.tbpDailySequence.Size = new System.Drawing.Size(1066, 624);
            this.tbpDailySequence.TabIndex = 0;
            this.tbpDailySequence.Text = "DailySequence";
            this.tbpDailySequence.UseVisualStyleBackColor = true;
            // 
            // dgvDailySequence
            // 
            this.dgvDailySequence.AllowUserToAddRows = false;
            this.dgvDailySequence.AllowUserToDeleteRows = false;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.Beige;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("굴림", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvDailySequence.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvDailySequence.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvDailySequence.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvDailySequence.Location = new System.Drawing.Point(3, 3);
            this.dgvDailySequence.Name = "dgvDailySequence";
            this.dgvDailySequence.ReadOnly = true;
            this.dgvDailySequence.RowTemplate.Height = 23;
            this.dgvDailySequence.Size = new System.Drawing.Size(1060, 618);
            this.dgvDailySequence.TabIndex = 0;
            // 
            // tbpHourlySequence
            // 
            this.tbpHourlySequence.Controls.Add(this.dgvHourlySequence);
            this.tbpHourlySequence.Location = new System.Drawing.Point(4, 22);
            this.tbpHourlySequence.Name = "tbpHourlySequence";
            this.tbpHourlySequence.Padding = new System.Windows.Forms.Padding(3);
            this.tbpHourlySequence.Size = new System.Drawing.Size(1066, 624);
            this.tbpHourlySequence.TabIndex = 1;
            this.tbpHourlySequence.Text = "Hourly Sequence";
            this.tbpHourlySequence.UseVisualStyleBackColor = true;
            // 
            // dgvHourlySequence
            // 
            this.dgvHourlySequence.AllowUserToAddRows = false;
            this.dgvHourlySequence.AllowUserToDeleteRows = false;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.Beige;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("굴림", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvHourlySequence.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dgvHourlySequence.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvHourlySequence.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvHourlySequence.Location = new System.Drawing.Point(3, 3);
            this.dgvHourlySequence.Name = "dgvHourlySequence";
            this.dgvHourlySequence.ReadOnly = true;
            this.dgvHourlySequence.RowTemplate.Height = 23;
            this.dgvHourlySequence.Size = new System.Drawing.Size(1060, 618);
            this.dgvHourlySequence.TabIndex = 0;
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1074, 771);
            this.Controls.Add(this.tabMain);
            this.Controls.Add(this.pnlSearchBar);
            this.Name = "MainForm";
            this.Text = "MainForm";
            this.pnlSearchBar.ResumeLayout(false);
            this.pnlSearchBar.PerformLayout();
            this.pnlTitle.ResumeLayout(false);
            this.tabMain.ResumeLayout(false);
            this.tbpDailySequence.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvDailySequence)).EndInit();
            this.tbpHourlySequence.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvHourlySequence)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlSearchBar;
        private System.Windows.Forms.TabControl tabMain;
        private System.Windows.Forms.TabPage tbpDailySequence;
        private System.Windows.Forms.TabPage tbpHourlySequence;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.CheckBox chkAutoRefresh;
        private System.Windows.Forms.Label lblEndDate;
        private System.Windows.Forms.Label lblStartDate;
        private System.Windows.Forms.DateTimePicker dtpEndDate;
        private System.Windows.Forms.DateTimePicker dtpStartDate;
        private System.Windows.Forms.Panel pnlTitle;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.DataGridView dgvDailySequence;
        private System.Windows.Forms.DataGridView dgvHourlySequence;
    }
}