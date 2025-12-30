namespace FruitStoreManagement
{
    partial class ReportForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle7 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle8 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle9 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle10 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            this.dataGridViewRevenue = new System.Windows.Forms.DataGridView();
            this.dataGridViewProfit = new System.Windows.Forms.DataGridView();
            this.dataGridViewTopSelling = new System.Windows.Forms.DataGridView();
            this.dataGridViewStock = new System.Windows.Forms.DataGridView();
            this.dataGridViewExpiredStock = new System.Windows.Forms.DataGridView();
            this.chartRevenue = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.btnExport = new System.Windows.Forms.Button();
            this.btnExportCSV = new System.Windows.Forms.Button();
            this.comboBoxTimeType = new System.Windows.Forms.ComboBox();
            this.lblTitle = new System.Windows.Forms.Label();
            this.dateTimePickerDate = new System.Windows.Forms.DateTimePicker();
            this.lblDateFilter = new System.Windows.Forms.Label();
            this.btnGenerateReport = new System.Windows.Forms.Button();
            this.lblRevenue = new System.Windows.Forms.Label();
            this.lblProfit = new System.Windows.Forms.Label();
            this.lblTopSelling = new System.Windows.Forms.Label();
            this.lblStock = new System.Windows.Forms.Label();
            this.lblExpiredStock = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewRevenue)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewProfit)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewTopSelling)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewStock)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewExpiredStock)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartRevenue)).BeginInit();
            this.SuspendLayout();
            // 
            // dataGridViewRevenue
            // 
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.LightGreen;
            this.dataGridViewRevenue.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dataGridViewRevenue.BackgroundColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dataGridViewRevenue.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dataGridViewRevenue.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewRevenue.Location = new System.Drawing.Point(18, 93);
            this.dataGridViewRevenue.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.dataGridViewRevenue.Name = "dataGridViewRevenue";
            this.dataGridViewRevenue.RowHeadersWidth = 51;
            this.dataGridViewRevenue.Size = new System.Drawing.Size(495, 200);
            this.dataGridViewRevenue.TabIndex = 0;
            // 
            // dataGridViewProfit
            // 
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.LightGreen;
            this.dataGridViewProfit.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle3;
            this.dataGridViewProfit.BackgroundColor = System.Drawing.Color.White;
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle4.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle4.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle4.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle4.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dataGridViewProfit.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle4;
            this.dataGridViewProfit.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewProfit.Location = new System.Drawing.Point(519, 93);
            this.dataGridViewProfit.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.dataGridViewProfit.Name = "dataGridViewProfit";
            this.dataGridViewProfit.RowHeadersWidth = 51;
            this.dataGridViewProfit.Size = new System.Drawing.Size(495, 200);
            this.dataGridViewProfit.TabIndex = 1;
            // 
            // dataGridViewTopSelling
            // 
            dataGridViewCellStyle5.BackColor = System.Drawing.Color.LightGreen;
            this.dataGridViewTopSelling.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle5;
            this.dataGridViewTopSelling.BackgroundColor = System.Drawing.Color.White;
            dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle6.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle6.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle6.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle6.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle6.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle6.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dataGridViewTopSelling.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle6;
            this.dataGridViewTopSelling.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewTopSelling.Location = new System.Drawing.Point(18, 353);
            this.dataGridViewTopSelling.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.dataGridViewTopSelling.Name = "dataGridViewTopSelling";
            this.dataGridViewTopSelling.RowHeadersWidth = 51;
            this.dataGridViewTopSelling.Size = new System.Drawing.Size(495, 200);
            this.dataGridViewTopSelling.TabIndex = 2;
            // 
            // dataGridViewStock
            // 
            dataGridViewCellStyle7.BackColor = System.Drawing.Color.LightGreen;
            this.dataGridViewStock.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle7;
            this.dataGridViewStock.BackgroundColor = System.Drawing.Color.White;
            dataGridViewCellStyle8.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle8.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle8.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle8.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle8.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle8.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle8.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dataGridViewStock.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle8;
            this.dataGridViewStock.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewStock.Location = new System.Drawing.Point(519, 353);
            this.dataGridViewStock.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.dataGridViewStock.Name = "dataGridViewStock";
            this.dataGridViewStock.RowHeadersWidth = 51;
            this.dataGridViewStock.Size = new System.Drawing.Size(495, 200);
            this.dataGridViewStock.TabIndex = 3;
            // 
            // dataGridViewExpiredStock
            // 
            dataGridViewCellStyle9.BackColor = System.Drawing.Color.LightGreen;
            this.dataGridViewExpiredStock.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle9;
            this.dataGridViewExpiredStock.BackgroundColor = System.Drawing.Color.White;
            dataGridViewCellStyle10.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle10.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle10.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle10.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle10.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle10.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle10.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dataGridViewExpiredStock.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle10;
            this.dataGridViewExpiredStock.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewExpiredStock.Location = new System.Drawing.Point(1020, 353);
            this.dataGridViewExpiredStock.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.dataGridViewExpiredStock.Name = "dataGridViewExpiredStock";
            this.dataGridViewExpiredStock.RowHeadersWidth = 51;
            this.dataGridViewExpiredStock.Size = new System.Drawing.Size(495, 200);
            this.dataGridViewExpiredStock.TabIndex = 16;
            // 
            // chartRevenue
            // 
            chartArea1.Name = "ChartArea1";
            this.chartRevenue.ChartAreas.Add(chartArea1);
            legend1.Name = "Legend1";
            this.chartRevenue.Legends.Add(legend1);
            this.chartRevenue.Location = new System.Drawing.Point(1020, 93);
            this.chartRevenue.Name = "chartRevenue";
            this.chartRevenue.Size = new System.Drawing.Size(492, 200);
            this.chartRevenue.TabIndex = 4;
            this.chartRevenue.Text = "chartRevenue";
            this.chartRevenue.Click += new System.EventHandler(this.chartRevenue_Click);
            // 
            // btnExport
            // 
            this.btnExport.BackColor = System.Drawing.Color.Orange;
            this.btnExport.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnExport.ForeColor = System.Drawing.Color.White;
            this.btnExport.Location = new System.Drawing.Point(12, 606);
            this.btnExport.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnExport.Name = "btnExport";
            this.btnExport.Size = new System.Drawing.Size(107, 32);
            this.btnExport.TabIndex = 5;
            this.btnExport.Text = "Xuất báo cáo";
            this.btnExport.UseVisualStyleBackColor = false;
            this.btnExport.Click += new System.EventHandler(this.btnExport_Click);
            // 
            // btnExportCSV
            // 
            this.btnExportCSV.BackColor = System.Drawing.Color.Orange;
            this.btnExportCSV.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnExportCSV.ForeColor = System.Drawing.Color.White;
            this.btnExportCSV.Location = new System.Drawing.Point(127, 606);
            this.btnExportCSV.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnExportCSV.Name = "btnExportCSV";
            this.btnExportCSV.Size = new System.Drawing.Size(107, 32);
            this.btnExportCSV.TabIndex = 15;
            this.btnExportCSV.Text = "Xuất CSV";
            this.btnExportCSV.UseVisualStyleBackColor = false;
            this.btnExportCSV.Click += new System.EventHandler(this.btnExportCSV_Click);
            // 
            // comboBoxTimeType
            // 
            this.comboBoxTimeType.BackColor = System.Drawing.Color.PaleGreen;
            this.comboBoxTimeType.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.comboBoxTimeType.FormattingEnabled = true;
            this.comboBoxTimeType.Items.AddRange(new object[] {
            "Ngày",
            "Tháng",
            "Năm"});
            this.comboBoxTimeType.Location = new System.Drawing.Point(601, 606);
            this.comboBoxTimeType.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.comboBoxTimeType.Name = "comboBoxTimeType";
            this.comboBoxTimeType.Size = new System.Drawing.Size(178, 31);
            this.comboBoxTimeType.TabIndex = 6;
            this.comboBoxTimeType.SelectedIndexChanged += new System.EventHandler(this.comboBoxTimeType_SelectedIndexChanged);
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(127)))), ((int)(((byte)(127)))));
            this.lblTitle.Location = new System.Drawing.Point(18, 16);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(461, 41);
            this.lblTitle.TabIndex = 7;
            this.lblTitle.Text = "Báo cáo doanh thu và lợi nhuận";
            // 
            // dateTimePickerDate
            // 
            this.dateTimePickerDate.CustomFormat = "dd/MM/yyyy";
            this.dateTimePickerDate.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.dateTimePickerDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dateTimePickerDate.Location = new System.Drawing.Point(393, 608);
            this.dateTimePickerDate.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.dateTimePickerDate.Name = "dateTimePickerDate";
            this.dateTimePickerDate.Size = new System.Drawing.Size(178, 30);
            this.dateTimePickerDate.TabIndex = 8;
            // 
            // lblDateFilter
            // 
            this.lblDateFilter.AutoSize = true;
            this.lblDateFilter.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblDateFilter.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(139)))), ((int)(((byte)(34)))));
            this.lblDateFilter.Location = new System.Drawing.Point(389, 583);
            this.lblDateFilter.Name = "lblDateFilter";
            this.lblDateFilter.Size = new System.Drawing.Size(128, 23);
            this.lblDateFilter.TabIndex = 9;
            this.lblDateFilter.Text = "Chọn thời gian:";
            // 
            // btnGenerateReport
            // 
            this.btnGenerateReport.BackColor = System.Drawing.Color.LightBlue;
            this.btnGenerateReport.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnGenerateReport.ForeColor = System.Drawing.Color.White;
            this.btnGenerateReport.Location = new System.Drawing.Point(799, 604);
            this.btnGenerateReport.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnGenerateReport.Name = "btnGenerateReport";
            this.btnGenerateReport.Size = new System.Drawing.Size(107, 32);
            this.btnGenerateReport.TabIndex = 10;
            this.btnGenerateReport.Text = "Báo cáo";
            this.btnGenerateReport.UseVisualStyleBackColor = false;
            this.btnGenerateReport.Click += new System.EventHandler(this.btnGenerateReport_Click);
            // 
            // lblRevenue
            // 
            this.lblRevenue.AutoSize = true;
            this.lblRevenue.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblRevenue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(139)))), ((int)(((byte)(34)))));
            this.lblRevenue.Location = new System.Drawing.Point(13, 63);
            this.lblRevenue.Name = "lblRevenue";
            this.lblRevenue.Size = new System.Drawing.Size(190, 28);
            this.lblRevenue.TabIndex = 11;
            this.lblRevenue.Text = "Báo cáo doanh thu";
            // 
            // lblProfit
            // 
            this.lblProfit.AutoSize = true;
            this.lblProfit.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblProfit.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(139)))), ((int)(((byte)(34)))));
            this.lblProfit.Location = new System.Drawing.Point(514, 63);
            this.lblProfit.Name = "lblProfit";
            this.lblProfit.Size = new System.Drawing.Size(183, 28);
            this.lblProfit.TabIndex = 12;
            this.lblProfit.Text = "Báo cáo lợi nhuận";
            // 
            // lblTopSelling
            // 
            this.lblTopSelling.AutoSize = true;
            this.lblTopSelling.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblTopSelling.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(139)))), ((int)(((byte)(34)))));
            this.lblTopSelling.Location = new System.Drawing.Point(13, 323);
            this.lblTopSelling.Name = "lblTopSelling";
            this.lblTopSelling.Size = new System.Drawing.Size(196, 28);
            this.lblTopSelling.TabIndex = 13;
            this.lblTopSelling.Text = "Sản phẩm bán chạy";
            // 
            // lblStock
            // 
            this.lblStock.AutoSize = true;
            this.lblStock.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblStock.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(139)))), ((int)(((byte)(34)))));
            this.lblStock.Location = new System.Drawing.Point(514, 323);
            this.lblStock.Name = "lblStock";
            this.lblStock.Size = new System.Drawing.Size(184, 28);
            this.lblStock.TabIndex = 14;
            this.lblStock.Text = "Sản phẩm tồn kho";
            // 
            // lblExpiredStock
            // 
            this.lblExpiredStock.AutoSize = true;
            this.lblExpiredStock.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblExpiredStock.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(139)))), ((int)(((byte)(34)))));
            this.lblExpiredStock.Location = new System.Drawing.Point(1015, 323);
            this.lblExpiredStock.Name = "lblExpiredStock";
            this.lblExpiredStock.Size = new System.Drawing.Size(183, 28);
            this.lblExpiredStock.TabIndex = 17;
            this.lblExpiredStock.Text = "Sản phẩm hết hạn";
            // 
            // ReportForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.LightYellow;
            this.ClientSize = new System.Drawing.Size(1531, 966);
            this.Controls.Add(this.lblExpiredStock);
            this.Controls.Add(this.dataGridViewExpiredStock);
            this.Controls.Add(this.btnExportCSV);
            this.Controls.Add(this.lblStock);
            this.Controls.Add(this.lblTopSelling);
            this.Controls.Add(this.lblRevenue);
            this.Controls.Add(this.lblProfit);
            this.Controls.Add(this.btnGenerateReport);
            this.Controls.Add(this.lblDateFilter);
            this.Controls.Add(this.dateTimePickerDate);
            this.Controls.Add(this.comboBoxTimeType);
            this.Controls.Add(this.btnExport);
            this.Controls.Add(this.chartRevenue);
            this.Controls.Add(this.dataGridViewStock);
            this.Controls.Add(this.dataGridViewTopSelling);
            this.Controls.Add(this.dataGridViewProfit);
            this.Controls.Add(this.dataGridViewRevenue);
            this.Controls.Add(this.lblTitle);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "ReportForm";
            this.Text = "Báo cáo";
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewRevenue)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewProfit)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewTopSelling)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewStock)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewExpiredStock)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartRevenue)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private System.Windows.Forms.DataGridView dataGridViewRevenue;
        private System.Windows.Forms.DataGridView dataGridViewProfit;
        private System.Windows.Forms.DataGridView dataGridViewTopSelling;
        private System.Windows.Forms.DataGridView dataGridViewStock;
        private System.Windows.Forms.DataGridView dataGridViewExpiredStock;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartRevenue;
        private System.Windows.Forms.Button btnExport;
        private System.Windows.Forms.Button btnExportCSV;
        private System.Windows.Forms.ComboBox comboBoxTimeType;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.DateTimePicker dateTimePickerDate;
        private System.Windows.Forms.Label lblDateFilter;
        private System.Windows.Forms.Button btnGenerateReport;
        private System.Windows.Forms.Label lblRevenue;
        private System.Windows.Forms.Label lblProfit;
        private System.Windows.Forms.Label lblTopSelling;
        private System.Windows.Forms.Label lblStock;
        private System.Windows.Forms.Label lblExpiredStock;
    }
}