using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace FruitStoreManagement
{
    public partial class SummaryForm : Form
    {
        // Chuỗi kết nối SQL
        private readonly string connectionString = "Server=LAPTOP-AJ15RKUT\\SQL;Database=FruitStoreDB;Trusted_Connection=True;";

        public SummaryForm()
        {
            InitializeComponent(); // Khởi tạo giao diện
            LoadSummaryData(); // Tải dữ liệu tóm tắt
        }

        // Tải dữ liệu tóm tắt
        private void LoadSummaryData()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    // Tổng số lượng sản phẩm trong kho
                    string inventoryQuery = "SELECT SUM(StockQuantity) FROM Products";
                    using (SqlCommand cmd = new SqlCommand(inventoryQuery, conn))
                    {
                        object result = cmd.ExecuteScalar();
                        lblStock.Text = $"Số lượng sản phẩm trong kho: {(result != DBNull.Value ? result : 0)}";
                    }

                    // Doanh thu ngày hôm nay
                    string revenueQuery = @"SELECT ISNULL(SUM(od.Quantity * od.UnitPrice), 0)
                                          FROM Orders o 
                                          JOIN OrderDetails od ON o.OrderID = od.OrderID
                                          WHERE CAST(o.OrderDate AS DATE) = CAST(GETDATE() AS DATE) 
                                          AND o.Status = N'Đã giao'";
                    using (SqlCommand cmd = new SqlCommand(revenueQuery, conn))
                    {
                        object result = cmd.ExecuteScalar();
                        decimal revenue = result != DBNull.Value ? Convert.ToDecimal(result) : 0m;
                        lblRevenue.Text = $"Doanh thu ngày: {revenue:N0} VNĐ";
                    }

                    // Số đơn hàng hôm nay
                    string ordersQuery = @"SELECT COUNT(DISTINCT o.OrderID)
                                          FROM Orders o
                                          WHERE CAST(o.OrderDate AS DATE) = CAST(GETDATE() AS DATE)
                                          AND o.Status = N'Đã giao'";
                    using (SqlCommand cmd = new SqlCommand(ordersQuery, conn))
                    {
                        object result = cmd.ExecuteScalar();
                        lblOrders.Text = $"Số đơn hàng hôm nay: {(result != DBNull.Value ? result : 0)}";
                    }

                    // Sản phẩm bán chạy nhất trong tháng này
                    string topProductsQuery = @"
                        SELECT TOP 5 p.Name, SUM(od.Quantity) AS TotalQuantity
                        FROM Orders o
                        JOIN OrderDetails od ON o.OrderID = od.OrderID
                        JOIN Products p ON od.ProductID = p.ProductID
                        WHERE YEAR(o.OrderDate) = YEAR(GETDATE())
                        AND MONTH(o.OrderDate) = MONTH(GETDATE())
                        AND o.Status = N'Đã giao'
                        GROUP BY p.Name
                        ORDER BY TotalQuantity DESC";
                    using (SqlCommand cmd = new SqlCommand(topProductsQuery, conn))
                    {
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            string topProducts = "Top 5 sản phẩm bán chạy (tháng này):\n";
                            if (!reader.HasRows)
                            {
                                topProducts += "Không có dữ liệu.";
                            }
                            else
                            {
                                int rank = 1;
                                while (reader.Read())
                                {
                                    topProducts += $"{rank}. {reader["Name"]} ({reader["TotalQuantity"]} sản phẩm)\n";
                                    rank++;
                                }
                            }
                            lblTopProducts.Text = topProducts;
                        }
                    }

                    // Sản phẩm sắp hết hạn sử dụng (trong 7 ngày từ hiện tại)
                    string expiringQuery = @"
                        SELECT COUNT(*) 
                        FROM Products 
                        WHERE ExpirationDate IS NOT NULL 
                        AND CAST(ExpirationDate AS DATE) >= CAST(GETDATE() AS DATE)
                        AND CAST(ExpirationDate AS DATE) <= CAST(DATEADD(DAY, 7, GETDATE()) AS DATE)";
                    using (SqlCommand cmd = new SqlCommand(expiringQuery, conn))
                    {
                        object result = cmd.ExecuteScalar();
                        lblExpiringProducts.Text = $"Sản phẩm sắp hết hạn (trong 7 ngày): {(result != DBNull.Value ? result : 0)}";
                    }

                    // Tải danh sách sản phẩm sắp hết hạn vào DataGridView
                    string expiringDetailsQuery = @"
                        SELECT ProductID, Name, StockQuantity, ExpirationDate
                        FROM Products 
                        WHERE ExpirationDate IS NOT NULL 
                        AND CAST(ExpirationDate AS DATE) >= CAST(GETDATE() AS DATE)
                        AND CAST(ExpirationDate AS DATE) <= CAST(DATEADD(DAY, 7, GETDATE()) AS DATE)
                        ORDER BY ExpirationDate";
                    using (SqlDataAdapter da = new SqlDataAdapter(expiringDetailsQuery, conn))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        dataGridViewExpiringProducts.DataSource = dt;
                        dataGridViewExpiringProducts.Columns["ProductID"].HeaderText = "Mã sản phẩm";
                        dataGridViewExpiringProducts.Columns["Name"].HeaderText = "Tên sản phẩm";
                        dataGridViewExpiringProducts.Columns["StockQuantity"].HeaderText = "Số lượng trong kho";
                        dataGridViewExpiringProducts.Columns["ExpirationDate"].HeaderText = "Hạn sử dụng";
                        dataGridViewExpiringProducts.Columns["ExpirationDate"].DefaultCellStyle.Format = "dd/MM/yyyy";
                    }

                    // Tải dữ liệu doanh thu theo tháng trong năm hiện tại vào biểu đồ
                    string chartQuery = @"
                        SELECT MONTH(o.OrderDate) AS Month, ISNULL(SUM(od.Quantity * od.UnitPrice), 0) AS TotalRevenue
                        FROM Orders o
                        JOIN OrderDetails od ON o.OrderID = od.OrderID
                        WHERE YEAR(o.OrderDate) = YEAR(GETDATE())
                        AND o.Status = N'Đã giao'
                        GROUP BY MONTH(o.OrderDate)
                        ORDER BY Month";
                    using (SqlDataAdapter da = new SqlDataAdapter(chartQuery, conn))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        chartRevenue.Series.Clear();
                        chartRevenue.Series.Add("Doanh thu");
                        chartRevenue.Series["Doanh thu"].ChartType = SeriesChartType.Column;
                        chartRevenue.Series["Doanh thu"].Color = System.Drawing.Color.DarkOrange;
                        chartRevenue.ChartAreas[0].AxisX.Title = "Tháng";
                        chartRevenue.ChartAreas[0].AxisY.Title = "Doanh thu (VNĐ)";
                        chartRevenue.ChartAreas[0].AxisY.LabelStyle.Format = "N0";

                        // Đảm bảo hiển thị tất cả các tháng trong năm, kể cả những tháng không có doanh thu
                        int currentMonth = DateTime.Today.Month;
                        for (int month = 1; month <= currentMonth; month++)
                        {
                            decimal revenue = 0;
                            DataRow[] rows = dt.Select($"Month = {month}");
                            if (rows.Length > 0)
                            {
                                revenue = Convert.ToDecimal(rows[0]["TotalRevenue"]);
                            }
                            chartRevenue.Series["Doanh thu"].Points.AddXY($"Tháng {month}", revenue);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi tải dữ liệu tóm tắt: {ex.Message}\n{ex.StackTrace}", "Lỗi hệ thống", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Xử lý nút Làm mới
        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadSummaryData(); // Tải lại dữ liệu tóm tắt
            MessageBox.Show("Dữ liệu đã được làm mới.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // Xử lý sự kiện khi form tải
        private void SummaryForm_Load(object sender, EventArgs e)
        {
            LoadSummaryData(); // Tải dữ liệu tóm tắt khi form mở
        }
    }
}