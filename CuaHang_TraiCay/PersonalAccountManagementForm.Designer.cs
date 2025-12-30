namespace FruitStoreManagement
{
    partial class PersonalAccountManagementForm
    {
        // Thành phần container để quản lý các đối tượng giao diện
        private System.ComponentModel.IContainer components = null;

        // Giải phóng tài nguyên khi đóng form
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose(); // Giải phóng các thành phần giao diện
            }
            base.Dispose(disposing); // Gọi phương thức Dispose của lớp cơ sở
        }

        // Khởi tạo các thành phần giao diện
        private void InitializeComponent()
        {
            // Khởi tạo các thành phần giao diện
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblUsername = new System.Windows.Forms.Label();
            this.txtUsername = new System.Windows.Forms.TextBox();
            this.lblFullName = new System.Windows.Forms.Label();
            this.txtFullName = new System.Windows.Forms.TextBox();
            this.lblEmail = new System.Windows.Forms.Label();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.lblPhoneNumber = new System.Windows.Forms.Label();
            this.txtPhoneNumber = new System.Windows.Forms.TextBox();
            this.btnUpdateProfile = new System.Windows.Forms.Button();
            this.panelProfile = new System.Windows.Forms.Panel();
            this.panelPassword = new System.Windows.Forms.Panel();
            this.btnChangePassword = new System.Windows.Forms.Button();
            this.txtConfirmPassword = new System.Windows.Forms.TextBox();
            this.lblConfirmPassword = new System.Windows.Forms.Label();
            this.txtNewPassword = new System.Windows.Forms.TextBox();
            this.lblNewPassword = new System.Windows.Forms.Label();
            this.txtCurrentPassword = new System.Windows.Forms.TextBox();
            this.lblCurrentPassword = new System.Windows.Forms.Label();
            this.pictureBoxEmployeeProfile = new System.Windows.Forms.PictureBox();
            this.panelProfile.SuspendLayout(); // Tạm dừng bố cục của panelProfile
            this.panelPassword.SuspendLayout(); // Tạm dừng bố cục của panelPassword
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxEmployeeProfile)).BeginInit(); // Bắt đầu khởi tạo PictureBox
            this.SuspendLayout(); // Tạm dừng bố cục của form

            // 
            // lblTitle
            // 
            // Nhãn tiêu đề của form
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(127)))), ((int)(((byte)(127))))); // Màu hồng nhạt
            this.lblTitle.Location = new System.Drawing.Point(12, 20); // Vị trí
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(382, 41); // Kích thước
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Quản lý tài khoản cá nhân"; // Tiêu đề form

            // 
            // lblUsername
            // 
            // Nhãn cho trường Tên đăng nhập
            this.lblUsername.AutoSize = true;
            this.lblUsername.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblUsername.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(139)))), ((int)(((byte)(34))))); // Màu xanh lá
            this.lblUsername.Location = new System.Drawing.Point(46, 18);
            this.lblUsername.Name = "lblUsername";
            this.lblUsername.Size = new System.Drawing.Size(128, 23);
            this.lblUsername.TabIndex = 1;
            this.lblUsername.Text = "Tên đăng nhập:";

            // 
            // txtUsername
            // 
            // Ô nhập liệu Tên đăng nhập (chỉ đọc)
            this.txtUsername.BackColor = System.Drawing.Color.PaleGreen; // Màu nền xanh nhạt
            this.txtUsername.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtUsername.Location = new System.Drawing.Point(214, 15);
            this.txtUsername.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtUsername.Name = "txtUsername";
            this.txtUsername.ReadOnly = true; // Chỉ đọc
            this.txtUsername.Size = new System.Drawing.Size(200, 30);
            this.txtUsername.TabIndex = 2;

            // 
            // lblFullName
            // 
            // Nhãn cho trường Họ và tên
            this.lblFullName.AutoSize = true;
            this.lblFullName.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblFullName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(139)))), ((int)(((byte)(34))))); // Màu xanh lá
            this.lblFullName.Location = new System.Drawing.Point(46, 58);
            this.lblFullName.Name = "lblFullName";
            this.lblFullName.Size = new System.Drawing.Size(88, 23);
            this.lblFullName.TabIndex = 3;
            this.lblFullName.Text = "Họ và tên:";

            // 
            // txtFullName
            // 
            // Ô nhập liệu Họ và tên
            this.txtFullName.BackColor = System.Drawing.Color.PaleGreen; // Màu nền xanh nhạt
            this.txtFullName.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtFullName.Location = new System.Drawing.Point(214, 57);
            this.txtFullName.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtFullName.Name = "txtFullName";
            this.txtFullName.Size = new System.Drawing.Size(200, 30);
            this.txtFullName.TabIndex = 4;

            // 
            // lblEmail
            // 
            // Nhãn cho trường Email
            this.lblEmail.AutoSize = true;
            this.lblEmail.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblEmail.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(139)))), ((int)(((byte)(34))))); // Màu xanh lá
            this.lblEmail.Location = new System.Drawing.Point(46, 98);
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.Size = new System.Drawing.Size(55, 23);
            this.lblEmail.TabIndex = 5;
            this.lblEmail.Text = "Email:";

            // 
            // txtEmail
            // 
            // Ô nhập liệu Email
            this.txtEmail.BackColor = System.Drawing.Color.PaleGreen; // Màu nền xanh nhạt
            this.txtEmail.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtEmail.Location = new System.Drawing.Point(214, 98);
            this.txtEmail.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.Size = new System.Drawing.Size(200, 30);
            this.txtEmail.TabIndex = 6;

            // 
            // lblPhoneNumber
            // 
            // Nhãn cho trường Số điện thoại
            this.lblPhoneNumber.AutoSize = true;
            this.lblPhoneNumber.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblPhoneNumber.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(139)))), ((int)(((byte)(34))))); // Màu xanh lá
            this.lblPhoneNumber.Location = new System.Drawing.Point(46, 138);
            this.lblPhoneNumber.Name = "lblPhoneNumber";
            this.lblPhoneNumber.Size = new System.Drawing.Size(115, 23);
            this.lblPhoneNumber.TabIndex = 7;
            this.lblPhoneNumber.Text = "Số điện thoại:";

            // 
            // txtPhoneNumber
            // 
            // Ô nhập liệu Số điện thoại
            this.txtPhoneNumber.BackColor = System.Drawing.Color.PaleGreen; // Màu nền xanh nhạt
            this.txtPhoneNumber.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtPhoneNumber.Location = new System.Drawing.Point(214, 135);
            this.txtPhoneNumber.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtPhoneNumber.Name = "txtPhoneNumber";
            this.txtPhoneNumber.Size = new System.Drawing.Size(200, 30);
            this.txtPhoneNumber.TabIndex = 8;

            // 
            // btnUpdateProfile
            // 
            // Nút Cập nhật thông tin cá nhân
            this.btnUpdateProfile.BackColor = System.Drawing.Color.Orange; // Màu nền cam
            this.btnUpdateProfile.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUpdateProfile.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnUpdateProfile.ForeColor = System.Drawing.Color.White; // Màu chữ trắng
            this.btnUpdateProfile.Location = new System.Drawing.Point(214, 190);
            this.btnUpdateProfile.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnUpdateProfile.Name = "btnUpdateProfile";
            this.btnUpdateProfile.Size = new System.Drawing.Size(132, 35);
            this.btnUpdateProfile.TabIndex = 9;
            this.btnUpdateProfile.Text = "Cập nhật";
            this.btnUpdateProfile.UseVisualStyleBackColor = false;
            this.btnUpdateProfile.Click += new System.EventHandler(this.btnUpdateProfile_Click); // Gán sự kiện Click

            // 
            // panelProfile
            // 
            // Panel chứa các trường thông tin cá nhân
            this.panelProfile.BackColor = System.Drawing.Color.FloralWhite; // Màu nền trắng hoa
            this.panelProfile.Controls.Add(this.btnUpdateProfile);
            this.panelProfile.Controls.Add(this.txtPhoneNumber);
            this.panelProfile.Controls.Add(this.lblPhoneNumber);
            this.panelProfile.Controls.Add(this.txtEmail);
            this.panelProfile.Controls.Add(this.lblEmail);
            this.panelProfile.Controls.Add(this.txtFullName);
            this.panelProfile.Controls.Add(this.lblFullName);
            this.panelProfile.Controls.Add(this.txtUsername);
            this.panelProfile.Controls.Add(this.lblUsername);
            this.panelProfile.Location = new System.Drawing.Point(19, 76);
            this.panelProfile.Name = "panelProfile";
            this.panelProfile.Size = new System.Drawing.Size(679, 250);
            this.panelProfile.TabIndex = 10;

            // 
            // panelPassword
            // 
            // Panel chứa các trường đổi mật khẩu
            this.panelPassword.BackColor = System.Drawing.Color.FloralWhite; // Màu nền trắng hoa
            this.panelPassword.Controls.Add(this.btnChangePassword);
            this.panelPassword.Controls.Add(this.txtConfirmPassword);
            this.panelPassword.Controls.Add(this.lblConfirmPassword);
            this.panelPassword.Controls.Add(this.txtNewPassword);
            this.panelPassword.Controls.Add(this.lblNewPassword);
            this.panelPassword.Controls.Add(this.txtCurrentPassword);
            this.panelPassword.Controls.Add(this.lblCurrentPassword);
            this.panelPassword.Location = new System.Drawing.Point(19, 340);
            this.panelPassword.Name = "panelPassword";
            this.panelPassword.Size = new System.Drawing.Size(679, 250);
            this.panelPassword.TabIndex = 11;

            // 
            // btnChangePassword
            // 
            // Nút Đổi mật khẩu
            this.btnChangePassword.BackColor = System.Drawing.Color.Orange; // Màu nền cam
            this.btnChangePassword.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnChangePassword.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnChangePassword.ForeColor = System.Drawing.Color.White; // Màu chữ trắng
            this.btnChangePassword.Location = new System.Drawing.Point(214, 156);
            this.btnChangePassword.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnChangePassword.Name = "btnChangePassword";
            this.btnChangePassword.Size = new System.Drawing.Size(132, 35);
            this.btnChangePassword.TabIndex = 18;
            this.btnChangePassword.Text = "Đổi mật khẩu";
            this.btnChangePassword.UseVisualStyleBackColor = false;
            this.btnChangePassword.Click += new System.EventHandler(this.btnChangePassword_Click); // Gán sự kiện Click

            // 
            // txtConfirmPassword
            // 
            // Ô nhập liệu Xác nhận mật khẩu
            this.txtConfirmPassword.BackColor = System.Drawing.Color.PaleGreen; // Màu nền xanh nhạt
            this.txtConfirmPassword.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtConfirmPassword.Location = new System.Drawing.Point(214, 95);
            this.txtConfirmPassword.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtConfirmPassword.Name = "txtConfirmPassword";
            this.txtConfirmPassword.Size = new System.Drawing.Size(200, 30);
            this.txtConfirmPassword.TabIndex = 17;
            this.txtConfirmPassword.UseSystemPasswordChar = true; // Ẩn ký tự mật khẩu

            // 
            // lblConfirmPassword
            // 
            // Nhãn cho trường Xác nhận mật khẩu
            this.lblConfirmPassword.AutoSize = true;
            this.lblConfirmPassword.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblConfirmPassword.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(139)))), ((int)(((byte)(34))))); // Màu xanh lá
            this.lblConfirmPassword.Location = new System.Drawing.Point(46, 98);
            this.lblConfirmPassword.Name = "lblConfirmPassword";
            this.lblConfirmPassword.Size = new System.Drawing.Size(162, 23);
            this.lblConfirmPassword.TabIndex = 16;
            this.lblConfirmPassword.Text = "Xác nhận mật khẩu:";

            // 
            // txtNewPassword
            // 
            // Ô nhập liệu Mật khẩu mới
            this.txtNewPassword.BackColor = System.Drawing.Color.PaleGreen; // Màu nền xanh nhạt
            this.txtNewPassword.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtNewPassword.Location = new System.Drawing.Point(214, 58);
            this.txtNewPassword.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtNewPassword.Name = "txtNewPassword";
            this.txtNewPassword.Size = new System.Drawing.Size(200, 30);
            this.txtNewPassword.TabIndex = 15;
            this.txtNewPassword.UseSystemPasswordChar = true; // Ẩn ký tự mật khẩu

            // 
            // lblNewPassword
            // 
            // Nhãn cho trường Mật khẩu mới
            this.lblNewPassword.AutoSize = true;
            this.lblNewPassword.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblNewPassword.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(139)))), ((int)(((byte)(34))))); // Màu xanh lá
            this.lblNewPassword.Location = new System.Drawing.Point(46, 58);
            this.lblNewPassword.Name = "lblNewPassword";
            this.lblNewPassword.Size = new System.Drawing.Size(120, 23);
            this.lblNewPassword.TabIndex = 14;
            this.lblNewPassword.Text = "Mật khẩu mới:";

            // 
            // txtCurrentPassword
            // 
            // Ô nhập liệu Mật khẩu hiện tại
            this.txtCurrentPassword.BackColor = System.Drawing.Color.PaleGreen; // Màu nền xanh nhạt
            this.txtCurrentPassword.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtCurrentPassword.Location = new System.Drawing.Point(214, 18);
            this.txtCurrentPassword.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtCurrentPassword.Name = "txtCurrentPassword";
            this.txtCurrentPassword.Size = new System.Drawing.Size(200, 30);
            this.txtCurrentPassword.TabIndex = 13;
            this.txtCurrentPassword.UseSystemPasswordChar = true; // Ẩn ký tự mật khẩu

            // 
            // lblCurrentPassword
            // 
            // Nhãn cho trường Mật khẩu hiện tại
            this.lblCurrentPassword.AutoSize = true;
            this.lblCurrentPassword.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblCurrentPassword.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(139)))), ((int)(((byte)(34))))); // Màu xanh lá
            this.lblCurrentPassword.Location = new System.Drawing.Point(46, 18);
            this.lblCurrentPassword.Name = "lblCurrentPassword";
            this.lblCurrentPassword.Size = new System.Drawing.Size(148, 23);
            this.lblCurrentPassword.TabIndex = 12;
            this.lblCurrentPassword.Text = "Mật khẩu hiện tại:";

            // 
            // pictureBoxEmployeeProfile
            // 
            // Hình ảnh minh họa
            this.pictureBoxEmployeeProfile.Image = global::CuaHang_TraiCay.Properties.Resources.summary_1752698627135_fotor_bg_remover_20250717344351;
            this.pictureBoxEmployeeProfile.Location = new System.Drawing.Point(907, 76);
            this.pictureBoxEmployeeProfile.Name = "pictureBoxEmployeeProfile";
            this.pictureBoxEmployeeProfile.Size = new System.Drawing.Size(612, 514);
            this.pictureBoxEmployeeProfile.TabIndex = 12;
            this.pictureBoxEmployeeProfile.TabStop = false; // Không cho phép focus

            // 
            // PersonalAccountManagementForm
            // 
            // Cấu hình form chính
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.LightYellow; // Màu nền vàng nhạt
            this.ClientSize = new System.Drawing.Size(1531, 736); // Kích thước form
            this.Controls.Add(this.pictureBoxEmployeeProfile);
            this.Controls.Add(this.panelPassword);
            this.Controls.Add(this.panelProfile);
            this.Controls.Add(this.lblTitle);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle; // Viền cố định
            this.MaximizeBox = false; // Vô hiệu hóa nút phóng to
            this.Name = "PersonalAccountManagementForm"; // Tên form
            this.Text = "Quản lý tài khoản cá nhân"; // Tiêu đề form
            this.panelProfile.ResumeLayout(false); // Kết thúc tạm dừng bố cục panelProfile
            this.panelProfile.PerformLayout();
            this.panelPassword.ResumeLayout(false); // Kết thúc tạm dừng bố cục panelPassword
            this.panelPassword.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxEmployeeProfile)).EndInit(); // Kết thúc khởi tạo PictureBox
            this.ResumeLayout(false); // Kết thúc tạm dừng bố cục form
            this.PerformLayout();
        }

        // Khai báo các thành phần giao diện
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblUsername;
        private System.Windows.Forms.TextBox txtUsername;
        private System.Windows.Forms.Label lblFullName;
        private System.Windows.Forms.TextBox txtFullName;
        private System.Windows.Forms.Label lblEmail;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.Label lblPhoneNumber;
        private System.Windows.Forms.TextBox txtPhoneNumber;
        private System.Windows.Forms.Button btnUpdateProfile;
        private System.Windows.Forms.Panel panelProfile;
        private System.Windows.Forms.Panel panelPassword;
        private System.Windows.Forms.Label lblCurrentPassword;
        private System.Windows.Forms.TextBox txtCurrentPassword;
        private System.Windows.Forms.Label lblNewPassword;
        private System.Windows.Forms.TextBox txtNewPassword;
        private System.Windows.Forms.Label lblConfirmPassword;
        private System.Windows.Forms.TextBox txtConfirmPassword;
        private System.Windows.Forms.Button btnChangePassword;
        private System.Windows.Forms.PictureBox pictureBoxEmployeeProfile;
    }
}