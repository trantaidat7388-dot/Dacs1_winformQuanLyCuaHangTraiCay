using System;
using System.Data.SqlClient;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using BCrypt.Net; // Sử dụng BCrypt.Net-Next để mã hóa mật khẩu

namespace FruitStoreManagement
{
    public partial class PersonalAccountManagementForm : Form
    {
        // Chuỗi kết nối đến cơ sở dữ liệu SQL Server
        private readonly string connectionString = "Server=LAPTOP-AJ15RKUT\\SQL;Database=FruitStoreDB;Trusted_Connection=True;";
        // ID nhân viên đang đăng nhập
        private readonly string loggedInUserId;

        // Hàm khởi tạo form quản lý tài khoản cá nhân
        public PersonalAccountManagementForm(string userId)
        {
            // Kiểm tra UserID hợp lệ
            if (string.IsNullOrWhiteSpace(userId) || !userId.StartsWith("U"))
            {
                throw new ArgumentException("ID người dùng không hợp lệ.", nameof(userId));
            }
            InitializeComponent(); // Khởi tạo các thành phần giao diện
            loggedInUserId = userId; // Lưu ID người dùng
            txtUsername.Enabled = false; // Vô hiệu hóa trường Username
            LoadUserProfile(); // Tải thông tin cá nhân
        }

        // Tải thông tin cá nhân từ cơ sở dữ liệu
        private void LoadUserProfile()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open(); // Mở kết nối
                    Console.WriteLine($"Đã mở kết nối SQL cho UserID: {loggedInUserId}");
                    // Truy vấn thông tin người dùng
                    string query = "SELECT Username, FullName, Email, PhoneNumber FROM Users WHERE UserID = @UserID";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@UserID", loggedInUserId);
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                txtUsername.Text = reader["Username"]?.ToString() ?? "";
                                txtFullName.Text = reader["FullName"]?.ToString() ?? "";
                                txtEmail.Text = reader["Email"]?.ToString() ?? "";
                                txtPhoneNumber.Text = reader["PhoneNumber"] != DBNull.Value ? reader["PhoneNumber"].ToString() : "";
                                Console.WriteLine($"Tải thông tin hồ sơ thành công cho UserID: {loggedInUserId}, Username: {txtUsername.Text}");
                            }
                            else
                            {
                                Console.WriteLine($"Không tìm thấy thông tin người dùng cho UserID: {loggedInUserId}");
                                MessageBox.Show("Không tìm thấy thông tin người dùng.", "Lỗi hệ thống", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // Ghi log và hiển thị lỗi nếu có vấn đề
                Console.WriteLine($"Lỗi khi tải thông tin cá nhân: {ex.Message}\n{ex.StackTrace}");
                MessageBox.Show($"Lỗi khi tải thông tin cá nhân: {ex.Message}", "Lỗi hệ thống", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Kiểm tra định dạng đầu vào cho thông tin cá nhân
        private bool ValidateProfileInput(out string errorMessage)
        {
            errorMessage = "";
            bool isValid = true;

            // Kiểm tra Họ và tên
            if (string.IsNullOrWhiteSpace(txtFullName.Text))
            {
                errorMessage += "Họ và tên không được để trống.\n";
                isValid = false;
            }
            else if (!Regex.IsMatch(txtFullName.Text, @"^[\p{L}\s]+$"))
            {
                errorMessage += "Họ và tên chỉ được chứa chữ cái và khoảng trắng.\n";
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

            // Kiểm tra Số điện thoại
            if (!string.IsNullOrWhiteSpace(txtPhoneNumber.Text) && !Regex.IsMatch(txtPhoneNumber.Text, @"^(?:\+84|0)(3|5|7|8|9)\d{8}$"))
            {
                errorMessage += "Số điện thoại phải hợp lệ (bắt đầu bằng +84 hoặc 0, 9 chữ số, đầu số 03, 05, 07, 08, 09).\n";
                isValid = false;
            }

            if (!isValid)
            {
                Console.WriteLine($"Lỗi xác thực hồ sơ: {errorMessage}");
            }

            return isValid;
        }

        // Kiểm tra định dạng đầu vào cho đổi mật khẩu
        private bool ValidatePasswordInput(out string errorMessage)
        {
            errorMessage = "";
            bool isValid = true;

            // Kiểm tra Mật khẩu hiện tại
            if (string.IsNullOrWhiteSpace(txtCurrentPassword.Text))
            {
                errorMessage += "Mật khẩu hiện tại không được để trống.\n";
                isValid = false;
            }

            // Kiểm tra Mật khẩu mới
            if (string.IsNullOrWhiteSpace(txtNewPassword.Text))
            {
                errorMessage += "Mật khẩu mới không được để trống.\n";
                isValid = false;
            }
            else
            {
                Console.WriteLine($"Mật khẩu mới nhập vào: {txtNewPassword.Text}, Độ dài: {txtNewPassword.Text.Length}");
                if (!Regex.IsMatch(txtNewPassword.Text, @"^(?=.*[A-Za-z])(?=.*\d).{8,}$"))
                {
                    errorMessage += "Mật khẩu mới phải có ít nhất 8 ký tự, chứa cả chữ cái và số.\n";
                    isValid = false;
                }
            }

            // Kiểm tra Xác nhận mật khẩu
            if (string.IsNullOrWhiteSpace(txtConfirmPassword.Text))
            {
                errorMessage += "Xác nhận mật khẩu không được để trống.\n";
                isValid = false;
            }
            else if (txtNewPassword.Text != txtConfirmPassword.Text)
            {
                errorMessage += "Mật khẩu mới và xác nhận mật khẩu không khớp.\n";
                isValid = false;
            }

            if (!isValid)
            {
                Console.WriteLine($"Lỗi xác thực mật khẩu: {errorMessage}");
            }

            return isValid;
        }

        // Kiểm tra trùng lặp Email và PhoneNumber
        private bool CheckDuplicates(out string errorMessage)
        {
            errorMessage = "";
            bool hasError = false;

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open(); // Mở kết nối
                    Console.WriteLine("Đã mở kết nối SQL để kiểm tra trùng lặp");
                    // Kiểm tra Email
                    string emailQuery = "SELECT COUNT(*) FROM Users WHERE Email = @Email AND UserID != @UserID";
                    using (SqlCommand cmd = new SqlCommand(emailQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@Email", txtEmail.Text.Trim());
                        cmd.Parameters.AddWithValue("@UserID", loggedInUserId);
                        if ((int)cmd.ExecuteScalar() > 0)
                        {
                            errorMessage += "Email này đã tồn tại.\n";
                            hasError = true;
                        }
                    }

                    // Kiểm tra Số điện thoại
                    if (!string.IsNullOrWhiteSpace(txtPhoneNumber.Text))
                    {
                        string phoneQuery = "SELECT COUNT(*) FROM Users WHERE PhoneNumber = @PhoneNumber AND UserID != @UserID";
                        using (SqlCommand cmd = new SqlCommand(phoneQuery, conn))
                        {
                            cmd.Parameters.AddWithValue("@PhoneNumber", txtPhoneNumber.Text.Trim());
                            cmd.Parameters.AddWithValue("@UserID", loggedInUserId);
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
                // Ghi log và trả về lỗi nếu có vấn đề
                errorMessage = $"Lỗi khi kiểm tra trùng lặp: {ex.Message}\n";
                hasError = true;
                Console.WriteLine($"Lỗi kiểm tra trùng lặp: {ex.Message}\n{ex.StackTrace}");
            }

            if (hasError)
            {
                Console.WriteLine($"Lỗi trùng lặp: {errorMessage}");
            }

            return hasError;
        }

        // Xử lý sự kiện khi nhấn nút Cập nhật thông tin cá nhân
        private void btnUpdateProfile_Click(object sender, EventArgs e)
        {
            // Kiểm tra định dạng đầu vào
            string validationError;
            if (!ValidateProfileInput(out validationError))
            {
                MessageBox.Show(validationError, "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Kiểm tra trùng lặp Email và PhoneNumber
            string duplicateError;
            if (CheckDuplicates(out duplicateError))
            {
                MessageBox.Show(duplicateError, "Lỗi trùng lặp", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Cập nhật thông tin vào cơ sở dữ liệu
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open(); // Mở kết nối
                    Console.WriteLine($"Đã mở kết nối SQL để cập nhật hồ sơ cho UserID: {loggedInUserId}");
                    // Câu lệnh SQL cập nhật thông tin
                    string query = @"
                        UPDATE Users 
                        SET FullName = @FullName, 
                            Email = @Email, 
                            PhoneNumber = @PhoneNumber, 
                            UpdatedAt = GETDATE() 
                        WHERE UserID = @UserID";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@UserID", loggedInUserId);
                        cmd.Parameters.AddWithValue("@FullName", txtFullName.Text.Trim());
                        cmd.Parameters.AddWithValue("@Email", txtEmail.Text.Trim());
                        cmd.Parameters.AddWithValue("@PhoneNumber", string.IsNullOrWhiteSpace(txtPhoneNumber.Text) ? (object)DBNull.Value : txtPhoneNumber.Text.Trim());
                        int rowsAffected = cmd.ExecuteNonQuery();
                        Console.WriteLine($"Cập nhật hồ sơ cho UserID {loggedInUserId}: {rowsAffected} hàng bị ảnh hưởng.");
                    }
                }
                MessageBox.Show("Cập nhật thông tin cá nhân thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadUserProfile(); // Tải lại thông tin sau khi cập nhật
            }
            catch (Exception ex)
            {
                // Ghi log và hiển thị lỗi nếu có vấn đề
                Console.WriteLine($"Lỗi khi cập nhật thông tin: {ex.Message}\n{ex.StackTrace}");
                MessageBox.Show($"Lỗi khi cập nhật thông tin: {ex.Message}", "Lỗi hệ thống", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Xử lý sự kiện khi nhấn nút Đổi mật khẩu
        private void btnChangePassword_Click(object sender, EventArgs e)
        {
            // Kiểm tra định dạng đầu vào
            string validationError;
            if (!ValidatePasswordInput(out validationError))
            {
                MessageBox.Show(validationError, "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open(); // Mở kết nối
                    Console.WriteLine($"Đã mở kết nối SQL để đổi mật khẩu cho UserID: {loggedInUserId}");
                    // Kiểm tra mật khẩu hiện tại
                    string verifyQuery = "SELECT HashedPassword FROM Users WHERE UserID = @UserID";
                    using (SqlCommand verifyCmd = new SqlCommand(verifyQuery, conn))
                    {
                        verifyCmd.Parameters.AddWithValue("@UserID", loggedInUserId);
                        string storedHashedPassword = verifyCmd.ExecuteScalar()?.ToString();

                        if (string.IsNullOrEmpty(storedHashedPassword))
                        {
                            Console.WriteLine($"Không tìm thấy thông tin người dùng cho UserID: {loggedInUserId}");
                            MessageBox.Show("Không tìm thấy thông tin người dùng.", "Lỗi hệ thống", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }

                        // Xác minh mật khẩu hiện tại bằng BCrypt
                        Console.WriteLine($"Đang xác minh mật khẩu hiện tại (plaintext) cho UserID: {loggedInUserId}");
                        bool isPasswordValid = BCrypt.Net.BCrypt.Verify(txtCurrentPassword.Text, storedHashedPassword);
                        Console.WriteLine($"Kết quả xác minh mật khẩu hiện tại: {isPasswordValid}");
                        if (!isPasswordValid)
                        {
                            MessageBox.Show("Mật khẩu hiện tại không đúng.", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }
                    }

                    // Mã hóa và cập nhật mật khẩu mới
                    string newHashedPassword = BCrypt.Net.BCrypt.HashPassword(txtNewPassword.Text);
                    Console.WriteLine($"Mật khẩu mới (plaintext): {txtNewPassword.Text}");
                    Console.WriteLine($"Mật khẩu mới đã mã hóa (BCrypt): {newHashedPassword}");
                    string updateQuery = "UPDATE Users SET HashedPassword = @NewPassword, UpdatedAt = GETDATE() WHERE UserID = @UserID";
                    using (SqlCommand updateCmd = new SqlCommand(updateQuery, conn))
                    {
                        updateCmd.Parameters.AddWithValue("@UserID", loggedInUserId);
                        updateCmd.Parameters.AddWithValue("@NewPassword", newHashedPassword);
                        int rowsAffected = updateCmd.ExecuteNonQuery();
                        Console.WriteLine($"Cập nhật mật khẩu cho UserID {loggedInUserId}: {rowsAffected} hàng bị ảnh hưởng.");
                        if (rowsAffected == 0)
                        {
                            Console.WriteLine($"Không có hàng nào được cập nhật cho UserID: {loggedInUserId}");
                            MessageBox.Show("Không thể cập nhật mật khẩu. Vui lòng thử lại.", "Lỗi hệ thống", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }
                    }
                }
                MessageBox.Show("Đổi mật khẩu thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearPasswordInputs(); // Xóa các trường mật khẩu
            }
            catch (Exception ex)
            {
                // Ghi log và hiển thị lỗi nếu có vấn đề
                Console.WriteLine($"Lỗi khi đổi mật khẩu: {ex.Message}\n{ex.StackTrace}");
                MessageBox.Show($"Lỗi khi đổi mật khẩu: {ex.Message}", "Lỗi hệ thống", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Xóa nội dung các trường nhập mật khẩu
        private void ClearPasswordInputs()
        {
            txtCurrentPassword.Text = ""; // Xóa ô mật khẩu hiện tại
            txtNewPassword.Text = ""; // Xóa ô mật khẩu mới
            txtConfirmPassword.Text = ""; // Xóa ô xác nhận mật khẩu
            Console.WriteLine("Đã xóa các trường nhập mật khẩu.");
        }
    }
}