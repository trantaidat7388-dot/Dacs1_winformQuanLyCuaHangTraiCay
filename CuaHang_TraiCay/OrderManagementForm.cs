using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace FruitStoreManagement
{
    public partial class OrderManagementForm : Form
    {
        private string connectionString = "Server=LAPTOP-AJ15RKUT\\SQL;Database=FruitStoreDB;Trusted_Connection=True;"; // Chuỗi kết nối CSDL
        private DataTable orderDetailsTable; // Bảng tạm cho chi tiết đơn hàng
        private string currentUserID = "U000001"; // ID người dùng hiện tại

        public OrderManagementForm()
        {
            InitializeComponent(); // Khởi tạo giao diện
            InitializeOrderDetailsTable(); // Khởi tạo bảng tạm chi tiết
            LoadOrders(); // Tải danh sách đơn hàng
            LoadCustomers(); // Tải danh sách khách hàng
            LoadProducts(); // Tải danh sách sản phẩm
            InitializeStatusComboBox(); // Khởi tạo combo box trạng thái
            AddCustomerManagementButton(); // Thêm nút quản lý khách hàng
            UpdateTotal(); // Cập nhật tổng tiền
        }

        // Khởi tạo bảng tạm chi tiết đơn hàng
        private void InitializeOrderDetailsTable()
        {
            orderDetailsTable = new DataTable();
            orderDetailsTable.Columns.Add("ProductID", typeof(string));
            orderDetailsTable.Columns.Add("ProductName", typeof(string));
            orderDetailsTable.Columns.Add("Quantity", typeof(int));
            orderDetailsTable.Columns.Add("UnitPrice", typeof(decimal));
            orderDetailsTable.Columns.Add("Total", typeof(decimal));
            dataGridViewOrderDetails.DataSource = orderDetailsTable;
        }

        // Khởi tạo combo box trạng thái
        private void InitializeStatusComboBox()
        {
            comboBoxStatus.Items.AddRange(new object[] { "Đang xử lý", "Đang giao", "Đã giao", "Đã hủy" });
            comboBoxStatus.SelectedIndex = 0;
        }

        // Thêm nút quản lý khách hàng
        private void AddCustomerManagementButton()
        {
            Button btn = new Button
            {
                BackColor = System.Drawing.Color.Orange,
                Font = new System.Drawing.Font("Segoe UI", 10F),
                ForeColor = System.Drawing.Color.White,
                Location = new System.Drawing.Point(577, 682),
                Size = new System.Drawing.Size(107, 32),
                Text = "Quản lý khách hàng",
                UseVisualStyleBackColor = false
            };
            btn.Click += btnOpenCustomerManagement_Click;
            this.Controls.Add(btn);
        }

        // Kiểm tra định dạng đầu vào
        private bool ValidateInput(out string errorMessage)
        {
            errorMessage = "";
            bool isValid = true;

            // Kiểm tra khách hàng
            if (comboBoxCustomer.SelectedValue == null)
            {
                errorMessage += "Vui lòng chọn khách hàng.\n";
                isValid = false;
            }

            // Kiểm tra địa chỉ giao hàng
            if (string.IsNullOrWhiteSpace(txtDeliveryAddress.Text))
            {
                errorMessage += "Địa chỉ giao hàng không được để trống.\n";
                isValid = false;
            }
            else if (!Regex.IsMatch(txtDeliveryAddress.Text, @"^[\p{L}\s\d.,/-]+$"))
            {
                errorMessage += "Địa chỉ giao hàng chỉ được chứa chữ cái, số, khoảng trắng, dấu chấm, dấu phẩy, dấu gạch chéo, dấu gạch ngang.\n";
                isValid = false;
            }

            // Kiểm tra ghi chú (tùy chọn)
            if (!string.IsNullOrWhiteSpace(txtNotes.Text) && !Regex.IsMatch(txtNotes.Text, @"^[\p{L}\s\d.,/-]+$"))
            {
                errorMessage += "Ghi chú chỉ được chứa chữ cái, số, khoảng trắng, dấu chấm, dấu phẩy, dấu gạch chéo, dấu gạch ngang.\n";
                isValid = false;
            }

            // Kiểm tra chi tiết đơn hàng
            if (orderDetailsTable.Rows.Count == 0)
            {
                errorMessage += "Vui lòng thêm ít nhất một sản phẩm vào đơn hàng.\n";
                isValid = false;
            }

            return isValid;
        }

        // Kiểm tra trùng lặp đơn hàng (tùy chọn)
        private bool CheckDuplicates(out string errorMessage)
        {
            errorMessage = "";
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "SELECT COUNT(*) FROM Orders WHERE CustomerID = @CustomerID AND OrderDate >= @OrderDate AND Status NOT IN ('Đã hủy')";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@CustomerID", comboBoxCustomer.SelectedValue);
                        cmd.Parameters.AddWithValue("@OrderDate", DateTime.Now.AddMinutes(-5)); // Kiểm tra trong 5 phút
                        if ((int)cmd.ExecuteScalar() > 0)
                        {
                            errorMessage = "Khách hàng này đã có đơn hàng đang xử lý trong thời gian gần đây.\n";
                            return true;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                errorMessage = $"Lỗi khi kiểm tra trùng lặp: {ex.Message}\n";
                return true;
            }
            return false;
        }

        // Tải danh sách đơn hàng
        private void LoadOrders()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = @"SELECT o.OrderID, o.OrderDate, c.Name AS CustomerName, o.TotalAmount, o.Status, 
                                    o.DeliveryAddress, o.Notes, u.FullName AS UserName
                                    FROM Orders o 
                                    JOIN Customers c ON c.CustomerID = o.CustomerID
                                    LEFT JOIN Users u ON u.UserID = o.UserID
                                    ORDER BY o.OrderDate DESC";
                    using (SqlDataAdapter da = new SqlDataAdapter(query, conn))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        dataGridViewOrders.DataSource = dt;
                        FormatOrdersGrid();
                        if (dt.Rows.Count == 0)
                        {
                            MessageBox.Show("Không có đơn hàng nào trong danh sách.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi tải danh sách đơn hàng: {ex.Message}", "Lỗi hệ thống", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Định dạng cột DataGridView
        private void FormatOrdersGrid()
        {
            dataGridViewOrders.Columns["OrderID"].HeaderText = "Mã đơn";
            dataGridViewOrders.Columns["OrderDate"].HeaderText = "Ngày đặt";
            dataGridViewOrders.Columns["CustomerName"].HeaderText = "Khách hàng";
            dataGridViewOrders.Columns["TotalAmount"].HeaderText = "Tổng tiền (VNĐ)";
            dataGridViewOrders.Columns["Status"].HeaderText = "Trạng thái";
            dataGridViewOrders.Columns["DeliveryAddress"].HeaderText = "Địa chỉ giao";
            dataGridViewOrders.Columns["Notes"].HeaderText = "Ghi chú";
            dataGridViewOrders.Columns["UserName"].HeaderText = "Nhân viên";
            dataGridViewOrders.Columns["TotalAmount"].DefaultCellStyle.Format = "N0";
            foreach (DataGridViewColumn column in dataGridViewOrders.Columns)
            {
                column.SortMode = DataGridViewColumnSortMode.NotSortable;
            }
        }

        // Tải danh sách khách hàng
        private void LoadCustomers(string customerId = null)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "SELECT CustomerID, Name FROM Customers WHERE IsActive = 1";
                    using (SqlDataAdapter da = new SqlDataAdapter(query, conn))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        comboBoxCustomer.DataSource = dt;
                        comboBoxCustomer.DisplayMember = "Name";
                        comboBoxCustomer.ValueMember = "CustomerID";
                        if (!string.IsNullOrEmpty(customerId))
                        {
                            comboBoxCustomer.SelectedValue = customerId;
                        }
                        if (dt.Rows.Count == 0)
                        {
                            MessageBox.Show("Không có khách hàng nào trong danh sách.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi tải danh sách khách hàng: {ex.Message}", "Lỗi hệ thống", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Tải danh sách sản phẩm
        private void LoadProducts()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = @"SELECT ProductID, Name, Price, StockQuantity FROM Products";
                    using (SqlDataAdapter da = new SqlDataAdapter(query, conn))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        comboBoxProduct.DataSource = dt;
                        comboBoxProduct.DisplayMember = "Name";
                        comboBoxProduct.ValueMember = "ProductID";
                        if (dt.Rows.Count == 0)
                        {
                            MessageBox.Show("Không có sản phẩm nào trong danh sách.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi tải danh sách sản phẩm: {ex.Message}", "Lỗi hệ thống", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Thêm sản phẩm vào bảng tạm
        private void btnAddProduct_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtQuantity.Text, out int quantity) || quantity <= 0)
            {
                MessageBox.Show("Số lượng phải là số nguyên dương.", "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var selectedProduct = ((DataRowView)comboBoxProduct.SelectedItem)?.Row;
            if (selectedProduct == null)
            {
                MessageBox.Show("Vui lòng chọn sản phẩm.", "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string productId = selectedProduct["ProductID"].ToString();
            string productName = selectedProduct["Name"].ToString();
            decimal unitPrice = Convert.ToDecimal(selectedProduct["Price"]);
            int stockQuantity = Convert.ToInt32(selectedProduct["StockQuantity"]);

            if (quantity > stockQuantity)
            {
                MessageBox.Show($"Sản phẩm {productName} chỉ còn {stockQuantity} trong kho.", "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Kiểm tra trùng lặp sản phẩm
            foreach (DataRow existingRow in orderDetailsTable.Rows)
            {
                if (existingRow["ProductID"].ToString() == productId)
                {
                    MessageBox.Show($"Sản phẩm {productName} đã có trong đơn hàng. Vui lòng chỉnh sửa số lượng hoặc xóa để thêm lại.", "Lỗi trùng lặp", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }

            DataRow row = orderDetailsTable.NewRow();
            row["ProductID"] = productId;
            row["ProductName"] = productName;
            row["Quantity"] = quantity;
            row["UnitPrice"] = unitPrice;
            row["Total"] = quantity * unitPrice;
            orderDetailsTable.Rows.Add(row);

            UpdateTotal();
            txtQuantity.Text = "";
            MessageBox.Show($"Thêm sản phẩm {productName} thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // Xóa dòng sản phẩm khỏi bảng tạm
        private void btnClearOrderDetails_Click(object sender, EventArgs e)
        {
            if (dataGridViewOrderDetails.SelectedRows.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn dòng để xóa.", "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int selectedRowIndex = dataGridViewOrderDetails.SelectedRows[0].Index;
            string productName = dataGridViewOrderDetails.SelectedRows[0].Cells["ProductName"].Value.ToString();

            if (MessageBox.Show($"Xóa sản phẩm '{productName}' khỏi bảng tạm?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                orderDetailsTable.Rows.RemoveAt(selectedRowIndex);
                UpdateTotal();
                MessageBox.Show("Xóa sản phẩm thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        // Cập nhật tổng tiền
        private void UpdateTotal()
        {
            decimal total = 0;
            foreach (DataRow row in orderDetailsTable.Rows)
            {
                total += Convert.ToDecimal(row["Total"]);
            }
            lblTotalAmount.Text = $"Tổng tiền: {total:N0} VNĐ";
        }

        // Tạo đơn hàng mới
        private void btnCreate_Click(object sender, EventArgs e)
        {
            // Kiểm tra định dạng
            string validationError;
            if (!ValidateInput(out validationError))
            {
                MessageBox.Show(validationError, "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Kiểm tra trùng lặp
            string duplicateError;
            if (CheckDuplicates(out duplicateError))
            {
                MessageBox.Show(duplicateError, "Lỗi trùng lặp", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    using (SqlTransaction transaction = conn.BeginTransaction())
                    {
                        string orderQuery = @"
                            DECLARE @TempTable TABLE (OrderID NVARCHAR(10));
                            INSERT INTO Orders (OrderDate, CustomerID, TotalAmount, Status, DeliveryAddress, Notes, UserID)
                            OUTPUT INSERTED.OrderID INTO @TempTable
                            VALUES (@OrderDate, @CustomerID, @TotalAmount, @Status, @DeliveryAddress, @Notes, @UserID);
                            SELECT OrderID FROM @TempTable;";

                        using (SqlCommand cmd = new SqlCommand(orderQuery, conn, transaction))
                        {
                            cmd.Parameters.AddWithValue("@OrderDate", DateTime.Now);
                            cmd.Parameters.AddWithValue("@CustomerID", comboBoxCustomer.SelectedValue);
                            string totalText = lblTotalAmount.Text.Replace("Tổng tiền: ", "").Replace(" VNĐ", "").Replace(",", "");
                            if (!decimal.TryParse(totalText, out decimal totalAmount))
                            {
                                throw new Exception("Không thể tính tổng tiền.");
                            }
                            cmd.Parameters.AddWithValue("@TotalAmount", totalAmount);
                            cmd.Parameters.AddWithValue("@Status", "Đang xử lý");
                            cmd.Parameters.AddWithValue("@DeliveryAddress", txtDeliveryAddress.Text.Trim());
                            cmd.Parameters.AddWithValue("@Notes", string.IsNullOrWhiteSpace(txtNotes.Text) ? (object)DBNull.Value : txtNotes.Text.Trim());
                            cmd.Parameters.AddWithValue("@UserID", currentUserID);

                            string orderId = cmd.ExecuteScalar()?.ToString();
                            if (string.IsNullOrEmpty(orderId))
                            {
                                throw new Exception("Không thể tạo OrderID.");
                            }

                            foreach (DataRow row in orderDetailsTable.Rows)
                            {
                                string detailQuery = @"INSERT INTO OrderDetails (OrderID, ProductID, Quantity, UnitPrice)
                                                    VALUES (@OrderID, @ProductID, @Quantity, @UnitPrice)";
                                using (SqlCommand detailCmd = new SqlCommand(detailQuery, conn, transaction))
                                {
                                    detailCmd.Parameters.AddWithValue("@OrderID", orderId);
                                    detailCmd.Parameters.AddWithValue("@ProductID", row["ProductID"]);
                                    detailCmd.Parameters.AddWithValue("@Quantity", row["Quantity"]);
                                    detailCmd.Parameters.AddWithValue("@UnitPrice", row["UnitPrice"]);
                                    detailCmd.ExecuteNonQuery();
                                }

                                string transactionQuery = @"INSERT INTO InventoryTransactions (ProductID, TransactionType, Quantity, TransactionDate, Notes, UserID)
                                                        VALUES (@ProductID, @TransactionType, @Quantity, @TransactionDate, @Notes, @UserID)";
                                using (SqlCommand transCmd = new SqlCommand(transactionQuery, conn, transaction))
                                {
                                    transCmd.Parameters.AddWithValue("@ProductID", row["ProductID"]);
                                    transCmd.Parameters.AddWithValue("@TransactionType", "Xuất kho");
                                    transCmd.Parameters.AddWithValue("@Quantity", row["Quantity"]);
                                    transCmd.Parameters.AddWithValue("@TransactionDate", DateTime.Now);
                                    transCmd.Parameters.AddWithValue("@Notes", $"Bán đơn hàng {orderId}");
                                    transCmd.Parameters.AddWithValue("@UserID", currentUserID);
                                    transCmd.ExecuteNonQuery();
                                }
                            }

                            transaction.Commit();
                            MessageBox.Show($"Tạo đơn hàng {orderId} thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            orderDetailsTable.Clear();
                            txtDeliveryAddress.Text = "";
                            txtNotes.Text = "";
                            UpdateTotal();
                            LoadOrders();
                            LoadProducts();
                            LoadCustomers();
                        }
                    }
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show($"Lỗi cơ sở dữ liệu: {ex.Message}", "Lỗi hệ thống", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi: {ex.Message}", "Lỗi hệ thống", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Xem chi tiết đơn hàng
        private void btnViewDetails_Click(object sender, EventArgs e)
        {
            if (dataGridViewOrders.SelectedRows.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn đơn hàng.", "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string orderId = dataGridViewOrders.SelectedRows[0].Cells["OrderID"].Value.ToString();
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = @"SELECT od.ProductID, p.Name AS ProductName, od.Quantity, od.UnitPrice, (od.Quantity * od.UnitPrice) AS Total 
                                    FROM OrderDetails od 
                                    JOIN Products p ON p.ProductID = od.ProductID 
                                    WHERE od.OrderID = @OrderID";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@OrderID", orderId);
                        using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                        {
                            orderDetailsTable.Clear();
                            da.Fill(orderDetailsTable);
                            UpdateTotal();

                            string orderInfoQuery = @"SELECT DeliveryAddress, Notes, CustomerID 
                                                    FROM Orders 
                                                    WHERE OrderID = @OrderID";
                            using (SqlCommand infoCmd = new SqlCommand(orderInfoQuery, conn))
                            {
                                infoCmd.Parameters.AddWithValue("@OrderID", orderId);
                                using (SqlDataReader reader = infoCmd.ExecuteReader())
                                {
                                    if (reader.Read())
                                    {
                                        txtDeliveryAddress.Text = reader["DeliveryAddress"].ToString();
                                        txtNotes.Text = reader["Notes"].ToString();
                                        LoadCustomers(reader["CustomerID"].ToString());
                                    }
                                }
                            }
                        }
                    }
                }
                MessageBox.Show("Tải chi tiết đơn hàng thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi xem chi tiết đơn hàng: {ex.Message}", "Lỗi hệ thống", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Hủy đơn hàng
        private void btnCancelOrder_Click(object sender, EventArgs e)
        {
            if (dataGridViewOrders.SelectedRows.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn đơn hàng.", "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string orderId = dataGridViewOrders.SelectedRows[0].Cells["OrderID"].Value.ToString();
            string status = dataGridViewOrders.SelectedRows[0].Cells["Status"].Value.ToString();

            if (status == "Đã hủy" || status == "Đã giao")
            {
                MessageBox.Show("Không thể hủy đơn đã giao hoặc đã hủy.", "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show($"Hủy đơn hàng {orderId}?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    using (SqlTransaction transaction = conn.BeginTransaction())
                    {
                        string checkStatusQuery = "SELECT Status FROM Orders WHERE OrderID = @OrderID";
                        using (SqlCommand checkCmd = new SqlCommand(checkStatusQuery, conn, transaction))
                        {
                            checkCmd.Parameters.AddWithValue("@OrderID", orderId);
                            string currentStatus = checkCmd.ExecuteScalar()?.ToString();
                            if (currentStatus != "Đang xử lý" && currentStatus != "Đang giao")
                            {
                                throw new Exception("Chỉ hủy đơn đang xử lý hoặc đang giao.");
                            }
                        }

                        string updateQuery = "UPDATE Orders SET Status = @Status, TotalAmount = 0, UpdatedAt = GETDATE() WHERE OrderID = @OrderID";
                        using (SqlCommand cmd = new SqlCommand(updateQuery, conn, transaction))
                        {
                            cmd.Parameters.AddWithValue("@Status", "Đã hủy");
                            cmd.Parameters.AddWithValue("@OrderID", orderId);
                            cmd.ExecuteNonQuery();
                        }

                        var orderDetails = new List<(string ProductID, int Quantity)>();
                        string detailsQuery = "SELECT ProductID, Quantity FROM OrderDetails WHERE OrderID = @OrderID";
                        using (SqlCommand cmd = new SqlCommand(detailsQuery, conn, transaction))
                        {
                            cmd.Parameters.AddWithValue("@OrderID", orderId);
                            using (SqlDataReader reader = cmd.ExecuteReader())
                            {
                                while (reader.Read())
                                {
                                    orderDetails.Add((reader["ProductID"].ToString(), Convert.ToInt32(reader["Quantity"])));
                                }
                            }
                        }

                        foreach (var detail in orderDetails)
                        {
                            string transactionQuery = @"INSERT INTO InventoryTransactions (ProductID, TransactionType, Quantity, TransactionDate, Notes, UserID)
                                                      VALUES (@ProductID, @TransactionType, @Quantity, @TransactionDate, @Notes, @UserID)";
                            using (SqlCommand transCmd = new SqlCommand(transactionQuery, conn, transaction))
                            {
                                transCmd.Parameters.AddWithValue("@ProductID", detail.ProductID);
                                transCmd.Parameters.AddWithValue("@TransactionType", "Nhập kho");
                                transCmd.Parameters.AddWithValue("@Quantity", detail.Quantity);
                                transCmd.Parameters.AddWithValue("@TransactionDate", DateTime.Now);
                                transCmd.Parameters.AddWithValue("@Notes", $"Hoàn kho do hủy đơn {orderId}");
                                transCmd.Parameters.AddWithValue("@UserID", currentUserID);
                                transCmd.ExecuteNonQuery();
                            }
                        }

                        transaction.Commit();
                        MessageBox.Show("Hủy đơn hàng thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadOrders();
                        LoadProducts();
                        LoadCustomers();
                    }
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show($"Lỗi cơ sở dữ liệu: {ex.Message}", "Lỗi hệ thống", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi: {ex.Message}", "Lỗi hệ thống", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Cập nhật trạng thái đơn hàng
        private void btnUpdateStatus_Click(object sender, EventArgs e)
        {
            if (dataGridViewOrders.SelectedRows.Count == 0 || comboBoxStatus.SelectedItem == null)
            {
                MessageBox.Show("Vui lòng chọn đơn hàng và trạng thái.", "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string orderId = dataGridViewOrders.SelectedRows[0].Cells["OrderID"].Value.ToString();
            string newStatus = comboBoxStatus.SelectedItem.ToString();
            string currentStatus = dataGridViewOrders.SelectedRows[0].Cells["Status"].Value.ToString();

            if (currentStatus == "Đã hủy" || (currentStatus == "Đã giao" && newStatus != "Đã giao"))
            {
                MessageBox.Show("Không thể đổi trạng thái đơn đã hủy hoặc đã giao.", "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "UPDATE Orders SET Status = @Status, UpdatedAt = GETDATE() WHERE OrderID = @OrderID";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@Status", newStatus);
                        cmd.Parameters.AddWithValue("@OrderID", orderId);
                        cmd.ExecuteNonQuery();
                    }
                }
                MessageBox.Show("Cập nhật trạng thái thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadOrders();
                LoadCustomers();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi cập nhật trạng thái: {ex.Message}", "Lỗi hệ thống", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // In hóa đơn
        private void btnPrintInvoice_Click(object sender, EventArgs e)
        {
            if (dataGridViewOrders.SelectedRows.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn đơn hàng để in.", "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string orderId = dataGridViewOrders.SelectedRows[0].Cells["OrderID"].Value.ToString();
            using (InvoiceForm invoiceForm = new InvoiceForm(orderId))
            {
                invoiceForm.ShowDialog();
            }
            MessageBox.Show("In hóa đơn thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // Xem thông tin hóa đơn
        private void btnInvoiceDetails_Click(object sender, EventArgs e)
        {
            if (dataGridViewOrders.SelectedRows.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn đơn hàng.", "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string orderId = dataGridViewOrders.SelectedRows[0].Cells["OrderID"].Value.ToString();
            string customerName = dataGridViewOrders.SelectedRows[0].Cells["CustomerName"].Value.ToString();
            decimal totalAmount = Convert.ToDecimal(dataGridViewOrders.SelectedRows[0].Cells["TotalAmount"].Value);
            DateTime orderDate = Convert.ToDateTime(dataGridViewOrders.SelectedRows[0].Cells["OrderDate"].Value);
            string status = dataGridViewOrders.SelectedRows[0].Cells["Status"].Value.ToString();
            string deliveryAddress = dataGridViewOrders.SelectedRows[0].Cells["DeliveryAddress"].Value.ToString();
            string notes = dataGridViewOrders.SelectedRows[0].Cells["Notes"].Value.ToString();
            string userName = dataGridViewOrders.SelectedRows[0].Cells["UserName"].Value.ToString();

            string invoiceInfo = $"Thông tin hóa đơn:\n" +
                                $"Mã đơn hàng: {orderId}\n" +
                                $"Khách hàng: {customerName}\n" +
                                $"Ngày đặt: {orderDate:dd/MM/yyyy HH:mm:ss}\n" +
                                $"Tổng tiền: {totalAmount:N0} VNĐ\n" +
                                $"Trạng thái: {status}\n" +
                                $"Địa chỉ giao: {deliveryAddress}\n" +
                                $"Ghi chú: {notes}\n" +
                                $"Nhân viên: {userName}";
            MessageBox.Show(invoiceInfo, "Thông tin hóa đơn", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // Mở form quản lý khách hàng
        private void btnOpenCustomerManagement_Click(object sender, EventArgs e)
        {
            using (CustomerManagementForm customerForm = new CustomerManagementForm())
            {
                customerForm.ShowDialog();
            }
            LoadCustomers();
        }

        // Sự kiện click nhãn sản phẩm
        private void lblProduct_Click(object sender, EventArgs e)
        {
            // Chưa sử dụng
        }
    }
}