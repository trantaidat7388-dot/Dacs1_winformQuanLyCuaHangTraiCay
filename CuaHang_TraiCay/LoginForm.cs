using System;
using System.Data.SqlClient;
using System.Windows.Forms;
using BCrypt.Net;

namespace FruitStoreManagement
{
    public partial class LoginForm : Form
    {
        // Chuỗi kết nối CSDL
        private string connectionString = "Server=LAPTOP-AJ15RKUT\\SQL;Database=FruitStoreDB;Trusted_Connection=True;";

        // Khởi tạo form
        public LoginForm()
        {
            InitializeComponent(); // Tạo giao diện
            // Gán sự kiện KeyDown
            txtUsername.KeyDown += new KeyEventHandler(txtUsername_KeyDown);
            txtPassword.KeyDown += new KeyEventHandler(txtPassword_KeyDown);
        }

        // Nhấn Enter/Down trong txtUsername chuyển focus sang txtPassword
        private void txtUsername_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter || e.KeyCode == Keys.Down)
            {
                e.SuppressKeyPress = true; // Tắt tiếng beep
                txtPassword.Focus();
            }
        }

        // Nhấn Enter/Down trong txtPassword kích hoạt đăng nhập
        private void txtPassword_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter || e.KeyCode == Keys.Down)
            {
                e.SuppressKeyPress = true; // Tắt tiếng beep
                btnLogin_Click(sender, e);
            }
        }

        // Xử lý đăng nhập
        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            Console.WriteLine($"Tên: {username}, Mật khẩu: {password}"); // Gỡ lỗi

            // Kiểm tra dữ liệu
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Nhập tên và mật khẩu.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open(); // Mở kết nối CSDL
                    // Truy vấn thông tin người dùng
                    string query = "SELECT UserID, Role, FullName, HashedPassword FROM Users WHERE Username = @Username AND IsActive = 1";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@Username", username);
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read()) // Tìm thấy tài khoản
                            {
                                string userId = reader["UserID"].ToString();
                                string role = reader["Role"].ToString();
                                string fullName = reader["FullName"].ToString();
                                string hashedPassword = reader["HashedPassword"].ToString();

                                Console.WriteLine($"Tài khoản: {username}, Mật khẩu mã hóa: {hashedPassword}"); // Gỡ lỗi

                                // Kiểm tra mật khẩu
                                if (BCrypt.Net.BCrypt.Verify(password, hashedPassword))
                                {
                                    Console.WriteLine("Mật khẩu khớp!"); // Gỡ lỗi
                                    reader.Close();
                                    // Cập nhật thời gian đăng nhập
                                    string updateQuery = "UPDATE Users SET LastLogin = GETDATE() WHERE UserID = @UserID";
                                    using (SqlCommand updateCmd = new SqlCommand(updateQuery, conn))
                                    {
                                        updateCmd.Parameters.AddWithValue("@UserID", userId);
                                        updateCmd.ExecuteNonQuery();
                                    }

                                    // Mở form theo vai trò
                                    if (role == "Admin")
                                    {
                                        new AdminMainForm(userId).Show();
                                    }
                                    else if (role == "Employee")
                                    {
                                        new EmployeeMainForm(userId).Show();
                                    }
                                    this.Hide(); // Ẩn form đăng nhập
                                }
                                else
                                {
                                    Console.WriteLine("Mật khẩu sai!"); // Gỡ lỗi
                                    MessageBox.Show("Tên hoặc mật khẩu sai.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                }
                            }
                            else
                            {
                                Console.WriteLine("Tài khoản không tồn tại hoặc bị khóa."); // Gỡ lỗi
                                MessageBox.Show("Tài khoản không tồn tại hoặc bị khóa.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // Hiển thị lỗi hệ thống
                MessageBox.Show($"Lỗi đăng nhập: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Console.WriteLine($"Lỗi: {ex.Message}\n{ex.StackTrace}"); // Gỡ lỗi
            }
        }

        // Thoát ứng dụng
        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}