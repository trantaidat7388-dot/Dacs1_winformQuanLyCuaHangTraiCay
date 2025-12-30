namespace FruitStoreManagement
{
    partial class SummaryForm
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
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea2 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend2 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            this.lblSummaryTitle = new System.Windows.Forms.Label();
            this.lblStock = new System.Windows.Forms.Label();
            this.lblRevenue = new System.Windows.Forms.Label();
            this.lblOrders = new System.Windows.Forms.Label();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.pictureBoxSummary = new System.Windows.Forms.PictureBox();
            this.lblTopProducts = new System.Windows.Forms.Label();
            this.lblExpiringProducts = new System.Windows.Forms.Label();
            this.dataGridViewExpiringProducts = new System.Windows.Forms.DataGridView();
            this.chartRevenue = new System.Windows.Forms.DataVisualization.Charting.Chart();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxSummary)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewExpiringProducts)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartRevenue)).BeginInit();
            this.SuspendLayout();
            // 
            // lblSummaryTitle
            // 
            this.lblSummaryTitle.AutoSize = true;
            this.lblSummaryTitle.BackColor = System.Drawing.Color.FloralWhite;
            this.lblSummaryTitle.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblSummaryTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(127)))), ((int)(((byte)(127)))));
            this.lblSummaryTitle.Location = new System.Drawing.Point(30, 30);
            this.lblSummaryTitle.Name = "lblSummaryTitle";
            this.lblSummaryTitle.Size = new System.Drawing.Size(269, 41);
            this.lblSummaryTitle.TabIndex = 0;
            this.lblSummaryTitle.Text = "Thông tin tóm tắt";
            // 
            // lblStock
            // 
            this.lblStock.AutoSize = true;
            this.lblStock.BackColor = System.Drawing.Color.White;
            this.lblStock.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.lblStock.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.lblStock.Location = new System.Drawing.Point(30, 80);
            this.lblStock.Name = "lblStock";
            this.lblStock.Size = new System.Drawing.Size(293, 28);
            this.lblStock.TabIndex = 1;
            this.lblStock.Text = "Số lượng sản phẩm trong kho: 0";
            // 
            // lblRevenue
            // 
            this.lblRevenue.AutoSize = true;
            this.lblRevenue.BackColor = System.Drawing.Color.White;
            this.lblRevenue.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.lblRevenue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.lblRevenue.Location = new System.Drawing.Point(30, 120);
            this.lblRevenue.Name = "lblRevenue";
            this.lblRevenue.Size = new System.Drawing.Size(218, 28);
            this.lblRevenue.TabIndex = 2;
            this.lblRevenue.Text = "Doanh thu ngày: 0 VNĐ";
            // 
            // lblOrders
            // 
            this.lblOrders.AutoSize = true;
            this.lblOrders.BackColor = System.Drawing.Color.White;
            this.lblOrders.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.lblOrders.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.lblOrders.Location = new System.Drawing.Point(30, 160);
            this.lblOrders.Name = "lblOrders";
            this.lblOrders.Size = new System.Drawing.Size(225, 28);
            this.lblOrders.TabIndex = 3;
            this.lblOrders.Text = "Số đơn hàng hôm nay: 0";
            // 
            // btnRefresh
            // 
            this.btnRefresh.BackColor = System.Drawing.Color.DarkOrange;
            this.btnRefresh.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnRefresh.ForeColor = System.Drawing.Color.White;
            this.btnRefresh.Location = new System.Drawing.Point(23, 691);
            this.btnRefresh.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(107, 32);
            this.btnRefresh.TabIndex = 4;
            this.btnRefresh.Text = "Làm mới";
            this.btnRefresh.UseVisualStyleBackColor = false;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            // 
            // pictureBoxSummary
            // 
            this.pictureBoxSummary.BackColor = System.Drawing.Color.White;
            this.pictureBoxSummary.Image = global::CuaHang_TraiCay.Properties.Resources.summary_1752698627135_fotor_bg_remover_2025071734435;
            this.pictureBoxSummary.Location = new System.Drawing.Point(12, 12);
            this.pictureBoxSummary.Name = "pictureBoxSummary";
            this.pictureBoxSummary.Size = new System.Drawing.Size(1715, 726);
            this.pictureBoxSummary.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBoxSummary.TabIndex = 5;
            this.pictureBoxSummary.TabStop = false;
            // 
            // lblTopProducts
            // 
            this.lblTopProducts.BackColor = System.Drawing.Color.White;
            this.lblTopProducts.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.lblTopProducts.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.lblTopProducts.Location = new System.Drawing.Point(1207, 80);
            this.lblTopProducts.Name = "lblTopProducts";
            this.lblTopProducts.Size = new System.Drawing.Size(376, 100);
            this.lblTopProducts.TabIndex = 6;
            this.lblTopProducts.Text = "Top 5 sản phẩm bán chạy (tháng này):\nKhông có dữ liệu.";
            // 
            // lblExpiringProducts
            // 
            this.lblExpiringProducts.AutoSize = true;
            this.lblExpiringProducts.BackColor = System.Drawing.Color.White;
            this.lblExpiringProducts.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.lblExpiringProducts.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.lblExpiringProducts.Location = new System.Drawing.Point(32, 399);
            this.lblExpiringProducts.Name = "lblExpiringProducts";
            this.lblExpiringProducts.Size = new System.Drawing.Size(354, 28);
            this.lblExpiringProducts.TabIndex = 7;
            this.lblExpiringProducts.Text = "Sản phẩm sắp hết hạn (trong 7 ngày): 0";
            // 
            // dataGridViewExpiringProducts
            // 
            this.dataGridViewExpiringProducts.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewExpiringProducts.Location = new System.Drawing.Point(30, 430);
            this.dataGridViewExpiringProducts.Name = "dataGridViewExpiringProducts";
            this.dataGridViewExpiringProducts.RowHeadersWidth = 51;
            this.dataGridViewExpiringProducts.RowTemplate.Height = 24;
            this.dataGridViewExpiringProducts.Size = new System.Drawing.Size(400, 230);
            this.dataGridViewExpiringProducts.TabIndex = 8;
            // 
            // chartRevenue
            // 
            chartArea2.Name = "ChartArea1";
            this.chartRevenue.ChartAreas.Add(chartArea2);
            legend2.Name = "Legend1";
            this.chartRevenue.Legends.Add(legend2);
            this.chartRevenue.Location = new System.Drawing.Point(1212, 423);
            this.chartRevenue.Name = "chartRevenue";
            this.chartRevenue.Size = new System.Drawing.Size(515, 300);
            this.chartRevenue.TabIndex = 9;
            this.chartRevenue.Text = "Biểu đồ doanh thu tháng này";
            // 
            // SummaryForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.LightYellow;
            this.ClientSize = new System.Drawing.Size(1747, 750);
            this.Controls.Add(this.chartRevenue);
            this.Controls.Add(this.dataGridViewExpiringProducts);
            this.Controls.Add(this.lblExpiringProducts);
            this.Controls.Add(this.lblTopProducts);
            this.Controls.Add(this.btnRefresh);
            this.Controls.Add(this.lblOrders);
            this.Controls.Add(this.lblRevenue);
            this.Controls.Add(this.lblStock);
            this.Controls.Add(this.lblSummaryTitle);
            this.Controls.Add(this.pictureBoxSummary);
            this.Name = "SummaryForm";
            this.Text = "Tổng quan";
            this.Load += new System.EventHandler(this.SummaryForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxSummary)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewExpiringProducts)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartRevenue)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private System.Windows.Forms.Label lblSummaryTitle;
        private System.Windows.Forms.Label lblStock;
        private System.Windows.Forms.Label lblRevenue;
        private System.Windows.Forms.Label lblOrders;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.PictureBox pictureBoxSummary;
        private System.Windows.Forms.Label lblTopProducts;
        private System.Windows.Forms.Label lblExpiringProducts;
        private System.Windows.Forms.DataGridView dataGridViewExpiringProducts;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartRevenue;
    }
}