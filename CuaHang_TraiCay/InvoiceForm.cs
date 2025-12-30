using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Printing;
using System.Windows.Forms;

namespace FruitStoreManagement
{
    public partial class InvoiceForm : Form
    {
        private string connectionString = "Server=LAPTOP-AJ15RKUT\\SQL;Database=FruitStoreDB;Trusted_Connection=True;";
        private string orderId;
        private PrintDocument printDocument = new PrintDocument();

        public InvoiceForm(string orderId)
        {
            InitializeComponent();
            this.orderId = orderId;
            LoadInvoiceData();
            SetupPrintDocument();
        }

        private void LoadInvoiceData()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = @"SELECT o.OrderID, o.OrderDate, c.Name AS CustomerName, o.TotalAmount, o.Status, o.DeliveryAddress, o.Notes, u.FullName AS UserName
                                    FROM Orders o 
                                    JOIN Customers c ON c.CustomerID = o.CustomerID
                                    LEFT JOIN Users u ON u.UserID = o.UserID
                                    WHERE o.OrderID = @OrderID";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@OrderID", orderId);
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                lblOrderId.Text = $"Mã đơn: {reader["OrderID"]}";
                                lblOrderDate.Text = $"Ngày đặt: {Convert.ToDateTime(reader["OrderDate"]).ToString("dd/MM/yyyy HH:mm:ss")}";
                                lblCustomerName.Text = $"Khách hàng: {reader["CustomerName"]}";
                                lblTotalAmount.Text = $"Tổng tiền: {Convert.ToDecimal(reader["TotalAmount"]):N0} VNĐ";
                                lblStatus.Text = $"Trạng thái: {reader["Status"]}";
                                lblDeliveryAddress.Text = $"Địa chỉ giao: {reader["DeliveryAddress"]}";
                                lblNotes.Text = $"Ghi chú: {reader["Notes"] ?? "Không có"}";
                                lblUserName.Text = $"Nhân viên: {reader["UserName"] ?? "Không xác định"}";
                            }
                        }
                    }

                    // Load danh sách sản phẩm vào DataGridView
                    string detailsQuery = @"SELECT p.Name AS ProductName, od.Quantity, od.UnitPrice
                                          FROM OrderDetails od
                                          JOIN Products p ON p.ProductID = od.ProductID
                                          WHERE od.OrderID = @OrderID";
                    using (SqlCommand cmd = new SqlCommand(detailsQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@OrderID", orderId);
                        using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                        {
                            DataTable dt = new DataTable();
                            da.Fill(dt);
                            dataGridViewDetails.DataSource = dt;
                            dataGridViewDetails.Columns["ProductName"].HeaderText = "Sản phẩm";
                            dataGridViewDetails.Columns["Quantity"].HeaderText = "Số lượng";
                            dataGridViewDetails.Columns["UnitPrice"].HeaderText = "Đơn giá (VNĐ)";
                            dataGridViewDetails.Columns["UnitPrice"].DefaultCellStyle.Format = "N0";
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi tải hóa đơn: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SetupPrintDocument()
        {
            printDocument.PrintPage += new PrintPageEventHandler(PrintDocument_PrintPage);
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            PrintPreviewDialog printPreview = new PrintPreviewDialog
            {
                Document = printDocument,
                UseAntiAlias = true
            };
            printPreview.ShowDialog();
        }

        private void PrintDocument_PrintPage(object sender, PrintPageEventArgs e)
        {
            float yPos = 20;
            int lineHeight = 20;
            Font printFont = new Font("Arial", 10);
            Font titleFont = new Font("Arial", 14, FontStyle.Bold);

            // Tiêu đề "CỬA HÀNH TRÁI CÂY" màu cam, canh giữa
            StringFormat centerFormat = new StringFormat { Alignment = StringAlignment.Center };
            using (SolidBrush titleBrush = new SolidBrush(Color.Orange))
            {
                e.Graphics.FillRectangle(titleBrush, 0, 0, e.PageBounds.Width, lineHeight * 2);
                e.Graphics.DrawString("CỬA HÀNG TRÁI CÂY", titleFont, Brushes.White, e.PageBounds.Width / 2, yPos, centerFormat);
            }
            yPos += lineHeight * 2;

            // Thông tin hóa đơn
            e.Graphics.DrawString(lblOrderId.Text, printFont, Brushes.Black, 20, yPos);
            yPos += lineHeight;
            e.Graphics.DrawString(lblOrderDate.Text, printFont, Brushes.Black, 20, yPos);
            yPos += lineHeight;
            e.Graphics.DrawString(lblCustomerName.Text, printFont, Brushes.Black, 20, yPos);
            yPos += lineHeight;
            e.Graphics.DrawString(lblStatus.Text, printFont, Brushes.Black, 20, yPos);
            yPos += lineHeight;
            e.Graphics.DrawString(lblDeliveryAddress.Text, printFont, Brushes.Black, 20, yPos);
            yPos += lineHeight;
            e.Graphics.DrawString(lblNotes.Text, printFont, Brushes.Black, 20, yPos);
            yPos += lineHeight * 2;

            // Vẽ bảng sản phẩm
            e.Graphics.DrawString("Sản phẩm", printFont, Brushes.Black, 20, yPos);
            e.Graphics.DrawString("Số lượng", printFont, Brushes.Black, 200, yPos);
            e.Graphics.DrawString("Đơn giá (VNĐ)", printFont, Brushes.Black, 350, yPos);
            yPos += lineHeight;
            foreach (DataGridViewRow row in dataGridViewDetails.Rows)
            {
                if (row.IsNewRow) continue;
                e.Graphics.DrawString(row.Cells["ProductName"].Value?.ToString() ?? "", printFont, Brushes.Black, 20, yPos);
                e.Graphics.DrawString(row.Cells["Quantity"].Value?.ToString() ?? "", printFont, Brushes.Black, 200, yPos);
                e.Graphics.DrawString((Convert.ToDecimal(row.Cells["UnitPrice"].Value) * 1000).ToString("N0"), printFont, Brushes.Black, 350, yPos); // Giả định đơn vị
                yPos += lineHeight;
            }
            yPos += lineHeight;

            e.Graphics.DrawString(lblTotalAmount.Text, new Font("Arial", 12, FontStyle.Bold), Brushes.Black, 20, yPos);
            yPos += lineHeight * 2;
            e.Graphics.DrawString($"In bởi: {lblUserName.Text}", printFont, Brushes.Black, 20, yPos);
            yPos += lineHeight;
            e.Graphics.DrawString($"Ngày in: {DateTime.Now:dd/MM/yyyy HH:mm:ss}", printFont, Brushes.Black, 20, yPos);

            // Đảm bảo không in quá trang
            e.HasMorePages = false;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}