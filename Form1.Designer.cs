namespace BWSemesterProjectFinanceTracker {
    partial class Form1 {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing) {
            if (disposing && (components != null)) {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent() {
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.Title title1 = new System.Windows.Forms.DataVisualization.Charting.Title();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.monthCalandar = new System.Windows.Forms.MonthCalendar();
            this.lblType = new System.Windows.Forms.Label();
            this.lblCategory = new System.Windows.Forms.Label();
            this.lblDetails = new System.Windows.Forms.Label();
            this.lblTotal = new System.Windows.Forms.Label();
            this.lblDate = new System.Windows.Forms.Label();
            this.datePick = new System.Windows.Forms.DateTimePicker();
            this.cboType = new System.Windows.Forms.ComboBox();
            this.cboCategory = new System.Windows.Forms.ComboBox();
            this.txtDetails = new System.Windows.Forms.TextBox();
            this.txtTotal = new System.Windows.Forms.TextBox();
            this.gvTransactions = new System.Windows.Forms.DataGridView();
            this.lblMonthlySummary = new System.Windows.Forms.Label();
            this.lblMonthlyIncome = new System.Windows.Forms.Label();
            this.lblMonthlySpending = new System.Windows.Forms.Label();
            this.lblMonthlyBalance = new System.Windows.Forms.Label();
            this.lstCategorySpending = new System.Windows.Forms.ListBox();
            this.btnAdd = new System.Windows.Forms.Button();
            this.lblExtra = new System.Windows.Forms.Label();
            this.chartCategoryAnalysis = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.btnSwitchView = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            ((System.ComponentModel.ISupportInitialize)(this.gvTransactions)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartCategoryAnalysis)).BeginInit();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // monthCalandar
            // 
            this.monthCalandar.Location = new System.Drawing.Point(12, 9);
            this.monthCalandar.Name = "monthCalandar";
            this.monthCalandar.TabIndex = 0;
            this.monthCalandar.DateChanged += new System.Windows.Forms.DateRangeEventHandler(this.monthCalandar_DateChanged);
            // 
            // lblType
            // 
            this.lblType.AutoSize = true;
            this.lblType.Location = new System.Drawing.Point(374, 9);
            this.lblType.Name = "lblType";
            this.lblType.Size = new System.Drawing.Size(38, 17);
            this.lblType.TabIndex = 2;
            this.lblType.Text = "Type:";
            // 
            // lblCategory
            // 
            this.lblCategory.AutoSize = true;
            this.lblCategory.Location = new System.Drawing.Point(248, 57);
            this.lblCategory.Name = "lblCategory";
            this.lblCategory.Size = new System.Drawing.Size(64, 17);
            this.lblCategory.TabIndex = 3;
            this.lblCategory.Text = "Category:";
            // 
            // lblDetails
            // 
            this.lblDetails.AutoSize = true;
            this.lblDetails.Location = new System.Drawing.Point(374, 57);
            this.lblDetails.Name = "lblDetails";
            this.lblDetails.Size = new System.Drawing.Size(50, 17);
            this.lblDetails.TabIndex = 4;
            this.lblDetails.Text = "Details:";
            // 
            // lblTotal
            // 
            this.lblTotal.AutoSize = true;
            this.lblTotal.Location = new System.Drawing.Point(251, 105);
            this.lblTotal.Name = "lblTotal";
            this.lblTotal.Size = new System.Drawing.Size(39, 17);
            this.lblTotal.TabIndex = 5;
            this.lblTotal.Text = "Total:";
            // 
            // lblDate
            // 
            this.lblDate.AutoSize = true;
            this.lblDate.Location = new System.Drawing.Point(251, 9);
            this.lblDate.Name = "lblDate";
            this.lblDate.Size = new System.Drawing.Size(38, 17);
            this.lblDate.TabIndex = 6;
            this.lblDate.Text = "Date:";
            // 
            // datePick
            // 
            this.datePick.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.datePick.Location = new System.Drawing.Point(251, 29);
            this.datePick.Name = "datePick";
            this.datePick.Size = new System.Drawing.Size(120, 25);
            this.datePick.TabIndex = 7;
            // 
            // cboType
            // 
            this.cboType.FormattingEnabled = true;
            this.cboType.Location = new System.Drawing.Point(375, 29);
            this.cboType.Name = "cboType";
            this.cboType.Size = new System.Drawing.Size(120, 25);
            this.cboType.TabIndex = 8;
            // 
            // cboCategory
            // 
            this.cboCategory.FormattingEnabled = true;
            this.cboCategory.Location = new System.Drawing.Point(251, 77);
            this.cboCategory.Name = "cboCategory";
            this.cboCategory.Size = new System.Drawing.Size(120, 25);
            this.cboCategory.TabIndex = 9;
            // 
            // txtDetails
            // 
            this.txtDetails.Location = new System.Drawing.Point(377, 77);
            this.txtDetails.Name = "txtDetails";
            this.txtDetails.Size = new System.Drawing.Size(120, 25);
            this.txtDetails.TabIndex = 10;
            // 
            // txtTotal
            // 
            this.txtTotal.Location = new System.Drawing.Point(251, 125);
            this.txtTotal.Name = "txtTotal";
            this.txtTotal.Size = new System.Drawing.Size(119, 25);
            this.txtTotal.TabIndex = 11;
            // 
            // gvTransactions
            // 
            this.gvTransactions.AllowUserToAddRows = false;
            this.gvTransactions.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.gvTransactions.BackgroundColor = System.Drawing.SystemColors.ControlDark;
            this.gvTransactions.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.gvTransactions.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gvTransactions.Location = new System.Drawing.Point(251, 183);
            this.gvTransactions.Name = "gvTransactions";
            this.gvTransactions.ReadOnly = true;
            this.gvTransactions.Size = new System.Drawing.Size(464, 190);
            this.gvTransactions.TabIndex = 12;
            this.gvTransactions.KeyDown += new System.Windows.Forms.KeyEventHandler(this.gvTransactions_KeyDown);
            // 
            // lblMonthlySummary
            // 
            this.lblMonthlySummary.AutoSize = true;
            this.lblMonthlySummary.Location = new System.Drawing.Point(3, 0);
            this.lblMonthlySummary.Name = "lblMonthlySummary";
            this.lblMonthlySummary.Size = new System.Drawing.Size(170, 17);
            this.lblMonthlySummary.TabIndex = 13;
            this.lblMonthlySummary.Text = "Monthly Summary Statistics:";
            // 
            // lblMonthlyIncome
            // 
            this.lblMonthlyIncome.AutoSize = true;
            this.lblMonthlyIncome.Location = new System.Drawing.Point(3, 30);
            this.lblMonthlyIncome.Name = "lblMonthlyIncome";
            this.lblMonthlyIncome.Size = new System.Drawing.Size(120, 17);
            this.lblMonthlyIncome.TabIndex = 14;
            this.lblMonthlyIncome.Text = "Total Income: $0.00";
            // 
            // lblMonthlySpending
            // 
            this.lblMonthlySpending.AutoSize = true;
            this.lblMonthlySpending.Location = new System.Drawing.Point(3, 60);
            this.lblMonthlySpending.Name = "lblMonthlySpending";
            this.lblMonthlySpending.Size = new System.Drawing.Size(133, 17);
            this.lblMonthlySpending.TabIndex = 15;
            this.lblMonthlySpending.Text = "Total Spending: $0.00";
            // 
            // lblMonthlyBalance
            // 
            this.lblMonthlyBalance.AutoSize = true;
            this.lblMonthlyBalance.Location = new System.Drawing.Point(3, 90);
            this.lblMonthlyBalance.Name = "lblMonthlyBalance";
            this.lblMonthlyBalance.Size = new System.Drawing.Size(122, 17);
            this.lblMonthlyBalance.TabIndex = 16;
            this.lblMonthlyBalance.Text = "Total Balance: $0.00";
            // 
            // lstCategorySpending
            // 
            this.lstCategorySpending.FormattingEnabled = true;
            this.lstCategorySpending.ItemHeight = 17;
            this.lstCategorySpending.Location = new System.Drawing.Point(12, 183);
            this.lstCategorySpending.Name = "lstCategorySpending";
            this.lstCategorySpending.Size = new System.Drawing.Size(203, 157);
            this.lstCategorySpending.TabIndex = 18;
            // 
            // btnAdd
            // 
            this.btnAdd.Location = new System.Drawing.Point(375, 124);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(120, 25);
            this.btnAdd.TabIndex = 19;
            this.btnAdd.Text = "Add Transaction";
            this.btnAdd.UseVisualStyleBackColor = true;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // lblExtra
            // 
            this.lblExtra.AutoSize = true;
            this.lblExtra.Location = new System.Drawing.Point(12, 354);
            this.lblExtra.Name = "lblExtra";
            this.lblExtra.Size = new System.Drawing.Size(0, 17);
            this.lblExtra.TabIndex = 20;
            // 
            // chartCategoryAnalysis
            // 
            chartArea1.Name = "ChartArea1";
            this.chartCategoryAnalysis.ChartAreas.Add(chartArea1);
            legend1.Name = "Legend1";
            this.chartCategoryAnalysis.Legends.Add(legend1);
            this.chartCategoryAnalysis.Location = new System.Drawing.Point(12, 183);
            this.chartCategoryAnalysis.Name = "chartCategoryAnalysis";
            series1.ChartArea = "ChartArea1";
            series1.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Pie;
            series1.Label = "#PERCENT";
            series1.Legend = "Legend1";
            series1.LegendText = "#VALX";
            series1.Name = "Category Spending";
            this.chartCategoryAnalysis.Series.Add(series1);
            this.chartCategoryAnalysis.Size = new System.Drawing.Size(203, 157);
            this.chartCategoryAnalysis.TabIndex = 21;
            this.chartCategoryAnalysis.Text = "Category Analysis";
            title1.Name = "Category Analysis";
            this.chartCategoryAnalysis.Titles.Add(title1);
            // 
            // btnSwitchView
            // 
            this.btnSwitchView.Location = new System.Drawing.Point(56, 346);
            this.btnSwitchView.Name = "btnSwitchView";
            this.btnSwitchView.Size = new System.Drawing.Size(110, 27);
            this.btnSwitchView.TabIndex = 22;
            this.btnSwitchView.Text = "Toggle View";
            this.btnSwitchView.UseVisualStyleBackColor = true;
            this.btnSwitchView.Click += new System.EventHandler(this.btnPie_Click);
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.lblMonthlySummary);
            this.panel1.Controls.Add(this.lblMonthlyIncome);
            this.panel1.Controls.Add(this.lblMonthlySpending);
            this.panel1.Controls.Add(this.lblMonthlyBalance);
            this.panel1.Location = new System.Drawing.Point(503, 29);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(219, 121);
            this.panel1.TabIndex = 23;
            // 
            // Form1
            // 
            this.BackColor = System.Drawing.SystemColors.ControlDark;
            this.ClientSize = new System.Drawing.Size(734, 372);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.btnSwitchView);
            this.Controls.Add(this.chartCategoryAnalysis);
            this.Controls.Add(this.lblExtra);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.lstCategorySpending);
            this.Controls.Add(this.gvTransactions);
            this.Controls.Add(this.txtTotal);
            this.Controls.Add(this.txtDetails);
            this.Controls.Add(this.cboCategory);
            this.Controls.Add(this.cboType);
            this.Controls.Add(this.datePick);
            this.Controls.Add(this.lblDate);
            this.Controls.Add(this.lblTotal);
            this.Controls.Add(this.lblDetails);
            this.Controls.Add(this.lblCategory);
            this.Controls.Add(this.lblType);
            this.Controls.Add(this.monthCalandar);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "Form1";
            this.Text = "Monthly Finance Tracker";
            ((System.ComponentModel.ISupportInitialize)(this.gvTransactions)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartCategoryAnalysis)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MonthCalendar monthCalandar;
        private System.Windows.Forms.Label lblType;
        private System.Windows.Forms.Label lblCategory;
        private System.Windows.Forms.Label lblDetails;
        private System.Windows.Forms.Label lblTotal;
        private System.Windows.Forms.Label lblDate;
        private System.Windows.Forms.DateTimePicker datePick;
        private System.Windows.Forms.ComboBox cboType;
        private System.Windows.Forms.ComboBox cboCategory;
        private System.Windows.Forms.TextBox txtDetails;
        private System.Windows.Forms.TextBox txtTotal;
        private System.Windows.Forms.DataGridView gvTransactions;
        private System.Windows.Forms.Label lblMonthlySummary;
        private System.Windows.Forms.Label lblMonthlyIncome;
        private System.Windows.Forms.Label lblMonthlySpending;
        private System.Windows.Forms.Label lblMonthlyBalance;
        private System.Windows.Forms.ListBox lstCategorySpending;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Label lblExtra;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartCategoryAnalysis;
        private System.Windows.Forms.Button btnSwitchView;
        private System.Windows.Forms.Panel panel1;
    }
}

