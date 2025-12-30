using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace FruitStoreManagement
{
    public partial class InventoryManagementForm : Form
    {
        private string connectionString = "Server=LAPTOP-AJ15RKUT\\SQL;Database=FruitStoreDB;Trusted_Connection=True;"; // Chuỗi kết nối cơ sở dữ liệu
        private DataTable transactionTable; // Bảng dữ liệu giao dịch
        private DataTable statusTable; // Bảng dữ liệu trạng thái tồn kho
        private bool isProgrammaticSelection = false; // Cờ để kiểm tra lựa chọn lập trình
        private string currentUserID = "U000001"; // Giả định UserID
        private readonly bool isAdmin; // Quyền admin

        public InventoryManagementForm(bool isAdmin = true)
        {
            InitializeComponent(); // Khởi tạo thành phần giao diện
            this.isAdmin = isAdmin; // Gán quyền admin
            InitializeDataGridViews(); // Khởi tạo DataGridViews
            LoadProducts(); // Tải sản phẩm
            LoadTransactionTypes(); // Tải loại giao dịch
            LoadTransactions(); // Tải giao dịch
            LoadInventoryStatus(); // Tải trạng thái tồn kho
            ClearFields(); // Xóa trường nhập liệu
            if (!isAdmin)
            {
                RestrictEmployeeControls(); // Hạn chế quyền nhân viên
            }
        }

        private void RestrictEmployeeControls()
        {
            // Hạn chế các điều khiển cho nhân viên (không cho chỉnh sửa)
            comboBoxProduct.Enabled = false;
            comboBoxTransactionType.Enabled = false;
            txtQuantity.Enabled = false;
            txtNotes.Enabled = false;
            btnAdd.Enabled = false;
            btnDelete.Enabled = false;
            btnClear.Enabled = false;
            btnFilterTransactions.Enabled = false;
            comboBoxProductFilter.Enabled = false;
            comboBoxTransactionTypeFilter.Enabled = false;
            lblProduct.Enabled = false;
            lblTransactionType.Enabled = false;
            lblQuantity.Enabled = false;
            lblNotes.Enabled = false;
            lblProductFilter.Enabled = false;
            lblTransactionTypeFilter.Enabled = false;
        }

        private void ClearFields()
        {
            // Xóa sạch các trường nhập liệu
            comboBoxProduct.SelectedIndex = -1;
            comboBoxTransactionType.SelectedIndex = -1;
            txtQuantity.Text = string.Empty;
            txtNotes.Text = string.Empty;
            dataGridViewTransactions.ClearSelection();
            dataGridViewInventoryStatus.ClearSelection();
        }

        private void InitializeDataGridViews()
        {
            // Thiết lập chế độ chọn toàn bộ hàng trong DataGridViews
            dataGridViewTransactions.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewTransactions.MultiSelect = false;
            dataGridViewTransactions.ReadOnly = true;

            dataGridViewInventoryStatus.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewInventoryStatus.MultiSelect = false;
            dataGridViewInventoryStatus.ReadOnly = true;
        }

        private void LoadProducts()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "SELECT ProductID, Name FROM Products WHERE StockQuantity > 0 ORDER BY Name ASC"; // Truy vấn tải sản phẩm
                    using (SqlDataAdapter da = new SqlDataAdapter(query, conn))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        if (dt.Rows.Count == 0)
                        {
                            MessageBox.Show("Không có sản phẩm nào trong danh sách.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        comboBoxProduct.DataSource = dt;
                        comboBoxProduct.DisplayMember = "Name";
                        comboBoxProduct.ValueMember = "ProductID";

                        DataTable dtFilter = dt.Copy();
                        DataRow row = dtFilter.NewRow();
                        row["ProductID"] = "";
                        row["Name"] = "Tất cả";
                        dtFilter.Rows.InsertAt(row, 0);
                        comboBoxProductFilter.DataSource = dtFilter;
                        comboBoxProductFilter.DisplayMember = "Name";
                        comboBoxProductFilter.ValueMember = "ProductID";
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi tải danh sách sản phẩm: {ex.Message}", "Lỗi hệ thống", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadTransactionTypes()
        {
            comboBoxTransactionType.Items.AddRange(new string[] { "Nhập kho", "Xuất kho", "Hủy hàng" }); // Thêm loại giao dịch
            comboBoxTransactionType.SelectedIndex = -1;

            comboBoxTransactionTypeFilter.Items.Add("Tất cả");
            comboBoxTransactionTypeFilter.Items.AddRange(new string[] { "Nhập kho", "Xuất kho", "Hủy hàng" });
            comboBoxTransactionTypeFilter.SelectedIndex = 0;
        }

        public void LoadTransactions()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand("sp_GetInventoryTransactions", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        string productID = comboBoxProductFilter.SelectedValue != null && comboBoxProductFilter.SelectedValue.ToString() != "" ? comboBoxProductFilter.SelectedValue.ToString() : null;
                        string transactionType = comboBoxTransactionTypeFilter.SelectedItem?.ToString() == "Tất cả" ? null : comboBoxTransactionTypeFilter.SelectedItem?.ToString();

                        cmd.Parameters.AddWithValue("@SearchText", "");
                        cmd.Parameters.AddWithValue("@ProductID", (object)productID ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@StartDate", DBNull.Value);
                        cmd.Parameters.AddWithValue("@EndDate", DBNull.Value);
                        cmd.Parameters.AddWithValue("@TransactionType", (object)transactionType ?? DBNull.Value);

                        using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                        {
                            transactionTable = new DataTable();
                            da.Fill(transactionTable);
                            if (transactionTable.Rows.Count == 0)
                            {
                                MessageBox.Show("Không có giao dịch kho nào trong danh sách.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            }
                            isProgrammaticSelection = true;
                            dataGridViewTransactions.DataSource = transactionTable;
                            dataGridViewTransactions.ClearSelection();
                            dataGridViewTransactions.CurrentCell = null;
                            isProgrammaticSelection = false;

                            if (dataGridViewTransactions.Columns.Contains("TransactionID"))
                                dataGridViewTransactions.Columns["TransactionID"].HeaderText = "Mã giao dịch";
                            if (dataGridViewTransactions.Columns.Contains("ProductID"))
                                dataGridViewTransactions.Columns["ProductID"].Visible = false;
                            if (dataGridViewTransactions.Columns.Contains("ProductName"))
                                dataGridViewTransactions.Columns["ProductName"].HeaderText = "Tên sản phẩm";
                            if (dataGridViewTransactions.Columns.Contains("TransactionType"))
                                dataGridViewTransactions.Columns["TransactionType"].HeaderText = "Loại giao dịch";
                            if (dataGridViewTransactions.Columns.Contains("Quantity"))
                                dataGridViewTransactions.Columns["Quantity"].HeaderText = "Số lượng";
                            if (dataGridViewTransactions.Columns.Contains("TransactionDate"))
                                dataGridViewTransactions.Columns["TransactionDate"].HeaderText = "Ngày giao dịch";
                            if (dataGridViewTransactions.Columns.Contains("Notes"))
                                dataGridViewTransactions.Columns["Notes"].HeaderText = "Ghi chú";
                            if (dataGridViewTransactions.Columns.Contains("UserID"))
                                dataGridViewTransactions.Columns["UserID"].Visible = false;
                            if (dataGridViewTransactions.Columns.Contains("UserName"))
                                dataGridViewTransactions.Columns["UserName"].HeaderText = "Người thực hiện";
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi tải danh sách giao dịch kho: {ex.Message}", "Lỗi hệ thống", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public void LoadInventoryStatus()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand("sp_GetInventoryStatus", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        string productID = comboBoxProductFilter.SelectedValue != null && comboBoxProductFilter.SelectedValue.ToString() != "" ? comboBoxProductFilter.SelectedValue.ToString() : "";
                        cmd.Parameters.AddWithValue("@SearchText", productID);

                        using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                        {
                            statusTable = new DataTable();
                            da.Fill(statusTable);
                            if (statusTable.Rows.Count == 0)
                            {
                                MessageBox.Show("Không có sản phẩm tồn kho nào.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            }
                            dataGridViewInventoryStatus.DataSource = statusTable;

                            dataGridViewInventoryStatus.Columns["ProductID"].HeaderText = "Mã sản phẩm";
                            dataGridViewInventoryStatus.Columns["ProductName"].HeaderText = "Tên sản phẩm";
                            dataGridViewInventoryStatus.Columns["CategoryName"].HeaderText = "Danh mục";
                            dataGridViewInventoryStatus.Columns["StockQuantity"].HeaderText = "Số lượng tồn";
                            dataGridViewInventoryStatus.Columns["Unit"].HeaderText = "Đơn vị";
                            dataGridViewInventoryStatus.Columns["ExpirationDate"].HeaderText = "Ngày hết hạn";
                            dataGridViewInventoryStatus.Columns["ExpirationDate"].DefaultCellStyle.Format = "dd/MM/yyyy";
                            dataGridViewInventoryStatus.Columns["Status"].HeaderText = "Trạng thái";
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi tải trạng thái tồn kho: {ex.Message}", "Lỗi hệ thống", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool ValidateTransactionInput(out string errorMessage)
        {
            errorMessage = ""; // Chuỗi thông báo lỗi
            bool isValid = true; // Cờ kiểm tra hợp lệ

            if (comboBoxProduct.SelectedValue == null)
            {
                errorMessage += "Vui lòng chọn sản phẩm.\n";
                isValid = false;
            }

            if (comboBoxTransactionType.SelectedItem == null)
            {
                errorMessage += "Vui lòng chọn loại giao dịch.\n";
                isValid = false;
            }

            if (!int.TryParse(txtQuantity.Text, out int quantity) || quantity <= 0)
            {
                errorMessage += "Số lượng phải là số hợp lệ và lớn hơn 0.\n";
                isValid = false;
            }
            else if (quantity > 1000000) // Thêm kiểm tra số lượng quá lớn (giới hạn tối đa 1.000.000)
            {
                errorMessage += "Số lượng không được vượt quá 1.000.000.\n";
                isValid = false;
            }

            if (txtNotes.Text.Length > 500)
            {
                errorMessage += "Ghi chú không được vượt quá 500 ký tự.\n";
                isValid = false;
            }

            return isValid;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!isAdmin) return; // Kiểm tra quyền admin

            string validationError;
            if (!ValidateTransactionInput(out validationError))
            {
                MessageBox.Show(validationError, "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string productId = comboBoxProduct.SelectedValue.ToString();
            string transactionType = comboBoxTransactionType.SelectedItem.ToString();
            int quantity = int.Parse(txtQuantity.Text);
            string notes = txtNotes.Text.Trim();

            bool isValidStock = false;
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand("sp_ValidateStockAvailability", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@ProductID", productId);
                        cmd.Parameters.AddWithValue("@Quantity", quantity);
                        cmd.Parameters.AddWithValue("@TransactionType", transactionType);
                        SqlParameter outputParam = new SqlParameter("@IsValid", SqlDbType.Bit) { Direction = ParameterDirection.Output };
                        cmd.Parameters.Add(outputParam);
                        cmd.ExecuteNonQuery();
                        isValidStock = (bool)outputParam.Value;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi kiểm tra tồn kho: {ex.Message}", "Lỗi hệ thống", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!isValidStock)
            {
                MessageBox.Show("Số lượng tồn kho không đủ để thực hiện giao dịch.", "Lỗi tồn kho", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = @"INSERT INTO InventoryTransactions (ProductID, TransactionType, Quantity, Notes, UserID) 
                                     VALUES (@ProductID, @TransactionType, @Quantity, @Notes, @UserID)"; // Truy vấn thêm giao dịch
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@ProductID", productId);
                        cmd.Parameters.AddWithValue("@TransactionType", transactionType);
                        cmd.Parameters.AddWithValue("@Quantity", quantity);
                        cmd.Parameters.AddWithValue("@Notes", notes);
                        cmd.Parameters.AddWithValue("@UserID", currentUserID);
                        cmd.ExecuteNonQuery();
                    }
                }
                ClearFields();
                LoadTransactions();
                LoadInventoryStatus();
                MessageBox.Show("Thêm giao dịch kho thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi thêm giao dịch kho: {ex.Message}", "Lỗi hệ thống", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (!isAdmin) return; // Kiểm tra quyền admin

            if (dataGridViewTransactions.SelectedRows.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn giao dịch để xóa.", "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string transactionId = dataGridViewTransactions.SelectedRows[0].Cells["TransactionID"].Value.ToString();
            string transactionType = dataGridViewTransactions.SelectedRows[0].Cells["TransactionType"].Value.ToString();
            string productName = dataGridViewTransactions.SelectedRows[0].Cells["ProductName"].Value.ToString();

            if (MessageBox.Show($"Bạn có chắc chắn muốn xóa giao dịch '{transactionType}' cho sản phẩm '{productName}'?",
                "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand("sp_DeleteInventoryTransaction", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@TransactionID", transactionId);
                        cmd.ExecuteNonQuery();
                    }
                }
                ClearFields();
                LoadTransactions();
                LoadInventoryStatus();
                MessageBox.Show("Xóa giao dịch kho thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi xóa giao dịch kho: {ex.Message}", "Lỗi hệ thống", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnFilterTransactions_Click(object sender, EventArgs e)
        {
            LoadTransactions(); // Tải lại giao dịch sau lọc
            MessageBox.Show("Lọc giao dịch kho thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void dataGridViewTransactions_SelectionChanged(object sender, EventArgs e)
        {
            if (isProgrammaticSelection || dataGridViewTransactions.SelectedRows.Count == 0)
                return; // Bỏ qua nếu là lựa chọn lập trình hoặc không có hàng chọn

            DataGridViewRow selectedRow = dataGridViewTransactions.SelectedRows[0];
            comboBoxProduct.SelectedValue = selectedRow.Cells["ProductID"].Value.ToString();
            comboBoxTransactionType.SelectedItem = selectedRow.Cells["TransactionType"].Value.ToString();
            txtQuantity.Text = selectedRow.Cells["Quantity"].Value.ToString();
            txtNotes.Text = selectedRow.Cells["Notes"].Value?.ToString() ?? "";
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
            MessageBox.Show("Xóa các ô nhập liệu thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}