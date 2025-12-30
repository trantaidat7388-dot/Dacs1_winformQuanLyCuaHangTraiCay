using System;
using System.Data;
using System.Data.SqlClient;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace FruitStoreManagement
{
    public partial class CustomerManagementForm : Form
    {
        // Chuỗi kết nối đến cơ sở dữ liệu SQL Server
        private readonly string connectionString = "Server=LAPTOP-AJ15RKUT\\SQL;Database=FruitStoreDB;Trusted_Connection=True;";

        // Hàm khởi tạo form
        public CustomerManagementForm()
        {
            InitializeComponent(); // Khởi tạo các thành phần giao diện
            LoadCustomers(); // Tải danh sách khách hàng khi mở form
            chkIsActive.Checked = true; // Đặt mặc định checkbox "Kích hoạt" là true
        }

        // Tải danh sách khách hàng từ cơ sở dữ liệu, sắp xếp theo thời gian tạo giảm dần
        private void LoadCustomers()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open(); // Mở kết nối đến cơ sở dữ liệu
                    // Câu truy vấn lấy toàn bộ thông tin khách hàng
                    string query = "SELECT CustomerID, Name, Phone, Address, Email, IsActive, CreatedAt, UpdatedAt FROM Customers ORDER BY CreatedAt DESC";
                    using (SqlDataAdapter da = new SqlDataAdapter(query, conn))
                    {
                        DataTable dt = new DataTable(); // Tạo DataTable để lưu dữ liệu
                        da.Fill(dt); // Đổ dữ liệu từ truy vấn vào DataTable
                        dataGridViewCustomers.DataSource = dt; // Gán DataTable làm nguồn dữ liệu cho DataGridView
                        // Đặt tiêu đề cho các cột hiển thị
                        dataGridViewCustomers.Columns["CustomerID"].HeaderText = "Mã KH";
                        dataGridViewCustomers.Columns["Name"].HeaderText = "Tên khách hàng";
                        dataGridViewCustomers.Columns["Phone"].HeaderText = "Số điện thoại";
                        dataGridViewCustomers.Columns["Address"].HeaderText = "Địa chỉ";
                        dataGridViewCustomers.Columns["Email"].HeaderText = "Email";
                        dataGridViewCustomers.Columns["IsActive"].HeaderText = "Kích hoạt";
                        dataGridViewCustomers.Columns["CreatedAt"].HeaderText = "Ngày tạo";
                        dataGridViewCustomers.Columns["UpdatedAt"].HeaderText = "Ngày cập nhật";
                        // Thông báo nếu không có khách hàng
                        if (dt.Rows.Count == 0)
                        {
                            MessageBox.Show("Không có khách hàng nào trong danh sách.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // Hiển thị thông báo lỗi nếu có sự cố khi tải dữ liệu
                MessageBox.Show($"Lỗi khi tải danh sách khách hàng: {ex.Message}", "Lỗi hệ thống", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Kiểm tra định dạng dữ liệu đầu vào
        private bool ValidateInput(out string errorMessage)
        {
            errorMessage = ""; // Chuỗi lưu thông báo lỗi
            bool isValid = true; // Biến kiểm tra tính hợp lệ

            // Kiểm tra tên khách hàng
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                errorMessage += "Tên khách hàng không được để trống.\n";
                isValid = false;
            }
            else if (!Regex.IsMatch(txtName.Text, @"^[\p{L}\s]+$"))
            {
                errorMessage += "Tên khách hàng chỉ được chứa chữ cái và khoảng trắng.\n";
                isValid = false;
            }

            // Kiểm tra số điện thoại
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

            // Kiểm tra email (nếu có)
            if (!string.IsNullOrWhiteSpace(txtEmail.Text) && !Regex.IsMatch(txtEmail.Text, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            {
                errorMessage += "Email không đúng định dạng.\n";
                isValid = false;
            }

            // Kiểm tra địa chỉ (nếu có)
            if (!string.IsNullOrWhiteSpace(txtAddress.Text) && !Regex.IsMatch(txtAddress.Text, @"^[\p{L}\s\d.,/-]+$"))
            {
                errorMessage += "Địa chỉ chỉ được chứa chữ cái, số, khoảng trắng, dấu chấm, dấu phẩy, dấu gạch chéo, dấu gạch ngang.\n";
                isValid = false;
            }

            return isValid; // Trả về kết quả kiểm tra
        }

        // Kiểm tra số điện thoại và email có bị trùng lặp không
        private bool CheckDuplicates(string customerId, out string errorMessage)
        {
            errorMessage = ""; // Chuỗi lưu thông báo lỗi
            bool hasError = false; // Biến kiểm tra lỗi

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open(); // Mở kết nối đến cơ sở dữ liệu
                    // Kiểm tra số điện thoại
                    string phoneQuery = "SELECT COUNT(*) FROM Customers WHERE Phone = @Phone";
                    if (!string.IsNullOrEmpty(customerId)) phoneQuery += " AND CustomerID != @CustomerID";
                    using (SqlCommand cmd = new SqlCommand(phoneQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@Phone", txtPhone.Text.Trim());
                        if (!string.IsNullOrEmpty(customerId)) cmd.Parameters.AddWithValue("@CustomerID", customerId);
                        if ((int)cmd.ExecuteScalar() > 0)
                        {
                            errorMessage += "Số điện thoại này đã tồn tại.\n";
                            hasError = true;
                        }
                    }

                    // Kiểm tra email (nếu có)
                    if (!string.IsNullOrWhiteSpace(txtEmail.Text))
                    {
                        string emailQuery = "SELECT COUNT(*) FROM Customers WHERE Email = @Email";
                        if (!string.IsNullOrEmpty(customerId)) emailQuery += " AND CustomerID != @CustomerID";
                        using (SqlCommand cmd = new SqlCommand(emailQuery, conn))
                        {
                            cmd.Parameters.AddWithValue("@Email", txtEmail.Text.Trim());
                            if (!string.IsNullOrEmpty(customerId)) cmd.Parameters.AddWithValue("@CustomerID", customerId);
                            if ((int)cmd.ExecuteScalar() > 0)
                            {
                                errorMessage += "Email này đã tồn tại.\n";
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

            return hasError; // Trả về true nếu có lỗi trùng lặp
        }

        // Xử lý sự kiện khi nhấn nút Thêm khách hàng
        private void btnAdd_Click(object sender, EventArgs e)
        {
            // Kiểm tra định dạng đầu vào
            string validationError;
            if (!ValidateInput(out validationError))
            {
                MessageBox.Show(validationError, "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Kiểm tra trùng lặp số điện thoại và email
            string duplicateError;
            if (CheckDuplicates(null, out duplicateError))
            {
                MessageBox.Show(duplicateError, "Lỗi trùng lặp", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Thêm khách hàng vào cơ sở dữ liệu
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open(); // Mở kết nối
                    // Câu lệnh SQL thêm khách hàng
                    string query = @"
                        INSERT INTO Customers (Name, Phone, Address, Email, IsActive, CreatedAt, UpdatedAt)
                        VALUES (@Name, @Phone, @Address, @Email, @IsActive, GETDATE(), GETDATE())";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        // Thêm các tham số để tránh SQL Injection
                        cmd.Parameters.AddWithValue("@Name", txtName.Text.Trim());
                        cmd.Parameters.AddWithValue("@Phone", txtPhone.Text.Trim());
                        cmd.Parameters.AddWithValue("@Address", string.IsNullOrWhiteSpace(txtAddress.Text) ? (object)DBNull.Value : txtAddress.Text.Trim());
                        cmd.Parameters.AddWithValue("@Email", string.IsNullOrWhiteSpace(txtEmail.Text) ? (object)DBNull.Value : txtEmail.Text.Trim());
                        cmd.Parameters.AddWithValue("@IsActive", chkIsActive.Checked ? 1 : 0);
                        cmd.ExecuteNonQuery(); // Thực thi câu lệnh
                    }
                }
                MessageBox.Show("Thêm khách hàng thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearFields(); // Xóa các trường nhập liệu
                LoadCustomers(); // Tải lại danh sách khách hàng
            }
            catch (Exception ex)
            {
                // Hiển thị thông báo lỗi nếu có sự cố
                MessageBox.Show($"Lỗi khi thêm khách hàng: {ex.Message}", "Lỗi hệ thống", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Xử lý sự kiện khi nhấn nút Sửa khách hàng
        private void btnEdit_Click(object sender, EventArgs e)
        {
            // Kiểm tra xem có dòng nào được chọn trong DataGridView không
            if (dataGridViewCustomers.SelectedRows.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn một khách hàng để sửa.", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Kiểm tra định dạng đầu vào
            string validationError;
            if (!ValidateInput(out validationError))
            {
                MessageBox.Show(validationError, "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Lấy CustomerID của khách hàng được chọn
            string customerId = dataGridViewCustomers.SelectedRows[0].Cells["CustomerID"].Value.ToString();
            // Kiểm tra trùng lặp số điện thoại và email
            string duplicateError;
            if (CheckDuplicates(customerId, out duplicateError))
            {
                MessageBox.Show(duplicateError, "Lỗi trùng lặp", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Cập nhật thông tin khách hàng trong cơ sở dữ liệu
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open(); // Mở kết nối
                    // Câu lệnh SQL cập nhật khách hàng
                    string query = @"
                        UPDATE Customers SET 
                            Name = @Name, 
                            Phone = @Phone, 
                            Address = @Address, 
                            Email = @Email, 
                            IsActive = @IsActive, 
                            UpdatedAt = GETDATE()
                        WHERE CustomerID = @CustomerID";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        // Thêm các tham số
                        cmd.Parameters.AddWithValue("@CustomerID", customerId);
                        cmd.Parameters.AddWithValue("@Name", txtName.Text.Trim());
                        cmd.Parameters.AddWithValue("@Phone", txtPhone.Text.Trim());
                        cmd.Parameters.AddWithValue("@Address", string.IsNullOrWhiteSpace(txtAddress.Text) ? (object)DBNull.Value : txtAddress.Text.Trim());
                        cmd.Parameters.AddWithValue("@Email", string.IsNullOrWhiteSpace(txtEmail.Text) ? (object)DBNull.Value : txtEmail.Text.Trim());
                        cmd.Parameters.AddWithValue("@IsActive", chkIsActive.Checked ? 1 : 0);
                        cmd.ExecuteNonQuery(); // Thực thi câu lệnh
                    }
                }
                MessageBox.Show("Sửa khách hàng thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearFields(); // Xóa các trường nhập liệu
                LoadCustomers(); // Tải lại danh sách khách hàng
            }
            catch (Exception ex)
            {
                // Hiển thị thông báo lỗi nếu có sự cố
                MessageBox.Show($"Lỗi khi sửa khách hàng: {ex.Message}", "Lỗi hệ thống", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Xử lý sự kiện khi nhấn nút Xóa khách hàng
        private void btnDelete_Click(object sender, EventArgs e)
        {
            // Kiểm tra xem có dòng nào được chọn trong DataGridView không
            if (dataGridViewCustomers.SelectedRows.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn một khách hàng để xóa.", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Xác nhận trước khi xóa
            if (MessageBox.Show("Bạn có chắc chắn muốn xóa khách hàng này?", "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
                return;

            // Lấy CustomerID của khách hàng được chọn
            string customerId = dataGridViewCustomers.SelectedRows[0].Cells["CustomerID"].Value.ToString();
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open(); // Mở kết nối
                    using (SqlTransaction transaction = conn.BeginTransaction()) // Sử dụng transaction để đảm bảo tính toàn vẹn
                    {
                        try
                        {
                            // Kiểm tra xem khách hàng có đơn hàng liên kết không
                            string checkQuery = "SELECT COUNT(*) FROM Orders WHERE CustomerID = @CustomerID";
                            using (SqlCommand cmd = new SqlCommand(checkQuery, conn, transaction))
                            {
                                cmd.Parameters.AddWithValue("@CustomerID", customerId);
                                if ((int)cmd.ExecuteScalar() > 0)
                                {
                                    MessageBox.Show("Không thể xóa khách hàng này vì có đơn hàng liên kết.", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                    return;
                                }
                            }

                            // Xóa khách hàng khỏi cơ sở dữ liệu
                            string query = "DELETE FROM Customers WHERE CustomerID = @CustomerID";
                            using (SqlCommand cmd = new SqlCommand(query, conn, transaction))
                            {
                                cmd.Parameters.AddWithValue("@CustomerID", customerId);
                                cmd.ExecuteNonQuery(); // Thực thi câu lệnh
                            }

                            transaction.Commit(); // Xác nhận transaction
                            MessageBox.Show("Xóa khách hàng thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            ClearFields(); // Xóa các trường nhập liệu
                            LoadCustomers(); // Tải lại danh sách khách hàng
                        }
                        catch (Exception ex)
                        {
                            transaction.Rollback(); // Hủy transaction nếu có lỗi
                            MessageBox.Show($"Lỗi khi xóa khách hàng: {ex.Message}", "Lỗi hệ thống", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // Hiển thị thông báo lỗi nếu có sự cố
                MessageBox.Show($"Lỗi khi xóa khách hàng: {ex.Message}", "Lỗi hệ thống", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Xử lý sự kiện khi nhấn nút Tìm kiếm khách hàng
        private void btnSearch_Click(object sender, EventArgs e)
        {
            string searchText = txtSearch.Text.Trim(); // Lấy nội dung tìm kiếm
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open(); // Mở kết nối
                    // Câu truy vấn tìm kiếm theo tên, số điện thoại hoặc email
                    string query = "SELECT CustomerID, Name, Phone, Address, Email, IsActive, CreatedAt, UpdatedAt FROM Customers WHERE Name LIKE @SearchText OR Phone LIKE @SearchText OR Email LIKE @SearchText ORDER BY CreatedAt DESC";
                    using (SqlDataAdapter da = new SqlDataAdapter(query, conn))
                    {
                        da.SelectCommand.Parameters.AddWithValue("@SearchText", "%" + searchText + "%");
                        DataTable dt = new DataTable(); // Tạo DataTable để lưu kết quả
                        da.Fill(dt); // Đổ dữ liệu vào DataTable
                        dataGridViewCustomers.DataSource = dt; // Gán dữ liệu cho DataGridView
                        // Đặt tiêu đề cột
                        dataGridViewCustomers.Columns["CustomerID"].HeaderText = "Mã KH";
                        dataGridViewCustomers.Columns["Name"].HeaderText = "Tên khách hàng";
                        dataGridViewCustomers.Columns["Phone"].HeaderText = "Số điện thoại";
                        dataGridViewCustomers.Columns["Address"].HeaderText = "Địa chỉ";
                        dataGridViewCustomers.Columns["Email"].HeaderText = "Email";
                        dataGridViewCustomers.Columns["IsActive"].HeaderText = "Kích hoạt";
                        dataGridViewCustomers.Columns["CreatedAt"].HeaderText = "Ngày tạo";
                        dataGridViewCustomers.Columns["UpdatedAt"].HeaderText = "Ngày cập nhật";
                        // Thông báo số lượng kết quả tìm kiếm
                        MessageBox.Show($"Tìm thấy {dt.Rows.Count} khách hàng phù hợp.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                // Hiển thị thông báo lỗi nếu có sự cố
                MessageBox.Show($"Lỗi khi tìm kiếm khách hàng: {ex.Message}", "Lỗi hệ thống", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Cập nhật thông tin vào các ô nhập liệu khi chọn một dòng trong DataGridView
        private void dataGridViewCustomers_SelectionChanged(object sender, EventArgs e)
        {
            if (dataGridViewCustomers.SelectedRows.Count > 0)
            {
                try
                {
                    var row = dataGridViewCustomers.SelectedRows[0]; // Lấy dòng được chọn
                    // Hiển thị thông tin khách hàng vào các ô nhập liệu
                    txtName.Text = row.Cells["Name"].Value?.ToString() ?? "";
                    txtPhone.Text = row.Cells["Phone"].Value?.ToString() ?? "";
                    txtAddress.Text = row.Cells["Address"].Value?.ToString() ?? "";
                    txtEmail.Text = row.Cells["Email"].Value?.ToString() ?? "";
                    chkIsActive.Checked = row.Cells["IsActive"].Value != null && Convert.ToBoolean(row.Cells["IsActive"].Value);
                }
                catch (Exception ex)
                {
                    // Hiển thị thông báo lỗi nếu có sự cố
                    MessageBox.Show($"Lỗi khi hiển thị thông tin khách hàng: {ex.Message}", "Lỗi hệ thống", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                ClearFields(); // Xóa các trường nhập liệu nếu không có dòng nào được chọn
            }
        }

        // Xóa nội dung các trường nhập liệu
        private void ClearFields()
        {
            txtName.Text = ""; // Xóa ô tên
            txtPhone.Text = ""; // Xóa ô số điện thoại
            txtAddress.Text = ""; // Xóa ô địa chỉ
            txtEmail.Text = ""; // Xóa ô email
            chkIsActive.Checked = true; // Đặt lại checkbox "Kích hoạt"
            dataGridViewCustomers.ClearSelection(); // Bỏ chọn dòng trong DataGridView
        }

        // Xử lý sự kiện khi form được tải
        private void CustomerManagementForm_Load(object sender, EventArgs e)
        {
            LoadCustomers(); // Tải danh sách khách hàng khi form được tải
        }

        // Sự kiện không sử dụng (để lại để tương thích thiết kế)
        private void dataGridViewCustomers_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            // Không thực hiện hành động nào
        }
    }
}