using System;
using System.Data;
using System.Data.SqlClient;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using BCrypt.Net; // Thư viện BCrypt để mã hóa mật khẩu

namespace FruitStoreManagement
{
    public partial class UserManagementForm : Form
    {
        // Chuỗi kết nối tới cơ sở dữ liệu SQL Server
        private readonly string connectionString = "Server=LAPTOP-AJ15RKUT\\SQL;Database=FruitStoreDB;Trusted_Connection=True;";

        public UserManagementForm()
        {
            InitializeComponent(); // Khởi tạo các thành phần giao diện
            LoadRoles(); // Tải danh sách vai trò
            LoadCreatedByUsers(); // Tải danh sách người tạo
            LoadUsers(); // Tải danh sách người dùng
        }

        // Tải danh sách vai trò vào ComboBox
        private void LoadRoles()
        {
            cmbRole.Items.Clear();
            cmbRole.Items.AddRange(new object[] { "Admin", "Employee" });
            cmbRole.SelectedIndex = -1; // Không chọn vai trò mặc định
        }

        // Tải danh sách người dùng tạo (CreatedBy) vào ComboBox
        private void LoadCreatedByUsers()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "SELECT UserID, Username FROM Users WHERE IsActive = 1";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            cmbCreatedBy.Items.Clear();
                            cmbCreatedBy.Items.Add(new { UserID = (string)null, Username = "Không chọn" });
                            while (reader.Read())
                            {
                                cmbCreatedBy.Items.Add(new { UserID = reader["UserID"].ToString(), Username = reader["Username"].ToString() });
                            }
                        }
                    }
                    cmbCreatedBy.DisplayMember = "Username";
                    cmbCreatedBy.ValueMember = "UserID";
                    cmbCreatedBy.SelectedIndex = 0; // Mặc định chọn "Không chọn"
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi tải danh sách người tạo: {ex.Message}", "Lỗi hệ thống", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Tải danh sách người dùng vào DataGridView, sắp xếp theo CreatedAt giảm dần
        private void LoadUsers()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "SELECT UserID, Username, HashedPassword, Role, FullName, Email, PhoneNumber, HireDate, IsActive, LastLogin, CreatedAt, UpdatedAt, CreatedBy FROM Users ORDER BY CreatedAt DESC";
                    using (SqlDataAdapter adapter = new SqlDataAdapter(query, conn))
                    {
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);
                        dataGridViewUsers.DataSource = dt;
                        // Đặt tiêu đề cột
                        dataGridViewUsers.Columns["UserID"].HeaderText = "Mã người dùng";
                        dataGridViewUsers.Columns["Username"].HeaderText = "Tên đăng nhập";
                        dataGridViewUsers.Columns["HashedPassword"].HeaderText = "Mật khẩu";
                        dataGridViewUsers.Columns["HashedPassword"].Visible = false; // Ẩn cột mật khẩu
                        dataGridViewUsers.Columns["Role"].HeaderText = "Vai trò";
                        dataGridViewUsers.Columns["FullName"].HeaderText = "Họ và tên";
                        dataGridViewUsers.Columns["Email"].HeaderText = "Email";
                        dataGridViewUsers.Columns["PhoneNumber"].HeaderText = "Số điện thoại";
                        dataGridViewUsers.Columns["HireDate"].HeaderText = "Ngày tuyển dụng";
                        dataGridViewUsers.Columns["IsActive"].HeaderText = "Kích hoạt";
                        dataGridViewUsers.Columns["LastLogin"].HeaderText = "Lần đăng nhập cuối";
                        dataGridViewUsers.Columns["CreatedAt"].HeaderText = "Ngày tạo";
                        dataGridViewUsers.Columns["UpdatedAt"].HeaderText = "Ngày cập nhật";
                        dataGridViewUsers.Columns["CreatedBy"].HeaderText = "Người tạo";
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi tải danh sách người dùng: {ex.Message}", "Lỗi hệ thống", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Kiểm tra định dạng các trường đầu vào
        private bool ValidateInput(out string errorMessage)
        {
            errorMessage = "";
            bool isValid = true;

            // Lấy Username hiện tại khi sửa
            string currentUsername = dataGridViewUsers.SelectedRows.Count > 0 ?
                dataGridViewUsers.SelectedRows[0].Cells["Username"].Value?.ToString() : null;

            // Kiểm tra Username (chỉ khi thêm mới hoặc Username thay đổi)
            if (string.IsNullOrWhiteSpace(txtUsername.Text))
            {
                errorMessage += "Tên đăng nhập không được để trống.\n";
                isValid = false;
            }
            else if (currentUsername != txtUsername.Text.Trim() &&
                     !Regex.IsMatch(txtUsername.Text, @"^[a-zA-Z0-9_]{6,20}$"))
            {
                errorMessage += "Tên đăng nhập phải dài 6-20 ký tự, chỉ chứa chữ cái, số, dấu gạch dưới.\n";
                isValid = false;
            }

            // Kiểm tra Password (chỉ bắt buộc khi thêm mới hoặc khi sửa và có nhập mật khẩu)
            if (dataGridViewUsers.SelectedRows.Count == 0 && string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                errorMessage += "Mật khẩu không được để trống khi thêm mới.\n";
                isValid = false;
            }
            else if (!string.IsNullOrWhiteSpace(txtPassword.Text) &&
                     !Regex.IsMatch(txtPassword.Text, @"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[@$!%*?&])[A-Za-z\d@$!%*?&]{8,30}$"))
            {
                errorMessage += "Mật khẩu phải dài 8-30 ký tự, chứa ít nhất 1 chữ hoa, 1 chữ thường, 1 số, 1 ký tự đặc biệt (@$!%*?&).\n";
                isValid = false;
            }

            // Kiểm tra FullName
            if (string.IsNullOrWhiteSpace(txtFullName.Text))
            {
                errorMessage += "Họ tên không được để trống.\n";
                isValid = false;
            }
            else if (!Regex.IsMatch(txtFullName.Text, @"^[\p{L}\s]+$"))
            {
                errorMessage += "Họ tên chỉ được chứa chữ cái và khoảng trắng.\n";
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

            // Kiểm tra PhoneNumber
            if (!string.IsNullOrWhiteSpace(txtPhoneNumber.Text) &&
                !Regex.IsMatch(txtPhoneNumber.Text, @"^(?:\+84|0)(3|5|7|8|9)\d{8}$"))
            {
                errorMessage += "Số điện thoại phải hợp lệ (bắt đầu bằng +84 hoặc 0, 9 chữ số, đầu số 03, 05, 07, 08, 09).\n";
                isValid = false;
            }

            // Kiểm tra HireDate
            if (dtpHireDate.Value == dtpHireDate.MinDate || dtpHireDate.Value > DateTime.Now)
            {
                errorMessage += "Ngày tuyển dụng không hợp lệ (không được để trống hoặc trong tương lai).\n";
                isValid = false;
            }

            // Kiểm tra Role
            if (cmbRole.SelectedIndex == -1)
            {
                errorMessage += "Vui lòng chọn vai trò.\n";
                isValid = false;
            }

            return isValid;
        }

        // Kiểm tra tính duy nhất của Username, Email, PhoneNumber
        private bool CheckDuplicates(string currentUsername, out string errorMessage)
        {
            errorMessage = "";
            bool hasError = false;

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    // Kiểm tra Username (chỉ khi Username thay đổi)
                    if (currentUsername != txtUsername.Text.Trim())
                    {
                        string usernameQuery = "SELECT COUNT(*) FROM Users WHERE Username = @Username";
                        using (SqlCommand cmd = new SqlCommand(usernameQuery, conn))
                        {
                            cmd.Parameters.AddWithValue("@Username", txtUsername.Text.Trim());
                            if ((int)cmd.ExecuteScalar() > 0)
                            {
                                errorMessage += "Tên đăng nhập đã tồn tại.\n";
                                hasError = true;
                            }
                        }
                    }

                    // Kiểm tra Email
                    string emailQuery = "SELECT COUNT(*) FROM Users WHERE Email = @Email";
                    if (!string.IsNullOrEmpty(currentUsername)) emailQuery += " AND Username != @CurrentUsername";
                    using (SqlCommand cmd = new SqlCommand(emailQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@Email", txtEmail.Text.Trim());
                        if (!string.IsNullOrEmpty(currentUsername)) cmd.Parameters.AddWithValue("@CurrentUsername", currentUsername);
                        if ((int)cmd.ExecuteScalar() > 0)
                        {
                            errorMessage += "Email này đã tồn tại.\n";
                            hasError = true;
                        }
                    }

                    // Kiểm tra PhoneNumber
                    if (!string.IsNullOrWhiteSpace(txtPhoneNumber.Text))
                    {
                        string phoneQuery = "SELECT COUNT(*) FROM Users WHERE PhoneNumber = @PhoneNumber";
                        if (!string.IsNullOrEmpty(currentUsername)) phoneQuery += " AND Username != @CurrentUsername";
                        using (SqlCommand cmd = new SqlCommand(phoneQuery, conn))
                        {
                            cmd.Parameters.AddWithValue("@PhoneNumber", txtPhoneNumber.Text.Trim());
                            if (!string.IsNullOrEmpty(currentUsername)) cmd.Parameters.AddWithValue("@CurrentUsername", currentUsername);
                            if ((int)cmd.ExecuteScalar() > 0)
                            {
                                errorMessage += "Số điện thoại này đã tồn tại.\n";
                                hasError = true;
                            }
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

        // Thêm người dùng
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

            // Mã hóa mật khẩu bằng BCrypt
            string hashedPassword;
            try
            {
                hashedPassword = BCrypt.Net.BCrypt.HashPassword(txtPassword.Text.Trim());
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi mã hóa mật khẩu: {ex.Message}", "Lỗi hệ thống", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Thêm người dùng vào bảng Users
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = @"
                        INSERT INTO Users (Username, HashedPassword, Role, FullName, Email, PhoneNumber, HireDate, IsActive, CreatedBy, CreatedAt, UpdatedAt)
                        VALUES (@Username, @HashedPassword, @Role, @FullName, @Email, @PhoneNumber, @HireDate, @IsActive, @CreatedBy, GETDATE(), GETDATE())";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@Username", txtUsername.Text.Trim());
                        cmd.Parameters.AddWithValue("@HashedPassword", hashedPassword);
                        cmd.Parameters.AddWithValue("@Role", cmbRole.SelectedItem.ToString());
                        cmd.Parameters.AddWithValue("@FullName", txtFullName.Text.Trim());
                        cmd.Parameters.AddWithValue("@Email", txtEmail.Text.Trim());
                        cmd.Parameters.AddWithValue("@PhoneNumber", string.IsNullOrWhiteSpace(txtPhoneNumber.Text) ? (object)DBNull.Value : txtPhoneNumber.Text.Trim());
                        cmd.Parameters.AddWithValue("@HireDate", dtpHireDate.Value);
                        cmd.Parameters.AddWithValue("@IsActive", chkIsActive.Checked ? 1 : 0);
                        cmd.Parameters.AddWithValue("@CreatedBy", cmbCreatedBy.SelectedIndex > 0 ? cmbCreatedBy.SelectedValue : (object)DBNull.Value);
                        cmd.ExecuteNonQuery();
                    }
                }
                MessageBox.Show("Thêm người dùng thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadUsers(); // Tải lại danh sách người dùng
                ClearInputs(); // Xóa các trường nhập liệu
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi thêm người dùng: {ex.Message}", "Lỗi hệ thống", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Sửa thông tin người dùng
        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dataGridViewUsers.SelectedRows.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn một người dùng để sửa.", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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
            string currentUsername = dataGridViewUsers.SelectedRows[0].Cells["Username"].Value?.ToString();
            string duplicateError;
            if (CheckDuplicates(currentUsername, out duplicateError))
            {
                MessageBox.Show(duplicateError, "Lỗi trùng lặp", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    // Xây dựng truy vấn SQL động, chỉ cập nhật Username nếu nó thay đổi
                    string query = @"
                        UPDATE Users SET 
                            " + (currentUsername != txtUsername.Text.Trim() ? "Username = @Username, " : "") + @"
                            " + (string.IsNullOrWhiteSpace(txtPassword.Text) ? "" : "HashedPassword = @HashedPassword, ") + @"
                            Role = @Role, 
                            FullName = @FullName, 
                            Email = @Email, 
                            PhoneNumber = @PhoneNumber, 
                            HireDate = @HireDate, 
                            IsActive = @IsActive, 
                            CreatedBy = @CreatedBy, 
                            UpdatedAt = GETDATE()
                        WHERE Username = @CurrentUsername";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@CurrentUsername", currentUsername);
                        if (currentUsername != txtUsername.Text.Trim())
                        {
                            cmd.Parameters.AddWithValue("@Username", txtUsername.Text.Trim());
                        }
                        if (!string.IsNullOrWhiteSpace(txtPassword.Text))
                        {
                            string hashedPassword = BCrypt.Net.BCrypt.HashPassword(txtPassword.Text.Trim());
                            cmd.Parameters.AddWithValue("@HashedPassword", hashedPassword);
                        }
                        cmd.Parameters.AddWithValue("@Role", cmbRole.SelectedItem.ToString());
                        cmd.Parameters.AddWithValue("@FullName", txtFullName.Text.Trim());
                        cmd.Parameters.AddWithValue("@Email", txtEmail.Text.Trim());
                        cmd.Parameters.AddWithValue("@PhoneNumber", string.IsNullOrWhiteSpace(txtPhoneNumber.Text) ? (object)DBNull.Value : txtPhoneNumber.Text.Trim());
                        cmd.Parameters.AddWithValue("@HireDate", dtpHireDate.Value);
                        cmd.Parameters.AddWithValue("@IsActive", chkIsActive.Checked ? 1 : 0);
                        cmd.Parameters.AddWithValue("@CreatedBy", cmbCreatedBy.SelectedIndex > 0 ? cmbCreatedBy.SelectedValue : (object)DBNull.Value);
                        cmd.ExecuteNonQuery();
                    }
                }
                MessageBox.Show("Sửa thông tin người dùng thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadUsers(); // Tải lại danh sách người dùng
                ClearInputs(); // Xóa các trường nhập liệu
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi sửa thông tin người dùng: {ex.Message}", "Lỗi hệ thống", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Xóa người dùng
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dataGridViewUsers.SelectedRows.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn một người dùng để xóa.", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("Bạn có chắc chắn muốn xóa người dùng này?", "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
                return;

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    using (SqlTransaction transaction = conn.BeginTransaction())
                    {
                        try
                        {
                            string userId = dataGridViewUsers.SelectedRows[0].Cells["UserID"].Value?.ToString();
                            // Kiểm tra xem người dùng có liên quan đến đơn hàng hoặc giao dịch kho không
                            string checkQuery = "SELECT COUNT(*) FROM Orders WHERE UserID = @UserID UNION ALL SELECT COUNT(*) FROM InventoryTransactions WHERE UserID = @UserID";
                            using (SqlCommand cmd = new SqlCommand(checkQuery, conn, transaction))
                            {
                                cmd.Parameters.AddWithValue("@UserID", userId);
                                using (SqlDataReader reader = cmd.ExecuteReader())
                                {
                                    while (reader.Read())
                                    {
                                        if ((int)reader[0] > 0)
                                        {
                                            MessageBox.Show("Không thể xóa người dùng này vì đã có đơn hàng hoặc giao dịch kho liên quan.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                            return;
                                        }
                                    }
                                }
                            }

                            // Xóa người dùng
                            string deleteQuery = "DELETE FROM Users WHERE UserID = @UserID";
                            using (SqlCommand cmd = new SqlCommand(deleteQuery, conn, transaction))
                            {
                                cmd.Parameters.AddWithValue("@UserID", userId);
                                cmd.ExecuteNonQuery();
                            }

                            transaction.Commit();
                            MessageBox.Show("Xóa người dùng thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            LoadUsers(); // Tải lại danh sách người dùng
                            ClearInputs(); // Xóa các trường nhập liệu
                        }
                        catch (Exception ex)
                        {
                            transaction.Rollback();
                            MessageBox.Show($"Lỗi khi xóa người dùng: {ex.Message}", "Lỗi hệ thống", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi xóa người dùng: {ex.Message}", "Lỗi hệ thống", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Làm mới danh sách và trường nhập liệu
        private void btnRefresh_Click(object sender, EventArgs e)
        {
            ClearInputs(); // Xóa các trường nhập liệu
            LoadUsers(); // Tải lại danh sách người dùng
            MessageBox.Show("Danh sách người dùng đã được làm mới.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // Xóa các trường nhập liệu
        private void ClearInputs()
        {
            txtUsername.Text = "";
            txtPassword.Text = "";
            txtFullName.Text = "";
            txtEmail.Text = "";
            txtPhoneNumber.Text = "";
            dtpHireDate.Value = DateTime.Now;
            cmbRole.SelectedIndex = -1;
            chkIsActive.Checked = true;
            cmbCreatedBy.SelectedIndex = 0;
        }

        // Cập nhật thông tin khi chọn dòng trong DataGridView
        private void dataGridViewUsers_SelectionChanged(object sender, EventArgs e)
        {
            if (dataGridViewUsers.SelectedRows.Count > 0)
            {
                try
                {
                    DataGridViewRow row = dataGridViewUsers.SelectedRows[0];
                    txtUsername.Text = row.Cells["Username"].Value?.ToString() ?? "";
                    txtPassword.Text = ""; // Không hiển thị mật khẩu đã mã hóa
                    cmbRole.Text = row.Cells["Role"].Value?.ToString() ?? "";
                    txtFullName.Text = row.Cells["FullName"].Value?.ToString() ?? "";
                    txtEmail.Text = row.Cells["Email"].Value?.ToString() ?? "";
                    txtPhoneNumber.Text = row.Cells["PhoneNumber"].Value?.ToString() ?? "";
                    dtpHireDate.Value = row.Cells["HireDate"].Value != DBNull.Value ? Convert.ToDateTime(row.Cells["HireDate"].Value) : DateTime.Now;
                    chkIsActive.Checked = row.Cells["IsActive"].Value != DBNull.Value && Convert.ToBoolean(row.Cells["IsActive"].Value);
                    string createdBy = row.Cells["CreatedBy"].Value?.ToString();
                    if (!string.IsNullOrEmpty(createdBy))
                    {
                        foreach (var item in cmbCreatedBy.Items)
                        {
                            string userId = (item as dynamic)?.UserID;
                            if (userId == createdBy)
                            {
                                cmbCreatedBy.SelectedItem = item;
                                break;
                            }
                        }
                    }
                    else
                    {
                        cmbCreatedBy.SelectedIndex = 0;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Lỗi khi hiển thị thông tin người dùng: {ex.Message}", "Lỗi hệ thống", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                ClearInputs();
            }
        }
    }
}