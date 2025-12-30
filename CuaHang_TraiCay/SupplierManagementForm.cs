using System;
using System.Data;
using System.Data.SqlClient;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace FruitStoreManagement
{
    public partial class SupplierManagementForm : Form
    {
        // Chuỗi kết nối tới cơ sở dữ liệu SQL Server
        private readonly string connectionString = "Server=LAPTOP-AJ15RKUT\\SQL;Database=FruitStoreDB;Trusted_Connection=True;";

        public SupplierManagementForm()
        {
            InitializeComponent(); // Khởi tạo các thành phần giao diện
            LoadSuppliers(); // Tải danh sách nhà cung cấp
            chkIsActive.Checked = true; // Mặc định nhà cung cấp hoạt động
        }

        // Tải danh sách nhà cung cấp vào DataGridView, sắp xếp theo CreatedAt giảm dần
        private void LoadSuppliers()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "SELECT SupplierID, Name, Phone, Address, Email, IsActive, CreatedAt, UpdatedAt FROM Suppliers ORDER BY CreatedAt DESC";
                    using (SqlDataAdapter da = new SqlDataAdapter(query, conn))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        dataGridViewSuppliers.DataSource = dt;
                        // Đặt tiêu đề cột bằng tiếng Việt
                        dataGridViewSuppliers.Columns["SupplierID"].HeaderText = "Mã NCC";
                        dataGridViewSuppliers.Columns["Name"].HeaderText = "Tên nhà cung cấp";
                        dataGridViewSuppliers.Columns["Phone"].HeaderText = "Số điện thoại";
                        dataGridViewSuppliers.Columns["Address"].HeaderText = "Địa chỉ";
                        dataGridViewSuppliers.Columns["Email"].HeaderText = "Email";
                        dataGridViewSuppliers.Columns["IsActive"].HeaderText = "Kích hoạt";
                        dataGridViewSuppliers.Columns["CreatedAt"].HeaderText = "Ngày tạo";
                        dataGridViewSuppliers.Columns["UpdatedAt"].HeaderText = "Ngày cập nhật";
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi tải danh sách nhà cung cấp: {ex.Message}", "Lỗi hệ thống", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Kiểm tra định dạng các trường đầu vào
        private bool ValidateInput(out string errorMessage)
        {
            errorMessage = "";
            bool isValid = true;

            // Kiểm tra Name
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                errorMessage += "Tên nhà cung cấp không được để trống.\n";
                isValid = false;
            }
            else if (!Regex.IsMatch(txtName.Text, @"^[\p{L}\s\d.,-]+$"))
            {
                errorMessage += "Tên nhà cung cấp chỉ được chứa chữ cái, số, khoảng trắng, dấu chấm, dấu phẩy, dấu gạch ngang.\n";
                isValid = false;
            }

            // Kiểm tra Phone
            if (string.IsNullOrWhiteSpace(txtPhone.Text))
            {
                errorMessage += "Số điện thoại không được để trống.\n";
                isValid = false;
            }
            else if (!Regex.IsMatch(txtPhone.Text, @"^(?:\+84|0)(3|5|7|8|9)\d{8}$"))
            {
                errorMessage += "Số điện thoại phải hợp lệ (bắt đầu bằng +84 hoặc 0, 9 chữ số, đầu số 03, 05, 07, 08, 09).\n";
                isValid = false;
            }

            // Kiểm tra Email
            if (string.IsNullOrWhiteSpace(txtEmail.Text))
            {
                errorMessage += "Email không được để trống.\n";
                isValid = false;
            }
            else if (!Regex.IsMatch(txtEmail.Text, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            {
                errorMessage += "Email không đúng định dạng.\n";
                isValid = false;
            }

            // Kiểm tra Address
            if (!string.IsNullOrWhiteSpace(txtAddress.Text) && !Regex.IsMatch(txtAddress.Text, @"^[\p{L}\s\d.,/-]+$"))
            {
                errorMessage += "Địa chỉ chỉ được chứa chữ cái, số, khoảng trắng, dấu chấm, dấu phẩy, dấu gạch chéo, dấu gạch ngang.\n";
                isValid = false;
            }

            return isValid;
        }

        // Kiểm tra tính duy nhất của Name, Phone, Email
        private bool CheckDuplicates(string supplierId, out string errorMessage)
        {
            errorMessage = "";
            bool hasError = false;

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    // Kiểm tra Name
                    string nameQuery = "SELECT COUNT(*) FROM Suppliers WHERE Name = @Name";
                    if (!string.IsNullOrEmpty(supplierId)) nameQuery += " AND SupplierID != @SupplierID";
                    using (SqlCommand cmd = new SqlCommand(nameQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@Name", txtName.Text.Trim());
                        if (!string.IsNullOrEmpty(supplierId)) cmd.Parameters.AddWithValue("@SupplierID", supplierId);
                        if ((int)cmd.ExecuteScalar() > 0)
                        {
                            errorMessage += "Tên nhà cung cấp đã tồn tại.\n";
                            hasError = true;
                        }
                    }

                    // Kiểm tra Phone
                    string phoneQuery = "SELECT COUNT(*) FROM Suppliers WHERE Phone = @Phone";
                    if (!string.IsNullOrEmpty(supplierId)) phoneQuery += " AND SupplierID != @SupplierID";
                    using (SqlCommand cmd = new SqlCommand(phoneQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@Phone", txtPhone.Text.Trim());
                        if (!string.IsNullOrEmpty(supplierId)) cmd.Parameters.AddWithValue("@SupplierID", supplierId);
                        if ((int)cmd.ExecuteScalar() > 0)
                        {
                            errorMessage += "Số điện thoại này đã tồn tại.\n";
                            hasError = true;
                        }
                    }

                    // Kiểm tra Email
                    string emailQuery = "SELECT COUNT(*) FROM Suppliers WHERE Email = @Email";
                    if (!string.IsNullOrEmpty(supplierId)) emailQuery += " AND SupplierID != @SupplierID";
                    using (SqlCommand cmd = new SqlCommand(emailQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@Email", txtEmail.Text.Trim());
                        if (!string.IsNullOrEmpty(supplierId)) cmd.Parameters.AddWithValue("@SupplierID", supplierId);
                        if ((int)cmd.ExecuteScalar() > 0)
                        {
                            errorMessage += "Email này đã tồn tại.\n";
                            hasError = true;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                errorMessage = $"Lỗi khi kiểm tra trùng lặp: {ex.Message}\n";
                hasError = true;
            }

            return hasError;
        }

        // Thêm nhà cung cấp
        private void btnAdd_Click(object sender, EventArgs e)
        {
            // Kiểm tra định dạng đầu vào
            string validationError;
            if (!ValidateInput(out validationError))
            {
                MessageBox.Show(validationError, "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Kiểm tra trùng lặp
            string duplicateError;
            if (CheckDuplicates(null, out duplicateError))
            {
                MessageBox.Show(duplicateError, "Lỗi trùng lặp", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Thêm nhà cung cấp vào bảng Suppliers
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = @"
                        INSERT INTO Suppliers (Name, Phone, Address, Email, IsActive, CreatedAt, UpdatedAt)
                        VALUES (@Name, @Phone, @Address, @Email, @IsActive, GETDATE(), GETDATE())";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@Name", txtName.Text.Trim());
                        cmd.Parameters.AddWithValue("@Phone", txtPhone.Text.Trim());
                        cmd.Parameters.AddWithValue("@Address", string.IsNullOrWhiteSpace(txtAddress.Text) ? (object)DBNull.Value : txtAddress.Text.Trim());
                        cmd.Parameters.AddWithValue("@Email", txtEmail.Text.Trim());
                        cmd.Parameters.AddWithValue("@IsActive", chkIsActive.Checked ? 1 : 0);
                        cmd.ExecuteNonQuery();
                    }
                }
                MessageBox.Show("Thêm nhà cung cấp thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearFields(); // Xóa các trường nhập liệu
                LoadSuppliers(); // Tải lại danh sách nhà cung cấp
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi thêm nhà cung cấp: {ex.Message}", "Lỗi hệ thống", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Sửa nhà cung cấp
        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dataGridViewSuppliers.SelectedRows.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn một nhà cung cấp để sửa.", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Kiểm tra định dạng đầu vào
            string validationError;
            if (!ValidateInput(out validationError))
            {
                MessageBox.Show(validationError, "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Kiểm tra trùng lặp
            string supplierId = dataGridViewSuppliers.SelectedRows[0].Cells["SupplierID"].Value.ToString();
            string duplicateError;
            if (CheckDuplicates(supplierId, out duplicateError))
            {
                MessageBox.Show(duplicateError, "Lỗi trùng lặp", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Cập nhật thông tin nhà cung cấp
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = @"
                        UPDATE Suppliers SET 
                            Name = @Name, 
                            Phone = @Phone, 
                            Address = @Address, 
                            Email = @Email, 
                            IsActive = @IsActive, 
                            UpdatedAt = GETDATE()
                        WHERE SupplierID = @SupplierID";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@SupplierID", supplierId);
                        cmd.Parameters.AddWithValue("@Name", txtName.Text.Trim());
                        cmd.Parameters.AddWithValue("@Phone", txtPhone.Text.Trim());
                        cmd.Parameters.AddWithValue("@Address", string.IsNullOrWhiteSpace(txtAddress.Text) ? (object)DBNull.Value : txtAddress.Text.Trim());
                        cmd.Parameters.AddWithValue("@Email", txtEmail.Text.Trim());
                        cmd.Parameters.AddWithValue("@IsActive", chkIsActive.Checked ? 1 : 0);
                        cmd.ExecuteNonQuery();
                    }
                }
                MessageBox.Show("Cập nhật nhà cung cấp thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearFields(); // Xóa các trường nhập liệu
                LoadSuppliers(); // Tải lại danh sách nhà cung cấp
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi cập nhật nhà cung cấp: {ex.Message}", "Lỗi hệ thống", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Xóa nhà cung cấp
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dataGridViewSuppliers.SelectedRows.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn một nhà cung cấp để xóa.", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("Bạn có chắc chắn muốn xóa nhà cung cấp này? Hành động này không thể hoàn tác.", "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
                return;

            string supplierId = dataGridViewSuppliers.SelectedRows[0].Cells["SupplierID"].Value.ToString();
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    using (SqlTransaction transaction = conn.BeginTransaction())
                    {
                        try
                        {
                            // Kiểm tra xem nhà cung cấp có sản phẩm liên quan không
                            string checkQuery = "SELECT COUNT(*) FROM Products WHERE SupplierID = @SupplierID";
                            using (SqlCommand cmd = new SqlCommand(checkQuery, conn, transaction))
                            {
                                cmd.Parameters.AddWithValue("@SupplierID", supplierId);
                                int productCount = (int)cmd.ExecuteScalar();
                                if (productCount > 0)
                                {
                                    MessageBox.Show("Không thể xóa nhà cung cấp này vì vẫn còn sản phẩm liên quan.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                    return;
                                }
                            }

                            // Xóa nhà cung cấp
                            string deleteQuery = "DELETE FROM Suppliers WHERE SupplierID = @SupplierID";
                            using (SqlCommand cmd = new SqlCommand(deleteQuery, conn, transaction))
                            {
                                cmd.Parameters.AddWithValue("@SupplierID", supplierId);
                                cmd.ExecuteNonQuery();
                            }

                            transaction.Commit();
                            MessageBox.Show("Xóa nhà cung cấp thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            ClearFields(); // Xóa các trường nhập liệu
                            LoadSuppliers(); // Tải lại danh sách nhà cung cấp
                        }
                        catch (Exception ex)
                        {
                            transaction.Rollback();
                            MessageBox.Show($"Lỗi khi xóa nhà cung cấp: {ex.Message}", "Lỗi hệ thống", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi xóa nhà cung cấp: {ex.Message}", "Lỗi hệ thống", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Tìm kiếm nhà cung cấp
        private void btnSearch_Click(object sender, EventArgs e)
        {
            string searchText = txtSearch.Text.Trim();
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "SELECT SupplierID, Name, Phone, Address, Email, IsActive, CreatedAt, UpdatedAt FROM Suppliers WHERE Name LIKE @SearchText OR Phone LIKE @SearchText OR Email LIKE @SearchText ORDER BY CreatedAt DESC";
                    using (SqlDataAdapter da = new SqlDataAdapter(query, conn))
                    {
                        da.SelectCommand.Parameters.AddWithValue("@SearchText", "%" + searchText + "%");
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        dataGridViewSuppliers.DataSource = dt;
                        // Đặt lại tiêu đề cột
                        dataGridViewSuppliers.Columns["SupplierID"].HeaderText = "Mã NCC";
                        dataGridViewSuppliers.Columns["Name"].HeaderText = "Tên nhà cung cấp";
                        dataGridViewSuppliers.Columns["Phone"].HeaderText = "Số điện thoại";
                        dataGridViewSuppliers.Columns["Address"].HeaderText = "Địa chỉ";
                        dataGridViewSuppliers.Columns["Email"].HeaderText = "Email";
                        dataGridViewSuppliers.Columns["IsActive"].HeaderText = "Kích hoạt";
                        dataGridViewSuppliers.Columns["CreatedAt"].HeaderText = "Ngày tạo";
                        dataGridViewSuppliers.Columns["UpdatedAt"].HeaderText = "Ngày cập nhật";
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi tìm kiếm nhà cung cấp: {ex.Message}", "Lỗi hệ thống", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Cập nhật thông tin khi chọn dòng trong DataGridView
        private void dataGridViewSuppliers_SelectionChanged(object sender, EventArgs e)
        {
            if (dataGridViewSuppliers.SelectedRows.Count > 0)
            {
                try
                {
                    var selectedRow = dataGridViewSuppliers.SelectedRows[0];
                    txtName.Text = selectedRow.Cells["Name"].Value?.ToString() ?? "";
                    txtPhone.Text = selectedRow.Cells["Phone"].Value?.ToString() ?? "";
                    txtAddress.Text = selectedRow.Cells["Address"].Value?.ToString() ?? "";
                    txtEmail.Text = selectedRow.Cells["Email"].Value?.ToString() ?? "";
                    chkIsActive.Checked = selectedRow.Cells["IsActive"].Value != null && Convert.ToBoolean(selectedRow.Cells["IsActive"].Value);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Lỗi khi hiển thị thông tin nhà cung cấp: {ex.Message}", "Lỗi hệ thống", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                ClearFields();
            }
        }

        // Xóa các trường nhập liệu
        private void ClearFields()
        {
            txtName.Text = "";
            txtPhone.Text = "";
            txtAddress.Text = "";
            txtEmail.Text = "";
            chkIsActive.Checked = true;
            dataGridViewSuppliers.ClearSelection();
        }

        // Làm mới danh sách và trường nhập liệu
        private void btnRefresh_Click(object sender, EventArgs e)
        {
            ClearFields(); // Xóa các trường nhập liệu
            LoadSuppliers(); // Tải lại danh sách nhà cung cấp
            MessageBox.Show("Danh sách nhà cung cấp đã được làm mới.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}