using System;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace FruitStoreManagement
{
    public partial class ReportForm : Form
    {
        // Chuỗi kết nối đến cơ sở dữ liệu SQL Server
        private string connectionString = "Server=LAPTOP-AJ15RKUT\\SQL;Database=FruitStoreDB;Trusted_Connection=True;";

        // Hàm khởi tạo form báo cáo
        public ReportForm()
        {
            InitializeComponent(); // Khởi tạo các thành phần giao diện
            comboBoxTimeType.SelectedIndex = 0; // Mặc định chọn "Ngày" trong comboBox
            dateTimePickerDate.Value = DateTime.Now; // Đặt ngày hiện tại cho DateTimePicker
            InitializeChart(); // Khởi tạo biểu đồ doanh thu và lợi nhuận
        }

        // Khởi tạo biểu đồ doanh thu và lợi nhuận
        private void InitializeChart()
        {
            chartRevenue.Series.Clear(); // Xóa các series hiện có
            chartRevenue.Series.Add("Doanh thu"); // Thêm series cho doanh thu
            chartRevenue.Series.Add("Lợi nhuận"); // Thêm series cho lợi nhuận
            chartRevenue.Series["Doanh thu"].ChartType = SeriesChartType.Column; // Đặt kiểu biểu đồ cột cho doanh thu
            chartRevenue.Series["Lợi nhuận"].ChartType = SeriesChartType.Column; // Đặt kiểu biểu đồ cột cho lợi nhuận
            chartRevenue.Series["Doanh thu"].Color = System.Drawing.Color.Green; // Màu xanh lá cho doanh thu
            chartRevenue.Series["Lợi nhuận"].Color = System.Drawing.Color.Blue; // Màu xanh dương cho lợi nhuận
            chartRevenue.ChartAreas[0].AxisX.Title = "Thời gian"; // Tiêu đề trục X
            chartRevenue.ChartAreas[0].AxisY.Title = "VNĐ"; // Tiêu đề trục Y
            chartRevenue.ChartAreas[0].AxisY.LabelStyle.Format = "N0"; // Định dạng số nguyên cho trục Y
        }

        // Tải dữ liệu báo cáo (doanh thu, lợi nhuận, sản phẩm bán chạy, tồn kho, sản phẩm hết hạn)
        private void LoadReport()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open(); // Mở kết nối đến cơ sở dữ liệu
                    string timeType = comboBoxTimeType.SelectedItem?.ToString(); // Lấy kiểu thời gian (Ngày/Tháng/Năm)
                    DateTime selectedDate = dateTimePickerDate.Value.Date; // Lấy ngày được chọn

                    // Xây dựng điều kiện WHERE và GROUP BY cho truy vấn
                    string whereClause = " WHERE o.Status = N'Đã giao'"; // Chỉ lấy đơn hàng đã giao
                    string groupByClause = "";
                    string dateFormat = "";
                    switch (timeType)
                    {
                        case "Ngày":
                            whereClause += " AND o.OrderDate >= @SelectedDate AND o.OrderDate < @SelectedDatePlusOne"; // Lọc theo ngày
                            groupByClause = "CONVERT(NVARCHAR, o.OrderDate, 103)"; // Nhóm theo định dạng ngày
                            dateFormat = "dd/MM/yyyy"; // Định dạng hiển thị ngày
                            break;
                        case "Tháng":
                            whereClause += " AND YEAR(o.OrderDate) = @Year AND MONTH(o.OrderDate) = @Month"; // Lọc theo tháng
                            groupByClause = "CONVERT(NVARCHAR, MONTH(o.OrderDate)) + '/' + CONVERT(NVARCHAR, YEAR(o.OrderDate))"; // Nhóm theo tháng/năm
                            dateFormat = "MM/yyyy"; // Định dạng hiển thị tháng
                            break;
                        case "Năm":
                            whereClause += " AND YEAR(o.OrderDate) = @Year"; // Lọc theo năm
                            groupByClause = "CONVERT(NVARCHAR, YEAR(o.OrderDate))"; // Nhóm theo năm
                            dateFormat = "yyyy"; // Định dạng hiển thị năm
                            break;
                    }

                    // Truy vấn báo cáo doanh thu
                    string revenueQuery = $@"SELECT {groupByClause} AS TimePeriod, ISNULL(SUM(od.Quantity * od.UnitPrice), 0) AS TotalRevenue
                                            FROM Orders o 
                                            JOIN OrderDetails od ON o.OrderID = od.OrderID
                                            {whereClause}
                                            GROUP BY {groupByClause}";
                    using (SqlDataAdapter da = new SqlDataAdapter(revenueQuery, conn))
                    {
                        AddTimeParameters(da.SelectCommand, timeType, selectedDate); // Thêm tham số thời gian
                        DataTable dtRevenue = new DataTable(); // Tạo DataTable lưu dữ liệu doanh thu
                        da.Fill(dtRevenue); // Đổ dữ liệu vào DataTable
                        dataGridViewRevenue.DataSource = dtRevenue; // Gán dữ liệu cho DataGridView doanh thu
                        dataGridViewRevenue.Columns["TimePeriod"].HeaderText = "Thời gian"; // Đặt tiêu đề cột
                        dataGridViewRevenue.Columns["TotalRevenue"].HeaderText = "Tổng doanh thu (VNĐ)"; // Đặt tiêu đề cột
                        dataGridViewRevenue.Columns["TotalRevenue"].DefaultCellStyle.Format = "N0"; // Định dạng số nguyên
                    }

                    // Truy vấn báo cáo lợi nhuận
                    string profitQuery = $@"SELECT {groupByClause} AS TimePeriod, 
                                            ISNULL(SUM(od.Quantity * od.UnitPrice), 0) AS TotalRevenue,
                                            ISNULL(SUM(od.Quantity * p.PurchasePrice), 0) AS TotalPurchaseCost,
                                            ISNULL(SUM(od.Quantity * (od.UnitPrice - p.PurchasePrice)), 0) AS TotalProfit
                                            FROM Orders o 
                                            JOIN OrderDetails od ON o.OrderID = od.OrderID
                                            JOIN Products p ON od.ProductID = p.ProductID
                                            {whereClause}
                                            GROUP BY {groupByClause}";
                    using (SqlDataAdapter da = new SqlDataAdapter(profitQuery, conn))
                    {
                        AddTimeParameters(da.SelectCommand, timeType, selectedDate); // Thêm tham số thời gian
                        DataTable dtProfit = new DataTable(); // Tạo DataTable lưu dữ liệu lợi nhuận
                        da.Fill(dtProfit); // Đổ dữ liệu vào DataTable
                        dataGridViewProfit.DataSource = dtProfit; // Gán dữ liệu cho DataGridView lợi nhuận
                        dataGridViewProfit.Columns["TimePeriod"].HeaderText = "Thời gian"; // Đặt tiêu đề cột
                        dataGridViewProfit.Columns["TotalRevenue"].HeaderText = "Tổng doanh thu (VNĐ)"; // Đặt tiêu đề cột
                        dataGridViewProfit.Columns["TotalPurchaseCost"].HeaderText = "Tổng giá nhập (VNĐ)"; // Đặt tiêu đề cột
                        dataGridViewProfit.Columns["TotalProfit"].HeaderText = "Lợi nhuận (VNĐ)"; // Đặt tiêu đề cột
                        dataGridViewProfit.Columns["TotalRevenue"].DefaultCellStyle.Format = "N0"; // Định dạng số nguyên
                        dataGridViewProfit.Columns["TotalPurchaseCost"].DefaultCellStyle.Format = "N0"; // Định dạng số nguyên
                        dataGridViewProfit.Columns["TotalProfit"].DefaultCellStyle.Format = "N0"; // Định dạng số nguyên

                        // Cập nhật dữ liệu cho biểu đồ
                        chartRevenue.Series["Doanh thu"].Points.Clear(); // Xóa điểm dữ liệu cũ
                        chartRevenue.Series["Lợi nhuận"].Points.Clear(); // Xóa điểm dữ liệu cũ
                        foreach (DataRow row in dtProfit.Rows)
                        {
                            chartRevenue.Series["Doanh thu"].Points.AddXY(row["TimePeriod"], row["TotalRevenue"]); // Thêm điểm doanh thu
                            chartRevenue.Series["Lợi nhuận"].Points.AddXY(row["TimePeriod"], row["TotalProfit"]); // Thêm điểm lợi nhuận
                        }
                    }

                    // Truy vấn báo cáo sản phẩm bán chạy (top 5)
                    string topSellingQuery = $@"SELECT TOP 5 p.ProductID, p.Name, c.CategoryName, ISNULL(SUM(od.Quantity), 0) AS TotalQuantitySold
                                               FROM Orders o 
                                               JOIN OrderDetails od ON o.OrderID = od.OrderID
                                               JOIN Products p ON od.ProductID = p.ProductID
                                               JOIN Categories c ON p.CategoryID = c.CategoryID
                                               {whereClause}
                                               GROUP BY p.ProductID, p.Name, c.CategoryName
                                               ORDER BY TotalQuantitySold DESC";
                    using (SqlDataAdapter da = new SqlDataAdapter(topSellingQuery, conn))
                    {
                        AddTimeParameters(da.SelectCommand, timeType, selectedDate); // Thêm tham số thời gian
                        DataTable dtTopSelling = new DataTable(); // Tạo DataTable lưu dữ liệu sản phẩm bán chạy
                        da.Fill(dtTopSelling); // Đổ dữ liệu vào DataTable
                        dataGridViewTopSelling.DataSource = dtTopSelling; // Gán dữ liệu cho DataGridView sản phẩm bán chạy
                        dataGridViewTopSelling.Columns["ProductID"].HeaderText = "Mã sản phẩm"; // Đặt tiêu đề cột
                        dataGridViewTopSelling.Columns["Name"].HeaderText = "Tên sản phẩm"; // Đặt tiêu đề cột
                        dataGridViewTopSelling.Columns["CategoryName"].HeaderText = "Danh mục"; // Đặt tiêu đề cột
                        dataGridViewTopSelling.Columns["TotalQuantitySold"].HeaderText = "Số lượng bán"; // Đặt tiêu đề cột
                    }

                    // Truy vấn báo cáo sản phẩm tồn kho
                    string stockQuery = @"SELECT p.ProductID, p.Name, c.CategoryName, p.StockQuantity
                                         FROM Products p
                                         JOIN Categories c ON p.CategoryID = c.CategoryID
                                         WHERE p.StockQuantity > 0
                                         ORDER BY p.StockQuantity DESC";
                    using (SqlDataAdapter da = new SqlDataAdapter(stockQuery, conn))
                    {
                        DataTable dtStock = new DataTable(); // Tạo DataTable lưu dữ liệu tồn kho
                        da.Fill(dtStock); // Đổ dữ liệu vào DataTable
                        dataGridViewStock.DataSource = dtStock; // Gán dữ liệu cho DataGridView tồn kho
                        dataGridViewStock.Columns["ProductID"].HeaderText = "Mã sản phẩm"; // Đặt tiêu đề cột
                        dataGridViewStock.Columns["Name"].HeaderText = "Tên sản phẩm"; // Đặt tiêu đề cột
                        dataGridViewStock.Columns["CategoryName"].HeaderText = "Danh mục"; // Đặt tiêu đề cột
                        dataGridViewStock.Columns["StockQuantity"].HeaderText = "Số lượng tồn"; // Đặt tiêu đề cột
                    }

                    // Truy vấn báo cáo sản phẩm hết hạn
                    string expiredStockQuery = @"SELECT p.ProductID, p.Name, c.CategoryName, p.StockQuantity, p.ExpirationDate
                                                FROM Products p
                                                JOIN Categories c ON p.CategoryID = c.CategoryID
                                                WHERE p.StockQuantity > 0 AND p.ExpirationDate <= @ExpirationDate
                                                ORDER BY p.ExpirationDate ASC";
                    using (SqlDataAdapter da = new SqlDataAdapter(expiredStockQuery, conn))
                    {
                        DateTime expirationDate;
                        if (timeType == "Ngày")
                            expirationDate = selectedDate.AddDays(1).AddTicks(-1); // Cuối ngày
                        else if (timeType == "Tháng")
                            expirationDate = new DateTime(selectedDate.Year, selectedDate.Month, DateTime.DaysInMonth(selectedDate.Year, selectedDate.Month)).AddDays(1).AddTicks(-1); // Cuối tháng
                        else // Năm
                            expirationDate = new DateTime(selectedDate.Year, 12, 31).AddDays(1).AddTicks(-1); // Cuối năm
                        da.SelectCommand.Parameters.AddWithValue("@ExpirationDate", expirationDate);
                        DataTable dtExpiredStock = new DataTable(); // Tạo DataTable lưu dữ liệu sản phẩm hết hạn
                        da.Fill(dtExpiredStock); // Đổ dữ liệu vào DataTable
                        dataGridViewExpiredStock.DataSource = dtExpiredStock; // Gán dữ liệu cho DataGridView sản phẩm hết hạn
                        dataGridViewExpiredStock.Columns["ProductID"].HeaderText = "Mã sản phẩm"; // Đặt tiêu đề cột
                        dataGridViewExpiredStock.Columns["Name"].HeaderText = "Tên sản phẩm"; // Đặt tiêu đề cột
                        dataGridViewExpiredStock.Columns["CategoryName"].HeaderText = "Danh mục"; // Đặt tiêu đề cột
                        dataGridViewExpiredStock.Columns["StockQuantity"].HeaderText = "Số lượng tồn"; // Đặt tiêu đề cột
                        dataGridViewExpiredStock.Columns["ExpirationDate"].HeaderText = "Ngày hết hạn"; // Đặt tiêu đề cột
                        dataGridViewExpiredStock.Columns["ExpirationDate"].DefaultCellStyle.Format = "dd/MM/yyyy"; // Định dạng ngày
                    }

                    // Thông báo nếu không có dữ liệu
                    if (dataGridViewRevenue.Rows.Count == 0 && dataGridViewProfit.Rows.Count == 0 &&
                        dataGridViewTopSelling.Rows.Count == 0 && dataGridViewStock.Rows.Count == 0 &&
                        dataGridViewExpiredStock.Rows.Count == 0)
                    {
                        MessageBox.Show($"Không có dữ liệu cho {timeType.ToLower()} {selectedDate.ToString(dateFormat)}.", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
            }
            catch (SqlException ex)
            {
                // Ghi log và hiển thị lỗi nếu có vấn đề với SQL
                Console.WriteLine($"Lỗi SQL: {ex.Message}\n{ex.StackTrace}");
                MessageBox.Show($"Lỗi kết nối cơ sở dữ liệu: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                // Ghi log và hiển thị lỗi nếu có vấn đề khác
                Console.WriteLine($"Lỗi: {ex.Message}\n{ex.StackTrace}");
                MessageBox.Show($"Lỗi khi tạo báo cáo: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Thêm tham số thời gian cho truy vấn SQL
        private void AddTimeParameters(SqlCommand cmd, string timeType, DateTime selectedDate)
        {
            if (timeType == "Ngày")
            {
                cmd.Parameters.AddWithValue("@SelectedDate", selectedDate); // Thêm tham số ngày bắt đầu
                cmd.Parameters.AddWithValue("@SelectedDatePlusOne", selectedDate.AddDays(1)); // Thêm tham số ngày kết thúc
            }
            else
            {
                cmd.Parameters.AddWithValue("@Year", selectedDate.Year); // Thêm tham số năm
                if (timeType == "Tháng")
                    cmd.Parameters.AddWithValue("@Month", selectedDate.Month); // Thêm tham số tháng nếu lọc theo tháng
            }
        }

        // Xử lý sự kiện khi thay đổi kiểu thời gian trong comboBox
        private void comboBoxTimeType_SelectedIndexChanged(object sender, EventArgs e)
        {
            string timeType = comboBoxTimeType.SelectedItem?.ToString(); // Lấy kiểu thời gian
            // Cập nhật định dạng của DateTimePicker
            if (timeType == "Ngày")
                dateTimePickerDate.CustomFormat = "dd/MM/yyyy"; // Định dạng cho ngày
            else if (timeType == "Tháng")
                dateTimePickerDate.CustomFormat = "MM/yyyy"; // Định dạng cho tháng
            else if (timeType == "Năm")
                dateTimePickerDate.CustomFormat = "yyyy"; // Định dạng cho năm
            else
                dateTimePickerDate.CustomFormat = "dd/MM/yyyy"; // Mặc định
        }

        // Xử lý sự kiện khi nhấn nút Tạo báo cáo
        private void btnGenerateReport_Click(object sender, EventArgs e)
        {
            LoadReport(); // Tải dữ liệu báo cáo
        }

        // Xử lý sự kiện khi nhấn nút Xuất báo cáo (file .txt)
        private void btnExport_Click(object sender, EventArgs e)
        {
            // Kiểm tra xem có dữ liệu để xuất không
            if (dataGridViewRevenue.Rows.Count == 0 && dataGridViewProfit.Rows.Count == 0 &&
                dataGridViewTopSelling.Rows.Count == 0 && dataGridViewStock.Rows.Count == 0 &&
                dataGridViewExpiredStock.Rows.Count == 0)
            {
                MessageBox.Show("Không có dữ liệu để xuất báo cáo.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                string directoryPath = @"D:\Reports"; // Đường dẫn thư mục lưu báo cáo
                string fileName = $"Report_{DateTime.Now:yyyyMMdd_HHmmss}.txt"; // Tên file báo cáo
                string filePath = Path.Combine(directoryPath, fileName); // Đường dẫn đầy đủ

                // Tạo thư mục nếu chưa tồn tại
                if (!Directory.Exists(directoryPath))
                {
                    Directory.CreateDirectory(directoryPath);
                }

                string timeType = comboBoxTimeType.SelectedItem?.ToString(); // Lấy kiểu thời gian
                // Định dạng thời gian hiển thị
                string selectedTime = dateTimePickerDate.Value.ToString(timeType == "Ngày" ? "dd/MM/yyyy" : timeType == "Tháng" ? "MM/yyyy" : "yyyy");
                // Xây dựng nội dung báo cáo
                string reportText = $"BÁO CÁO DOANH THU VÀ LỢI NHUẬN - {timeType}: {selectedTime}\n\n" +
                                    $"BÁO CÁO DOANH THU\n";
                // Thêm dữ liệu doanh thu
                foreach (DataGridViewRow row in dataGridViewRevenue.Rows)
                {
                    reportText += $"{row.Cells["TimePeriod"].Value}: {row.Cells["TotalRevenue"].Value}\n";
                }
                reportText += $"\nBÁO CÁO LỢI NHUẬN\n";
                // Thêm dữ liệu lợi nhuận
                foreach (DataGridViewRow row in dataGridViewProfit.Rows)
                {
                    reportText += $"{row.Cells["TimePeriod"].Value}: Doanh thu: {row.Cells["TotalRevenue"].Value}, Giá nhập: {row.Cells["TotalPurchaseCost"].Value}, Lợi nhuận: {row.Cells["TotalProfit"].Value}\n";
                }
                reportText += $"\nSẢN PHẨM BÁN CHẠY\n";
                // Thêm dữ liệu sản phẩm bán chạy
                foreach (DataGridViewRow row in dataGridViewTopSelling.Rows)
                {
                    reportText += $"{row.Cells["ProductID"].Value} - {row.Cells["Name"].Value} ({row.Cells["CategoryName"].Value}): {row.Cells["TotalQuantitySold"].Value}\n";
                }
                reportText += $"\nSẢN PHẨM TỒN KHO\n";
                // Thêm dữ liệu sản phẩm tồn kho
                foreach (DataGridViewRow row in dataGridViewStock.Rows)
                {
                    reportText += $"{row.Cells["ProductID"].Value} - {row.Cells["Name"].Value} ({row.Cells["CategoryName"].Value}): {row.Cells["StockQuantity"].Value}\n";
                }
                reportText += $"\nSẢN PHẨM HẾT HẠN\n";
                // Thêm dữ liệu sản phẩm hết hạn
                foreach (DataGridViewRow row in dataGridViewExpiredStock.Rows)
                {
                    reportText += $"{row.Cells["ProductID"].Value} - {row.Cells["Name"].Value} ({row.Cells["CategoryName"].Value}): {row.Cells["StockQuantity"].Value}, Hết hạn: {row.Cells["ExpirationDate"].Value:dd/MM/yyyy}\n";
                }

                // Ghi nội dung báo cáo vào file
                File.WriteAllText(filePath, reportText);
                MessageBox.Show($"Báo cáo đã được xuất tại: {filePath}", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                // Ghi log và hiển thị lỗi nếu không xuất được báo cáo
                Console.WriteLine($"Lỗi xuất báo cáo: {ex.Message}\n{ex.StackTrace}");
                MessageBox.Show($"Lỗi khi xuất báo cáo: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Xử lý sự kiện khi nhấn nút Xuất báo cáo CSV
        private void btnExportCSV_Click(object sender, EventArgs e)
        {
            // Kiểm tra xem có dữ liệu để xuất không
            if (dataGridViewRevenue.Rows.Count == 0 && dataGridViewProfit.Rows.Count == 0 &&
                dataGridViewTopSelling.Rows.Count == 0 && dataGridViewStock.Rows.Count == 0 &&
                dataGridViewExpiredStock.Rows.Count == 0)
            {
                MessageBox.Show("Không có dữ liệu để xuất báo cáo.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (SaveFileDialog sfd = new SaveFileDialog() { Filter = "CSV|*.csv", Title = "Lưu báo cáo kho" })
            {
                sfd.FileName = $"Report_{DateTime.Now:yyyyMMdd_HHmmss}.csv";
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        using (StreamWriter sw = new StreamWriter(sfd.FileName))
                        {
                            string timeType = comboBoxTimeType.SelectedItem?.ToString();
                            string selectedTime = dateTimePickerDate.Value.ToString(timeType == "Ngày" ? "dd/MM/yyyy" : timeType == "Tháng" ? "MM/yyyy" : "yyyy");

                            // Xuất báo cáo doanh thu
                            sw.WriteLine($"\"BÁO CÁO DOANH THU - {timeType}: {selectedTime}\"");
                            // Tiêu đề cột
                            for (int i = 0; i < dataGridViewRevenue.Columns.Count; i++)
                            {
                                if (dataGridViewRevenue.Columns[i].Visible)
                                {
                                    sw.Write($"\"{dataGridViewRevenue.Columns[i].HeaderText}\"");
                                    if (i < dataGridViewRevenue.Columns.Count - 1) sw.Write(",");
                                }
                            }
                            sw.WriteLine();
                            // Dữ liệu
                            foreach (DataGridViewRow row in dataGridViewRevenue.Rows)
                            {
                                for (int i = 0; i < dataGridViewRevenue.Columns.Count; i++)
                                {
                                    if (dataGridViewRevenue.Columns[i].Visible)
                                    {
                                        string value = row.Cells[i].Value?.ToString() ?? "";
                                        sw.Write($"\"{value.Replace("\"", "\"\"")}\"");
                                        if (i < dataGridViewRevenue.Columns.Count - 1) sw.Write(",");
                                    }
                                }
                                sw.WriteLine();
                            }
                            sw.WriteLine();

                            // Xuất báo cáo lợi nhuận
                            sw.WriteLine($"\"BÁO CÁO LỢI NHUẬN - {timeType}: {selectedTime}\"");
                            // Tiêu đề cột
                            for (int i = 0; i < dataGridViewProfit.Columns.Count; i++)
                            {
                                if (dataGridViewProfit.Columns[i].Visible)
                                {
                                    sw.Write($"\"{dataGridViewProfit.Columns[i].HeaderText}\"");
                                    if (i < dataGridViewProfit.Columns.Count - 1) sw.Write(",");
                                }
                            }
                            sw.WriteLine();
                            // Dữ liệu
                            foreach (DataGridViewRow row in dataGridViewProfit.Rows)
                            {
                                for (int i = 0; i < dataGridViewProfit.Columns.Count; i++)
                                {
                                    if (dataGridViewProfit.Columns[i].Visible)
                                    {
                                        string value = row.Cells[i].Value?.ToString() ?? "";
                                        sw.Write($"\"{value.Replace("\"", "\"\"")}\"");
                                        if (i < dataGridViewProfit.Columns.Count - 1) sw.Write(",");
                                    }
                                }
                                sw.WriteLine();
                            }
                            sw.WriteLine();

                            // Xuất sản phẩm bán chạy
                            sw.WriteLine($"\"SẢN PHẨM BÁN CHẠY - {timeType}: {selectedTime}\"");
                            // Tiêu đề cột
                            for (int i = 0; i < dataGridViewTopSelling.Columns.Count; i++)
                            {
                                if (dataGridViewTopSelling.Columns[i].Visible)
                                {
                                    sw.Write($"\"{dataGridViewTopSelling.Columns[i].HeaderText}\"");
                                    if (i < dataGridViewTopSelling.Columns.Count - 1) sw.Write(",");
                                }
                            }
                            sw.WriteLine();
                            // Dữ liệu
                            foreach (DataGridViewRow row in dataGridViewTopSelling.Rows)
                            {
                                for (int i = 0; i < dataGridViewTopSelling.Columns.Count; i++)
                                {
                                    if (dataGridViewTopSelling.Columns[i].Visible)
                                    {
                                        string value = row.Cells[i].Value?.ToString() ?? "";
                                        sw.Write($"\"{value.Replace("\"", "\"\"")}\"");
                                        if (i < dataGridViewTopSelling.Columns.Count - 1) sw.Write(",");
                                    }
                                }
                                sw.WriteLine();
                            }
                            sw.WriteLine();

                            // Xuất sản phẩm tồn kho
                            sw.WriteLine($"\"SẢN PHẨM TỒN KHO - {timeType}: {selectedTime}\"");
                            // Tiêu đề cột
                            for (int i = 0; i < dataGridViewStock.Columns.Count; i++)
                            {
                                if (dataGridViewStock.Columns[i].Visible)
                                {
                                    sw.Write($"\"{dataGridViewStock.Columns[i].HeaderText}\"");
                                    if (i < dataGridViewStock.Columns.Count - 1) sw.Write(",");
                                }
                            }
                            sw.WriteLine();
                            // Dữ liệu
                            foreach (DataGridViewRow row in dataGridViewStock.Rows)
                            {
                                for (int i = 0; i < dataGridViewStock.Columns.Count; i++)
                                {
                                    if (dataGridViewStock.Columns[i].Visible)
                                    {
                                        string value = row.Cells[i].Value?.ToString() ?? "";
                                        sw.Write($"\"{value.Replace("\"", "\"\"")}\"");
                                        if (i < dataGridViewStock.Columns.Count - 1) sw.Write(",");
                                    }
                                }
                                sw.WriteLine();
                            }
                            sw.WriteLine();

                            // Xuất sản phẩm hết hạn
                            sw.WriteLine($"\"SẢN PHẨM HẾT HẠN - {timeType}: {selectedTime}\"");
                            // Tiêu đề cột
                            for (int i = 0; i < dataGridViewExpiredStock.Columns.Count; i++)
                            {
                                if (dataGridViewExpiredStock.Columns[i].Visible)
                                {
                                    sw.Write($"\"{dataGridViewExpiredStock.Columns[i].HeaderText}\"");
                                    if (i < dataGridViewExpiredStock.Columns.Count - 1) sw.Write(",");
                                }
                            }
                            sw.WriteLine();
                            // Dữ liệu
                            foreach (DataGridViewRow row in dataGridViewExpiredStock.Rows)
                            {
                                for (int i = 0; i < dataGridViewExpiredStock.Columns.Count; i++)
                                {
                                    if (dataGridViewExpiredStock.Columns[i].Visible)
                                    {
                                        string value = row.Cells[i].Value?.ToString() ?? "";
                                        if (dataGridViewExpiredStock.Columns[i].Name == "ExpirationDate" && row.Cells[i].Value != null)
                                            value = Convert.ToDateTime(row.Cells[i].Value).ToString("dd/MM/yyyy");
                                        sw.Write($"\"{value.Replace("\"", "\"\"")}\"");
                                        if (i < dataGridViewExpiredStock.Columns.Count - 1) sw.Write(",");
                                    }
                                }
                                sw.WriteLine();
                            }
                        }
                        MessageBox.Show($"Báo cáo đã được xuất tại: {sfd.FileName}", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Lỗi xuất báo cáo CSV: {ex.Message}\n{ex.StackTrace}");
                        MessageBox.Show($"Lỗi khi xuất báo cáo CSV: {ex.Message}", "Lỗi hệ thống", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void chartRevenue_Click(object sender, EventArgs e)
        {

        }
    }
}