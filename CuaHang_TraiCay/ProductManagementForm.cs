using System;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Drawing;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace FruitStoreManagement
{
    public partial class ProductManagementForm : Form
    {
        // Chuỗi kết nối đến cơ sở dữ liệu
        private string connectionString = "Server=LAPTOP-AJ15RKUT\\SQL;Database=FruitStoreDB;Trusted_Connection=True;";
        // Bảng dữ liệu sản phẩm
        private DataTable productTable;
        // Cờ kiểm tra chọn lập trình
        private bool isProgrammaticSelection = false;
        // Đường dẫn ảnh hiện tại
        private string currentImagePath;
        // ID người dùng hiện tại
        private string currentUserID = "U000001";
        // Kiểm tra vai trò admin
        private readonly bool isAdmin;

        // Constructor của form
        public ProductManagementForm(bool isAdmin = true)
        {
            InitializeComponent();
            this.isAdmin = isAdmin;
            InitializeDataGridView(); // Khởi tạo DataGridView
            LoadCategories(); // Tải danh mục
            LoadSuppliers(); // Tải nhà cung cấp
            LoadProducts(); // Tải sản phẩm
            ClearFields(); // Xóa các trường nhập liệu
            AddSupplierManagementButton(); // Thêm nút quản lý nhà cung cấp
            if (!isAdmin)
            {
                RestrictEmployeeControls(); // Hạn chế quyền nhân viên
            }
        }

        // Hạn chế các điều khiển cho nhân viên
        private void RestrictEmployeeControls()
        {
            txtName.Enabled = false;
            txtPurchasePrice.Enabled = false;
            txtPrice.Enabled = false;
            txtStockQuantity.Enabled = false;
            txtUnit.Enabled = false;
            comboBoxCategory.Enabled = false;
            comboBoxSupplier.Enabled = false;
            dateTimePickerImportDate.Enabled = false;
            dateTimePickerExpirationDate.Enabled = false;
            btnAdd.Enabled = false;
            btnEdit.Enabled = false;
            btnDelete.Enabled = false;
            btnBrowseImage.Enabled = false;
            btnRemoveImage.Enabled = false;
            btnClear.Enabled = false;
            lblName.Enabled = false;
            lblPurchasePrice.Enabled = false;
            lblPrice.Enabled = false;
            lblStockQuantity.Enabled = false;
            lblUnit.Enabled = false;
            lblCategory.Enabled = false;
            lblSupplier.Enabled = false;
            lblImportDate.Enabled = false;
            lblExpirationDate.Enabled = false;
        }

        // Xóa các trường nhập liệu
        private void ClearFields()
        {
            txtName.Text = string.Empty;
            txtPurchasePrice.Text = string.Empty;
            txtPrice.Text = string.Empty;
            txtStockQuantity.Text = string.Empty;
            txtUnit.Text = "kg";
            comboBoxCategory.SelectedIndex = -1;
            comboBoxSupplier.SelectedIndex = -1;
            dateTimePickerImportDate.Value = DateTime.Now;
            dateTimePickerExpirationDate.Value = DateTime.Now.AddDays(30);
            currentImagePath = null;
            pictureBoxProductImage.Image = null;
            dataGridViewProducts.ClearSelection();
        }

        // Khởi tạo DataGridView
        private void InitializeDataGridView()
        {
            dataGridViewProducts.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewProducts.MultiSelect = false;
            dataGridViewProducts.ReadOnly = true;
        }

        // Tải danh sách danh mục
        private void LoadCategories()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "SELECT CategoryID, CategoryName FROM Categories ORDER BY CreatedAt DESC";
                    using (SqlDataAdapter da = new SqlDataAdapter(query, conn))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        if (dt.Rows.Count == 0)
                        {
                            MessageBox.Show("Không có danh mục nào trong danh sách.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        comboBoxCategory.DataSource = dt;
                        comboBoxCategory.DisplayMember = "CategoryName";
                        comboBoxCategory.ValueMember = "CategoryID";

                        DataTable dtFilter = dt.Copy();
                        DataRow row = dtFilter.NewRow();
                        row["CategoryID"] = "";
                        row["CategoryName"] = "Tất cả";
                        dtFilter.Rows.InsertAt(row, 0);
                        comboBoxCategoryFilter.DataSource = dtFilter;
                        comboBoxCategoryFilter.DisplayMember = "CategoryName";
                        comboBoxCategoryFilter.ValueMember = "CategoryID";
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi tải danh sách danh mục: {ex.Message}", "Lỗi hệ thống", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Tải danh sách nhà cung cấp
        private void LoadSuppliers()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "SELECT SupplierID, Name FROM Suppliers WHERE IsActive = 1 ORDER BY CreatedAt DESC";
                    using (SqlDataAdapter da = new SqlDataAdapter(query, conn))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        if (dt.Rows.Count == 0)
                        {
                            MessageBox.Show("Không có nhà cung cấp nào trong danh sách.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        comboBoxSupplier.DataSource = null;
                        comboBoxSupplier.DataSource = dt;
                        comboBoxSupplier.DisplayMember = "Name";
                        comboBoxSupplier.ValueMember = "SupplierID";
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi tải danh sách nhà cung cấp: {ex.Message}", "Lỗi hệ thống", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Tải danh sách sản phẩm
        public void LoadProducts()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = @"SELECT p.ProductID, p.Name, p.CategoryID, c.CategoryName, p.PurchasePrice, p.Price, p.StockQuantity, p.SupplierID, s.Name AS SupplierName, p.Unit, p.ImportDate, p.ExpirationDate, p.ImagePath 
                                    FROM Products p 
                                    LEFT JOIN Suppliers s ON p.SupplierID = s.SupplierID 
                                    JOIN Categories c ON p.CategoryID = c.CategoryID 
                                    ORDER BY p.CreatedAt DESC";
                    using (SqlDataAdapter da = new SqlDataAdapter(query, conn))
                    {
                        productTable = new DataTable();
                        da.Fill(productTable);
                        if (productTable.Rows.Count == 0)
                        {
                            MessageBox.Show("Không có sản phẩm nào trong danh sách.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        isProgrammaticSelection = true;
                        dataGridViewProducts.DataSource = productTable;
                        dataGridViewProducts.ClearSelection();
                        dataGridViewProducts.CurrentCell = null;
                        isProgrammaticSelection = false;

                        dataGridViewProducts.Columns["ProductID"].HeaderText = "Mã sản phẩm";
                        dataGridViewProducts.Columns["Name"].HeaderText = "Tên sản phẩm";
                        dataGridViewProducts.Columns["CategoryID"].Visible = false;
                        dataGridViewProducts.Columns["CategoryName"].HeaderText = "Danh mục";
                        dataGridViewProducts.Columns["PurchasePrice"].HeaderText = "Giá nhập (VNĐ)";
                        dataGridViewProducts.Columns["Price"].HeaderText = "Giá bán (VNĐ)";
                        dataGridViewProducts.Columns["StockQuantity"].HeaderText = "Số lượng tồn";
                        dataGridViewProducts.Columns["SupplierName"].HeaderText = "Nhà cung cấp";
                        dataGridViewProducts.Columns["Unit"].HeaderText = "Đơn vị";
                        dataGridViewProducts.Columns["ImportDate"].HeaderText = "Ngày nhập";
                        dataGridViewProducts.Columns["ExpirationDate"].HeaderText = "Ngày hết hạn";
                        dataGridViewProducts.Columns["ImagePath"].Visible = false;
                        dataGridViewProducts.Columns["PurchasePrice"].DefaultCellStyle.Format = "N0";
                        dataGridViewProducts.Columns["Price"].DefaultCellStyle.Format = "N0";
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi tải danh sách sản phẩm: {ex.Message}", "Lỗi hệ thống", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Kiểm tra sản phẩm trùng lặp
        private bool CheckDuplicateProduct(string productName, string categoryId, string supplierId, string productId = null)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "SELECT COUNT(*) FROM Products WHERE Name = @Name AND CategoryID = @CategoryID AND SupplierID = @SupplierID";
                    if (!string.IsNullOrEmpty(productId))
                    {
                        query += " AND ProductID != @ProductID";
                    }
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@Name", productName.Trim());
                        cmd.Parameters.AddWithValue("@CategoryID", categoryId);
                        cmd.Parameters.AddWithValue("@SupplierID", supplierId);
                        if (!string.IsNullOrEmpty(productId))
                        {
                            cmd.Parameters.AddWithValue("@ProductID", productId);
                        }
                        return (int)cmd.ExecuteScalar() > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi kiểm tra trùng lặp: {ex.Message}", "Lỗi hệ thống", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return true;
            }
        }

        // Kiểm tra dữ liệu đầu vào sản phẩm
        private bool ValidateProductInput(out string errorMessage)
        {
            errorMessage = "";
            bool isValid = true;

            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                errorMessage += "Tên sản phẩm không được để trống.\n";
                isValid = false;
            }
            else if (txtName.Text.Length > 100)
            {
                errorMessage += "Tên sản phẩm không được vượt quá 100 ký tự.\n";
                isValid = false;
            }
            else if (!Regex.IsMatch(txtName.Text, @"^[\p{L}\s\d]+$"))
            {
                errorMessage += "Tên sản phẩm chỉ được chứa chữ cái, số và khoảng trắng.\n";
                isValid = false;
            }

            if (comboBoxCategory.SelectedValue == null)
            {
                errorMessage += "Vui lòng chọn danh mục.\n";
                isValid = false;
            }

            if (string.IsNullOrWhiteSpace(txtUnit.Text))
            {
                errorMessage += "Đơn vị không được để trống.\n";
                isValid = false;
            }
            else if (txtUnit.Text.Length > 50)
            {
                errorMessage += "Đơn vị không được vượt quá 50 ký tự.\n";
                isValid = false;
            }
            else if (!Regex.IsMatch(txtUnit.Text, @"^[\p{L}\s]+$"))
            {
                errorMessage += "Đơn vị chỉ được chứa chữ cái và khoảng trắng.\n";
                isValid = false;
            }

            if (!decimal.TryParse(txtPurchasePrice.Text, out decimal purchasePrice) || purchasePrice <= 0)
            {
                errorMessage += "Giá nhập phải là số hợp lệ và lớn hơn 0.\n";
                isValid = false;
            }
            else if (purchasePrice > 1000000000)
            {
                errorMessage += "Giá nhập không được vượt quá 1 tỷ VNĐ.\n";
                isValid = false;
            }

            if (!decimal.TryParse(txtPrice.Text, out decimal price) || price <= 0)
            {
                errorMessage += "Giá bán phải là số hợp lệ và lớn hơn 0.\n";
                isValid = false;
            }
            else if (price > 1000000000)
            {
                errorMessage += "Giá bán không được vượt quá 1 tỷ VNĐ.\n";
                isValid = false;
            }

            if (!int.TryParse(txtStockQuantity.Text, out int stock) || stock < 0)
            {
                errorMessage += "Số lượng tồn kho phải là số hợp lệ và không âm.\n";
                isValid = false;
            }
            else if (stock > 1000000) // Thêm kiểm tra số lượng tồn kho quá lớn
            {
                errorMessage += "Số lượng tồn kho không được vượt quá 1.000.000.\n";
                isValid = false;
            }

            if (comboBoxSupplier.SelectedValue == null)
            {
                errorMessage += "Vui lòng chọn nhà cung cấp.\n";
                isValid = false;
            }

            if (dateTimePickerExpirationDate.Value < dateTimePickerImportDate.Value)
            {
                errorMessage += "Ngày hết hạn không được nhỏ hơn ngày nhập.\n";
                isValid = false;
            }

            return isValid;
        }

        // Sự kiện thêm sản phẩm
        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!isAdmin) return;

            string validationError;
            if (!ValidateProductInput(out validationError))
            {
                MessageBox.Show(validationError, "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string name = txtName.Text.Trim();
            string categoryId = comboBoxCategory.SelectedValue.ToString();
            string supplierId = comboBoxSupplier.SelectedValue.ToString();

            if (CheckDuplicateProduct(name, categoryId, supplierId))
            {
                MessageBox.Show("Sản phẩm này đã tồn tại trong danh mục và nhà cung cấp này.", "Lỗi trùng lặp", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    using (SqlTransaction transaction = conn.BeginTransaction())
                    {
                        // Chèn vào Products
                        string insertQuery = @"INSERT INTO Products (Name, CategoryID, Unit, PurchasePrice, Price, StockQuantity, SupplierID, ImportDate, ExpirationDate, ImagePath)
                                              VALUES (@Name, @CategoryID, @Unit, @PurchasePrice, @Price, @StockQuantity, @SupplierID, @ImportDate, @ExpirationDate, @ImagePath)";
                        using (SqlCommand cmd = new SqlCommand(insertQuery, conn, transaction))
                        {
                            cmd.Parameters.AddWithValue("@Name", name);
                            cmd.Parameters.AddWithValue("@CategoryID", categoryId);
                            cmd.Parameters.AddWithValue("@Unit", txtUnit.Text.Trim());
                            cmd.Parameters.AddWithValue("@PurchasePrice", decimal.Parse(txtPurchasePrice.Text));
                            cmd.Parameters.AddWithValue("@Price", decimal.Parse(txtPrice.Text));
                            cmd.Parameters.AddWithValue("@StockQuantity", int.Parse(txtStockQuantity.Text));
                            cmd.Parameters.AddWithValue("@SupplierID", supplierId);
                            cmd.Parameters.AddWithValue("@ImportDate", dateTimePickerImportDate.Value);
                            cmd.Parameters.AddWithValue("@ExpirationDate", dateTimePickerExpirationDate.Value);
                            cmd.Parameters.AddWithValue("@ImagePath", (object)currentImagePath ?? DBNull.Value);
                            cmd.ExecuteNonQuery();
                        }

                        // Lấy ProductID dựa trên Name, CategoryID, SupplierID và CreatedAt gần nhất
                        string productIdQuery = @"SELECT ProductID 
                                                 FROM Products 
                                                 WHERE Name = @Name 
                                                   AND CategoryID = @CategoryID 
                                                   AND SupplierID = @SupplierID 
                                                   AND CreatedAt = (SELECT MAX(CreatedAt) FROM Products WHERE Name = @Name)";
                        string productId;
                        using (SqlCommand idCmd = new SqlCommand(productIdQuery, conn, transaction))
                        {
                            idCmd.Parameters.AddWithValue("@Name", name);
                            idCmd.Parameters.AddWithValue("@CategoryID", categoryId);
                            idCmd.Parameters.AddWithValue("@SupplierID", supplierId);
                            productId = idCmd.ExecuteScalar()?.ToString();
                        }

                        if (string.IsNullOrEmpty(productId))
                        {
                            transaction.Rollback();
                            MessageBox.Show("Không thể lấy ProductID sau khi chèn sản phẩm.", "Lỗi hệ thống", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }

                        // Chèn vào InventoryTransactions
                        string transactionQuery = @"INSERT INTO InventoryTransactions (ProductID, TransactionType, Quantity, TransactionDate, Notes, UserID) 
                                                  VALUES (@ProductID, @TransactionType, @Quantity, @TransactionDate, @Notes, @UserID)";
                        using (SqlCommand transCmd = new SqlCommand(transactionQuery, conn, transaction))
                        {
                            transCmd.Parameters.AddWithValue("@ProductID", productId);
                            transCmd.Parameters.AddWithValue("@TransactionType", "Nhập kho");
                            transCmd.Parameters.AddWithValue("@Quantity", int.Parse(txtStockQuantity.Text));
                            transCmd.Parameters.AddWithValue("@TransactionDate", DateTime.Now);
                            transCmd.Parameters.AddWithValue("@Notes", $"Nhập kho sản phẩm {name}");
                            transCmd.Parameters.AddWithValue("@UserID", currentUserID);
                            transCmd.ExecuteNonQuery();
                        }

                        transaction.Commit();
                        ClearFields();
                        LoadProducts();
                        MessageBox.Show("Thêm sản phẩm thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show($"Lỗi cơ sở dữ liệu: {ex.Message}\nMã lỗi: {ex.Number}\nDòng: {ex.LineNumber}", "Lỗi hệ thống", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi: {ex.Message}", "Lỗi hệ thống", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Sự kiện sửa sản phẩm
        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (!isAdmin) return;

            if (dataGridViewProducts.SelectedRows.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn sản phẩm để sửa.", "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string validationError;
            if (!ValidateProductInput(out validationError))
            {
                MessageBox.Show(validationError, "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string productId = dataGridViewProducts.SelectedRows[0].Cells["ProductID"].Value.ToString();
            if (CheckDuplicateProduct(txtName.Text.Trim(), comboBoxCategory.SelectedValue.ToString(), comboBoxSupplier.SelectedValue.ToString(), productId))
            {
                MessageBox.Show("Sản phẩm này đã tồn tại trong danh mục và nhà cung cấp này.", "Lỗi trùng lặp", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int oldStockQuantity = Convert.ToInt32(dataGridViewProducts.SelectedRows[0].Cells["StockQuantity"].Value);
            int newStockQuantity = int.Parse(txtStockQuantity.Text);
            int quantityDifference = newStockQuantity - oldStockQuantity;

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    using (SqlTransaction transaction = conn.BeginTransaction())
                    {
                        string query = @"UPDATE Products 
                                        SET Name = @Name, CategoryID = @CategoryID, Unit = @Unit, PurchasePrice = @PurchasePrice, 
                                            Price = @Price, StockQuantity = @StockQuantity, SupplierID = @SupplierID, 
                                            ImportDate = @ImportDate, ExpirationDate = @ExpirationDate, ImagePath = @ImagePath, UpdatedAt = GETDATE() 
                                        WHERE ProductID = @ProductID";
                        using (SqlCommand cmd = new SqlCommand(query, conn, transaction))
                        {
                            cmd.Parameters.AddWithValue("@ProductID", productId);
                            cmd.Parameters.AddWithValue("@Name", txtName.Text.Trim());
                            cmd.Parameters.AddWithValue("@CategoryID", comboBoxCategory.SelectedValue);
                            cmd.Parameters.AddWithValue("@Unit", txtUnit.Text.Trim());
                            cmd.Parameters.AddWithValue("@PurchasePrice", decimal.Parse(txtPurchasePrice.Text));
                            cmd.Parameters.AddWithValue("@Price", decimal.Parse(txtPrice.Text));
                            cmd.Parameters.AddWithValue("@StockQuantity", newStockQuantity);
                            cmd.Parameters.AddWithValue("@SupplierID", comboBoxSupplier.SelectedValue);
                            cmd.Parameters.AddWithValue("@ImportDate", dateTimePickerImportDate.Value);
                            cmd.Parameters.AddWithValue("@ExpirationDate", dateTimePickerExpirationDate.Value);
                            cmd.Parameters.AddWithValue("@ImagePath", (object)currentImagePath ?? DBNull.Value);
                            cmd.ExecuteNonQuery();
                        }

                        if (quantityDifference != 0)
                        {
                            string transactionQuery = @"INSERT INTO InventoryTransactions (ProductID, TransactionType, Quantity, TransactionDate, Notes, UserID) 
                                                      VALUES (@ProductID, @TransactionType, @Quantity, @TransactionDate, @Notes, @UserID)";
                            using (SqlCommand transCmd = new SqlCommand(transactionQuery, conn, transaction))
                            {
                                transCmd.Parameters.AddWithValue("@ProductID", productId);
                                transCmd.Parameters.AddWithValue("@TransactionType", quantityDifference > 0 ? "Nhập kho" : "Xuất kho");
                                transCmd.Parameters.AddWithValue("@Quantity", Math.Abs(quantityDifference));
                                transCmd.Parameters.AddWithValue("@TransactionDate", DateTime.Now);
                                transCmd.Parameters.AddWithValue("@Notes", $"Cập nhật tồn kho sản phẩm {txtName.Text.Trim()}");
                                transCmd.Parameters.AddWithValue("@UserID", currentUserID);
                                transCmd.ExecuteNonQuery();
                            }
                        }

                        transaction.Commit();
                        ClearFields();
                        LoadProducts();
                        MessageBox.Show("Sửa sản phẩm thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show($"Lỗi cơ sở dữ liệu: {ex.Message}\nMã lỗi: {ex.Number}\nDòng: {ex.LineNumber}", "Lỗi hệ thống", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi: {ex.Message}", "Lỗi hệ thống", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Sự kiện xóa sản phẩm
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (!isAdmin) return;

            if (dataGridViewProducts.SelectedRows.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn sản phẩm để xóa.", "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string productId = dataGridViewProducts.SelectedRows[0].Cells["ProductID"].Value.ToString();
            string productName = dataGridViewProducts.SelectedRows[0].Cells["Name"].Value.ToString();
            string imagePath = dataGridViewProducts.SelectedRows[0].Cells["ImagePath"].Value?.ToString();

            if (MessageBox.Show($"Bạn có chắc chắn muốn xóa sản phẩm '{productName}'? Tất cả giao dịch kho và chi tiết đơn hàng liên quan sẽ bị xóa.",
                "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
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
                        string deleteInventoryQuery = "DELETE FROM InventoryTransactions WHERE ProductID = @ProductID";
                        using (SqlCommand deleteInventoryCmd = new SqlCommand(deleteInventoryQuery, conn, transaction))
                        {
                            deleteInventoryCmd.Parameters.AddWithValue("@ProductID", productId);
                            deleteInventoryCmd.ExecuteNonQuery();
                        }

                        string deleteOrderDetailsQuery = "DELETE FROM OrderDetails WHERE ProductID = @ProductID";
                        using (SqlCommand deleteOrderDetailsCmd = new SqlCommand(deleteOrderDetailsQuery, conn, transaction))
                        {
                            deleteOrderDetailsCmd.Parameters.AddWithValue("@ProductID", productId);
                            deleteOrderDetailsCmd.ExecuteNonQuery();
                        }

                        string deleteProductQuery = "DELETE FROM Products WHERE ProductID = @ProductID";
                        using (SqlCommand deleteProductCmd = new SqlCommand(deleteProductQuery, conn, transaction))
                        {
                            deleteProductCmd.Parameters.AddWithValue("@ProductID", productId);
                            deleteProductCmd.ExecuteNonQuery();
                        }

                        transaction.Commit();

                        if (!string.IsNullOrEmpty(imagePath) && File.Exists(Path.Combine(Application.StartupPath, imagePath)))
                        {
                            try
                            {
                                File.Delete(Path.Combine(Application.StartupPath, imagePath));
                            }
                            catch (Exception ex)
                            {
                                MessageBox.Show($"Không thể xóa tệp ảnh: {ex.Message}", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            }
                        }

                        ClearFields();
                        LoadProducts();
                        pictureBoxProductImage.Image = null;
                        MessageBox.Show("Xóa sản phẩm và các bản ghi liên quan thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show($"Lỗi cơ sở dữ liệu: {ex.Message}\nMã lỗi: {ex.Number}\nDòng: {ex.LineNumber}", "Lỗi hệ thống", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi: {ex.Message}", "Lỗi hệ thống", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Sự kiện tìm kiếm sản phẩm
        private void btnSearch_Click(object sender, EventArgs e)
        {
            string searchText = txtSearch.Text.Trim();
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = @"SELECT p.ProductID, p.Name, p.CategoryID, c.CategoryName, p.PurchasePrice, p.Price, p.StockQuantity, p.SupplierID, s.Name AS SupplierName, p.Unit, p.ImportDate, p.ExpirationDate, p.ImagePath 
                                    FROM Products p 
                                    LEFT JOIN Suppliers s ON p.SupplierID = s.SupplierID 
                                    JOIN Categories c ON p.CategoryID = c.CategoryID 
                                    WHERE p.Name LIKE @SearchText 
                                        OR CAST(p.Price AS NVARCHAR) LIKE @SearchText 
                                        OR CONVERT(NVARCHAR, p.ImportDate, 103) LIKE @SearchText 
                                        OR CONVERT(NVARCHAR, p.ExpirationDate, 103) LIKE @SearchText 
                                    ORDER BY p.CreatedAt DESC";
                    using (SqlDataAdapter da = new SqlDataAdapter(query, conn))
                    {
                        if (decimal.TryParse(searchText, out decimal priceValue))
                        {
                            da.SelectCommand.Parameters.AddWithValue("@SearchText", "%" + priceValue.ToString("N0") + "%");
                        }
                        else
                        {
                            da.SelectCommand.Parameters.AddWithValue("@SearchText", "%" + searchText + "%");
                        }
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        isProgrammaticSelection = true;
                        dataGridViewProducts.DataSource = dt;
                        dataGridViewProducts.ClearSelection();
                        dataGridViewProducts.CurrentCell = null;
                        isProgrammaticSelection = false;
                        pictureBoxProductImage.Image = null;
                        if (dt.Rows.Count == 0)
                        {
                            MessageBox.Show("Không tìm thấy sản phẩm nào khớp với từ khóa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi tìm kiếm sản phẩm: {ex.Message}", "Lỗi hệ thống", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Sự kiện lọc sản phẩm theo danh mục
        private void btnFilter_Click(object sender, EventArgs e)
        {
            string categoryId = comboBoxCategoryFilter.SelectedValue?.ToString();
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = @"SELECT p.ProductID, p.Name, p.CategoryID, c.CategoryName, p.PurchasePrice, p.Price, p.StockQuantity, p.SupplierID, s.Name AS SupplierName, p.Unit, p.ImportDate, p.ExpirationDate, p.ImagePath 
                                    FROM Products p 
                                    LEFT JOIN Suppliers s ON p.SupplierID = s.SupplierID 
                                    JOIN Categories c ON p.CategoryID = c.CategoryID";
                    if (!string.IsNullOrEmpty(categoryId) && categoryId != "")
                    {
                        query += " WHERE p.CategoryID = @CategoryID";
                    }
                    query += " ORDER BY p.CreatedAt DESC";
                    using (SqlDataAdapter da = new SqlDataAdapter(query, conn))
                    {
                        if (!string.IsNullOrEmpty(categoryId) && categoryId != "")
                        {
                            da.SelectCommand.Parameters.AddWithValue("@CategoryID", categoryId);
                        }
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        isProgrammaticSelection = true;
                        dataGridViewProducts.DataSource = dt;
                        dataGridViewProducts.ClearSelection();
                        dataGridViewProducts.CurrentCell = null;
                        isProgrammaticSelection = false;
                        pictureBoxProductImage.Image = null;
                        if (dt.Rows.Count == 0)
                        {
                            MessageBox.Show("Không có sản phẩm nào trong danh mục này.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi lọc sản phẩm: {ex.Message}", "Lỗi hệ thống", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Sự kiện thay đổi lựa chọn trong DataGridView
        private void dataGridViewProducts_SelectionChanged(object sender, EventArgs e)
        {
            if (isProgrammaticSelection || dataGridViewProducts.SelectedRows.Count == 0)
                return;

            DataGridViewRow selectedRow = dataGridViewProducts.SelectedRows[0];
            txtName.Text = selectedRow.Cells["Name"].Value?.ToString() ?? "";
            comboBoxCategory.SelectedValue = selectedRow.Cells["CategoryID"].Value != DBNull.Value ? selectedRow.Cells["CategoryID"].Value.ToString() : null;
            txtPurchasePrice.Text = selectedRow.Cells["PurchasePrice"].Value?.ToString() ?? "0";
            txtPrice.Text = selectedRow.Cells["Price"].Value?.ToString() ?? "0";
            txtStockQuantity.Text = selectedRow.Cells["StockQuantity"].Value?.ToString() ?? "0";
            txtUnit.Text = selectedRow.Cells["Unit"].Value?.ToString() ?? "kg";
            dateTimePickerImportDate.Value = selectedRow.Cells["ImportDate"].Value != DBNull.Value ? Convert.ToDateTime(selectedRow.Cells["ImportDate"].Value) : DateTime.Now;
            dateTimePickerExpirationDate.Value = selectedRow.Cells["ExpirationDate"].Value != DBNull.Value ? Convert.ToDateTime(selectedRow.Cells["ExpirationDate"].Value) : DateTime.Now.AddDays(30);
            comboBoxSupplier.SelectedValue = selectedRow.Cells["SupplierID"].Value != DBNull.Value ? selectedRow.Cells["SupplierID"].Value.ToString() : null;
            currentImagePath = selectedRow.Cells["ImagePath"].Value?.ToString();
            LoadProductImage(currentImagePath);
        }

        // Sự kiện thay đổi văn bản tìm kiếm
        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            btnSearch_Click(sender, e);
        }

        // Sự kiện xóa các trường
        private void btnClear_Click(object sender, EventArgs e)
        {
            if (!isAdmin) return;

            ClearFields();
            MessageBox.Show("Xóa các ô nhập liệu thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // Sự kiện chọn ảnh
        private void btnBrowseImage_Click(object sender, EventArgs e)
        {
            if (!isAdmin) return;

            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp";
                openFileDialog.Title = "Chọn ảnh sản phẩm";
                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    string selectedFilePath = openFileDialog.FileName;
                    string uploadsFolder = Path.Combine(Application.StartupPath, "Uploads");
                    if (!Directory.Exists(uploadsFolder))
                    {
                        Directory.CreateDirectory(uploadsFolder);
                    }
                    string fileName = $"{Guid.NewGuid()}_{Path.GetFileName(selectedFilePath)}";
                    string destinationPath = Path.Combine(uploadsFolder, fileName);
                    try
                    {
                        File.Copy(selectedFilePath, destinationPath, true);
                        currentImagePath = Path.Combine("Uploads", fileName);
                        LoadProductImage(currentImagePath);
                        MessageBox.Show("Chọn ảnh sản phẩm thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Lỗi khi chọn ảnh: {ex.Message}", "Lỗi hệ thống", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        // Sự kiện xóa ảnh
        private void btnRemoveImage_Click(object sender, EventArgs e)
        {
            if (!isAdmin) return;

            if (string.IsNullOrEmpty(currentImagePath))
            {
                MessageBox.Show("Không có ảnh để xóa.", "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            currentImagePath = null;
            pictureBoxProductImage.Image = null;
            MessageBox.Show("Xóa ảnh sản phẩm thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // Tải ảnh sản phẩm
        private void LoadProductImage(string imagePath)
        {
            try
            {
                if (!string.IsNullOrEmpty(imagePath) && File.Exists(Path.Combine(Application.StartupPath, imagePath)))
                {
                    pictureBoxProductImage.Image = Image.FromFile(Path.Combine(Application.StartupPath, imagePath));
                }
                else
                {
                    pictureBoxProductImage.Image = null;
                }
            }
            catch (Exception ex)
            {
                pictureBoxProductImage.Image = null;
                MessageBox.Show($"Lỗi khi tải ảnh: {ex.Message}", "Lỗi hệ thống", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Thêm nút quản lý nhà cung cấp
        private void AddSupplierManagementButton()
        {
            if (isAdmin)
            {
                btnOpenSupplierManagement.Visible = true;
            }
            else
            {
                btnOpenSupplierManagement.Visible = false;
            }
        }

        // Sự kiện mở form quản lý nhà cung cấp
        private void btnOpenSupplierManagement_Click(object sender, EventArgs e)
        {
            if (!isAdmin) return;

            using (SupplierManagementForm supplierForm = new SupplierManagementForm())
            {
                supplierForm.ShowDialog();
            }
            LoadSuppliers();
            MessageBox.Show("Tải lại danh sách nhà cung cấp thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}