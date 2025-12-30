namespace FruitStoreManagement
{
    partial class OrderManagementForm
    {
        private System.ComponentModel.IContainer components = null;

        // Giải phóng tài nguyên khi form bị đóng
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose(); // Giải phóng các thành phần
            }
            base.Dispose(disposing); // Gọi phương thức cơ sở
        }

        // Khởi tạo các thành phần giao diện
        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            this.dataGridViewOrders = new System.Windows.Forms.DataGridView(); // Bảng hiển thị danh sách đơn hàng
            this.btnCreate = new System.Windows.Forms.Button(); // Nút tạo đơn
            this.btnViewDetails = new System.Windows.Forms.Button(); // Nút xem chi tiết
            this.btnCancelOrder = new System.Windows.Forms.Button(); // Nút hủy đơn
            this.btnUpdateStatus = new System.Windows.Forms.Button(); // Nút cập nhật trạng thái
            this.comboBoxStatus = new System.Windows.Forms.ComboBox(); // Combo box chọn trạng thái
            this.lblTitle = new System.Windows.Forms.Label(); // Nhãn tiêu đề
            this.panelOrderDetails = new System.Windows.Forms.Panel(); // Panel chứa chi tiết đơn hàng
            this.btnInvoiceDetails = new System.Windows.Forms.Button(); // Nút xem thông tin hóa đơn
            this.txtNotes = new System.Windows.Forms.TextBox(); // Ô nhập ghi chú
            this.lblNotes = new System.Windows.Forms.Label(); // Nhãn ghi chú
            this.txtDeliveryAddress = new System.Windows.Forms.TextBox(); // Ô nhập địa chỉ giao
            this.lblDeliveryAddress = new System.Windows.Forms.Label(); // Nhãn địa chỉ giao
            this.btnClearOrderDetails = new System.Windows.Forms.Button(); // Nút xóa dòng tạm
            this.lblCustomer = new System.Windows.Forms.Label(); // Nhãn khách hàng
            this.comboBoxCustomer = new System.Windows.Forms.ComboBox(); // Combo box chọn khách hàng
            this.lblProduct = new System.Windows.Forms.Label(); // Nhãn sản phẩm
            this.comboBoxProduct = new System.Windows.Forms.ComboBox(); // Combo box chọn sản phẩm
            this.lblQuantity = new System.Windows.Forms.Label(); // Nhãn số lượng
            this.txtQuantity = new System.Windows.Forms.TextBox(); // Ô nhập số lượng
            this.btnAddProduct = new System.Windows.Forms.Button(); // Nút thêm sản phẩm
            this.dataGridViewOrderDetails = new System.Windows.Forms.DataGridView(); // Bảng chi tiết đơn hàng
            this.lblTotalAmount = new System.Windows.Forms.Label(); // Nhãn tổng tiền
            this.btnPrintInvoice = new System.Windows.Forms.Button(); // Nút in hóa đơn
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewOrders)).BeginInit(); // Bắt đầu khởi tạo DataGridViewOrders
            this.panelOrderDetails.SuspendLayout(); // Bắt đầu khởi tạo panelOrderDetails
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewOrderDetails)).BeginInit(); // Bắt đầu khởi tạo DataGridViewOrderDetails
            this.SuspendLayout(); // Tạm dừng cập nhật giao diện form

            // 
            // dataGridViewOrders
            // 
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.LightGreen; // Màu nền xen kẽ
            this.dataGridViewOrders.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dataGridViewOrders.BackgroundColor = System.Drawing.Color.White; // Màu nền
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dataGridViewOrders.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2; // Định dạng tiêu đề cột
            this.dataGridViewOrders.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewOrders.Location = new System.Drawing.Point(18, 90); // Vị trí
            this.dataGridViewOrders.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2); // Khoảng cách lề
            this.dataGridViewOrders.Name = "dataGridViewOrders";
            this.dataGridViewOrders.RowHeadersWidth = 51; // Chiều rộng cột tiêu đề hàng
            this.dataGridViewOrders.Size = new System.Drawing.Size(1133, 321); // Kích thước
            this.dataGridViewOrders.TabIndex = 0; // Thứ tự tab
            // 
            // btnCreate
            // 
            this.btnCreate.BackColor = System.Drawing.Color.Orange; // Màu nền cam
            this.btnCreate.Font = new System.Drawing.Font("Segoe UI", 10F); // Kiểu chữ
            this.btnCreate.ForeColor = System.Drawing.Color.White; // Màu chữ trắng
            this.btnCreate.Location = new System.Drawing.Point(12, 682); // Vị trí
            this.btnCreate.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2); // Khoảng cách lề
            this.btnCreate.Name = "btnCreate";
            this.btnCreate.Size = new System.Drawing.Size(107, 32); // Kích thước
            this.btnCreate.TabIndex = 1; // Thứ tự tab
            this.btnCreate.Text = "Tạo đơn"; // Văn bản
            this.btnCreate.UseVisualStyleBackColor = false; // Không sử dụng kiểu mặc định
            this.btnCreate.Click += new System.EventHandler(this.btnCreate_Click); // Gắn sự kiện click
            // 
            // btnViewDetails
            // 
            this.btnViewDetails.BackColor = System.Drawing.Color.Orange;
            this.btnViewDetails.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnViewDetails.ForeColor = System.Drawing.Color.White;
            this.btnViewDetails.Location = new System.Drawing.Point(113, 398);
            this.btnViewDetails.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnViewDetails.Name = "btnViewDetails";
            this.btnViewDetails.Size = new System.Drawing.Size(170, 32);
            this.btnViewDetails.TabIndex = 2;
            this.btnViewDetails.Text = "Xem chi tiết";
            this.btnViewDetails.UseVisualStyleBackColor = false;
            this.btnViewDetails.Click += new System.EventHandler(this.btnViewDetails_Click);
            // 
            // btnCancelOrder
            // 
            this.btnCancelOrder.BackColor = System.Drawing.Color.Orange;
            this.btnCancelOrder.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnCancelOrder.ForeColor = System.Drawing.Color.White;
            this.btnCancelOrder.Location = new System.Drawing.Point(125, 682);
            this.btnCancelOrder.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnCancelOrder.Name = "btnCancelOrder";
            this.btnCancelOrder.Size = new System.Drawing.Size(107, 32);
            this.btnCancelOrder.TabIndex = 3;
            this.btnCancelOrder.Text = "Hủy đơn";
            this.btnCancelOrder.UseVisualStyleBackColor = false;
            this.btnCancelOrder.Click += new System.EventHandler(this.btnCancelOrder_Click);
            // 
            // btnUpdateStatus
            // 
            this.btnUpdateStatus.BackColor = System.Drawing.Color.Orange;
            this.btnUpdateStatus.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnUpdateStatus.ForeColor = System.Drawing.Color.White;
            this.btnUpdateStatus.Location = new System.Drawing.Point(525, 682);
            this.btnUpdateStatus.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnUpdateStatus.Name = "btnUpdateStatus";
            this.btnUpdateStatus.Size = new System.Drawing.Size(107, 32);
            this.btnUpdateStatus.TabIndex = 4;
            this.btnUpdateStatus.Text = "Cập nhật trạng thái";
            this.btnUpdateStatus.UseVisualStyleBackColor = false;
            this.btnUpdateStatus.Click += new System.EventHandler(this.btnUpdateStatus_Click);
            // 
            // comboBoxStatus
            // 
            this.comboBoxStatus.BackColor = System.Drawing.Color.PaleGreen;
            this.comboBoxStatus.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.comboBoxStatus.FormattingEnabled = true;
            this.comboBoxStatus.Location = new System.Drawing.Point(638, 682);
            this.comboBoxStatus.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.comboBoxStatus.Name = "comboBoxStatus";
            this.comboBoxStatus.Size = new System.Drawing.Size(178, 31);
            this.comboBoxStatus.TabIndex = 5;
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(127)))), ((int)(((byte)(127)))));
            this.lblTitle.Location = new System.Drawing.Point(18, 16);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(269, 41);
            this.lblTitle.TabIndex = 6;
            this.lblTitle.Text = "Quản lý đơn hàng";
            // 
            // panelOrderDetails
            // 
            this.panelOrderDetails.BackColor = System.Drawing.Color.White;
            this.panelOrderDetails.Controls.Add(this.btnInvoiceDetails);
            this.panelOrderDetails.Controls.Add(this.txtNotes);
            this.panelOrderDetails.Controls.Add(this.lblNotes);
            this.panelOrderDetails.Controls.Add(this.txtDeliveryAddress);
            this.panelOrderDetails.Controls.Add(this.lblDeliveryAddress);
            this.panelOrderDetails.Controls.Add(this.lblCustomer);
            this.panelOrderDetails.Controls.Add(this.comboBoxCustomer);
            this.panelOrderDetails.Controls.Add(this.lblProduct);
            this.panelOrderDetails.Controls.Add(this.comboBoxProduct);
            this.panelOrderDetails.Controls.Add(this.lblQuantity);
            this.panelOrderDetails.Controls.Add(this.txtQuantity);
            this.panelOrderDetails.Controls.Add(this.btnAddProduct);
            this.panelOrderDetails.Controls.Add(this.btnViewDetails);
            this.panelOrderDetails.Location = new System.Drawing.Point(1157, 90);
            this.panelOrderDetails.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.panelOrderDetails.Name = "panelOrderDetails";
            this.panelOrderDetails.Size = new System.Drawing.Size(361, 535);
            this.panelOrderDetails.TabIndex = 7;
            // 
            // btnInvoiceDetails
            // 
            this.btnInvoiceDetails.BackColor = System.Drawing.Color.Orange;
            this.btnInvoiceDetails.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnInvoiceDetails.ForeColor = System.Drawing.Color.White;
            this.btnInvoiceDetails.Location = new System.Drawing.Point(113, 448);
            this.btnInvoiceDetails.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnInvoiceDetails.Name = "btnInvoiceDetails";
            this.btnInvoiceDetails.Size = new System.Drawing.Size(170, 32);
            this.btnInvoiceDetails.TabIndex = 18;
            this.btnInvoiceDetails.Text = "Thông tin hóa đơn";
            this.btnInvoiceDetails.UseVisualStyleBackColor = false;
            this.btnInvoiceDetails.Click += new System.EventHandler(this.btnInvoiceDetails_Click);
            // 
            // txtNotes
            // 
            this.txtNotes.BackColor = System.Drawing.Color.PaleGreen;
            this.txtNotes.Location = new System.Drawing.Point(113, 260);
            this.txtNotes.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtNotes.Name = "txtNotes";
            this.txtNotes.Size = new System.Drawing.Size(233, 22);
            this.txtNotes.TabIndex = 15;
            // 
            // lblNotes
            // 
            this.lblNotes.AutoSize = true;
            this.lblNotes.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(139)))), ((int)(((byte)(34)))));
            this.lblNotes.Location = new System.Drawing.Point(9, 260);
            this.lblNotes.Name = "lblNotes";
            this.lblNotes.Size = new System.Drawing.Size(54, 16);
            this.lblNotes.TabIndex = 14;
            this.lblNotes.Text = "Ghi chú:";
            // 
            // txtDeliveryAddress
            // 
            this.txtDeliveryAddress.BackColor = System.Drawing.Color.PaleGreen;
            this.txtDeliveryAddress.Location = new System.Drawing.Point(113, 200);
            this.txtDeliveryAddress.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtDeliveryAddress.Name = "txtDeliveryAddress";
            this.txtDeliveryAddress.Size = new System.Drawing.Size(233, 22);
            this.txtDeliveryAddress.TabIndex = 13;
            // 
            // lblDeliveryAddress
            // 
            this.lblDeliveryAddress.AutoSize = true;
            this.lblDeliveryAddress.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(139)))), ((int)(((byte)(34)))));
            this.lblDeliveryAddress.Location = new System.Drawing.Point(9, 200);
            this.lblDeliveryAddress.Name = "lblDeliveryAddress";
            this.lblDeliveryAddress.Size = new System.Drawing.Size(80, 16);
            this.lblDeliveryAddress.TabIndex = 12;
            this.lblDeliveryAddress.Text = "Địa chỉ giao:";
            // 
            // btnClearOrderDetails
            // 
            this.btnClearOrderDetails.BackColor = System.Drawing.Color.Orange;
            this.btnClearOrderDetails.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnClearOrderDetails.ForeColor = System.Drawing.Color.White;
            this.btnClearOrderDetails.Location = new System.Drawing.Point(1022, 415);
            this.btnClearOrderDetails.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnClearOrderDetails.Name = "btnClearOrderDetails";
            this.btnClearOrderDetails.Size = new System.Drawing.Size(129, 32);
            this.btnClearOrderDetails.TabIndex = 19;
            this.btnClearOrderDetails.Text = "Xóa dòng tạm";
            this.btnClearOrderDetails.UseVisualStyleBackColor = false;
            this.btnClearOrderDetails.Click += new System.EventHandler(this.btnClearOrderDetails_Click);
            // 
            // lblCustomer
            // 
            this.lblCustomer.AutoSize = true;
            this.lblCustomer.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(139)))), ((int)(((byte)(34)))));
            this.lblCustomer.Location = new System.Drawing.Point(9, 21);
            this.lblCustomer.Name = "lblCustomer";
            this.lblCustomer.Size = new System.Drawing.Size(80, 16);
            this.lblCustomer.TabIndex = 8;
            this.lblCustomer.Text = "Khách hàng:";
            // 
            // comboBoxCustomer
            // 
            this.comboBoxCustomer.BackColor = System.Drawing.Color.PaleGreen;
            this.comboBoxCustomer.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.comboBoxCustomer.FormattingEnabled = true;
            this.comboBoxCustomer.Location = new System.Drawing.Point(113, 21);
            this.comboBoxCustomer.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.comboBoxCustomer.Name = "comboBoxCustomer";
            this.comboBoxCustomer.Size = new System.Drawing.Size(233, 31);
            this.comboBoxCustomer.TabIndex = 9;
            // 
            // lblProduct
            // 
            this.lblProduct.AutoSize = true;
            this.lblProduct.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(139)))), ((int)(((byte)(34)))));
            this.lblProduct.Location = new System.Drawing.Point(9, 82);
            this.lblProduct.Name = "lblProduct";
            this.lblProduct.Size = new System.Drawing.Size(71, 16);
            this.lblProduct.TabIndex = 10;
            this.lblProduct.Text = "Sản phẩm:";
            this.lblProduct.Click += new System.EventHandler(this.lblProduct_Click);
            // 
            // comboBoxProduct
            // 
            this.comboBoxProduct.BackColor = System.Drawing.Color.PaleGreen;
            this.comboBoxProduct.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.comboBoxProduct.FormattingEnabled = true;
            this.comboBoxProduct.Location = new System.Drawing.Point(113, 82);
            this.comboBoxProduct.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.comboBoxProduct.Name = "comboBoxProduct";
            this.comboBoxProduct.Size = new System.Drawing.Size(233, 31);
            this.comboBoxProduct.TabIndex = 11;
            // 
            // lblQuantity
            // 
            this.lblQuantity.AutoSize = true;
            this.lblQuantity.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(139)))), ((int)(((byte)(34)))));
            this.lblQuantity.Location = new System.Drawing.Point(9, 138);
            this.lblQuantity.Name = "lblQuantity";
            this.lblQuantity.Size = new System.Drawing.Size(63, 16);
            this.lblQuantity.TabIndex = 12;
            this.lblQuantity.Text = "Số lượng:";
            // 
            // txtQuantity
            // 
            this.txtQuantity.BackColor = System.Drawing.Color.PaleGreen;
            this.txtQuantity.Location = new System.Drawing.Point(113, 138);
            this.txtQuantity.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtQuantity.Name = "txtQuantity";
            this.txtQuantity.Size = new System.Drawing.Size(233, 22);
            this.txtQuantity.TabIndex = 13;
            // 
            // btnAddProduct
            // 
            this.btnAddProduct.BackColor = System.Drawing.Color.Orange;
            this.btnAddProduct.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnAddProduct.ForeColor = System.Drawing.Color.White;
            this.btnAddProduct.Location = new System.Drawing.Point(113, 351);
            this.btnAddProduct.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnAddProduct.Name = "btnAddProduct";
            this.btnAddProduct.Size = new System.Drawing.Size(170, 32);
            this.btnAddProduct.TabIndex = 14;
            this.btnAddProduct.Text = "Thêm đơn ";
            this.btnAddProduct.UseVisualStyleBackColor = false;
            this.btnAddProduct.Click += new System.EventHandler(this.btnAddProduct_Click);
            // 
            // dataGridViewOrderDetails
            // 
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.LightGreen;
            this.dataGridViewOrderDetails.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle3;
            this.dataGridViewOrderDetails.BackgroundColor = System.Drawing.Color.White;
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle4.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle4.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle4.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle4.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dataGridViewOrderDetails.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle4;
            this.dataGridViewOrderDetails.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewOrderDetails.Location = new System.Drawing.Point(17, 451);
            this.dataGridViewOrderDetails.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.dataGridViewOrderDetails.Name = "dataGridViewOrderDetails";
            this.dataGridViewOrderDetails.RowHeadersWidth = 51;
            this.dataGridViewOrderDetails.Size = new System.Drawing.Size(1134, 174);
            this.dataGridViewOrderDetails.TabIndex = 15;
            // 
            // lblTotalAmount
            // 
            this.lblTotalAmount.AutoSize = true;
            this.lblTotalAmount.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblTotalAmount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(139)))), ((int)(((byte)(34)))));
            this.lblTotalAmount.Location = new System.Drawing.Point(12, 637);
            this.lblTotalAmount.Name = "lblTotalAmount";
            this.lblTotalAmount.Size = new System.Drawing.Size(176, 28);
            this.lblTotalAmount.TabIndex = 16;
            this.lblTotalAmount.Text = "Tổng tiền: 0 VNĐ";
            // 
            // btnPrintInvoice
            // 
            this.btnPrintInvoice.BackColor = System.Drawing.Color.Orange;
            this.btnPrintInvoice.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnPrintInvoice.ForeColor = System.Drawing.Color.White;
            this.btnPrintInvoice.Location = new System.Drawing.Point(238, 682);
            this.btnPrintInvoice.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnPrintInvoice.Name = "btnPrintInvoice";
            this.btnPrintInvoice.Size = new System.Drawing.Size(107, 32);
            this.btnPrintInvoice.TabIndex = 17;
            this.btnPrintInvoice.Text = "In hóa đơn";
            this.btnPrintInvoice.UseVisualStyleBackColor = false;
            this.btnPrintInvoice.Click += new System.EventHandler(this.btnPrintInvoice_Click);
            // 
            // OrderManagementForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.LightYellow; // Màu nền form
            this.ClientSize = new System.Drawing.Size(1531, 736); // Kích thước form
            this.Controls.Add(this.btnPrintInvoice); // Thêm nút in hóa đơn
            this.Controls.Add(this.lblTotalAmount); // Thêm nhãn tổng tiền
            this.Controls.Add(this.dataGridViewOrderDetails); // Thêm bảng chi tiết
            this.Controls.Add(this.panelOrderDetails); // Thêm panel chi tiết
            this.Controls.Add(this.lblTitle); // Thêm tiêu đề
            this.Controls.Add(this.btnClearOrderDetails); // Thêm nút xóa dòng
            this.Controls.Add(this.comboBoxStatus); // Thêm combo box trạng thái
            this.Controls.Add(this.btnUpdateStatus); // Thêm nút cập nhật trạng thái
            this.Controls.Add(this.btnCancelOrder); // Thêm nút hủy đơn
            this.Controls.Add(this.btnCreate); // Thêm nút tạo đơn
            this.Controls.Add(this.dataGridViewOrders); // Thêm bảng đơn hàng
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle; // Cố định kích thước form
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2); // Khoảng cách lề
            this.MaximizeBox = false; // Không cho phép phóng to
            this.Name = "OrderManagementForm";
            this.Text = "Quản lý đơn hàng"; // Tiêu đề form
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewOrders)).EndInit(); // Kết thúc khởi tạo DataGridViewOrders
            this.panelOrderDetails.ResumeLayout(false); // Kết thúc khởi tạo panelOrderDetails
            this.panelOrderDetails.PerformLayout(); // Cập nhật bố cục panel
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewOrderDetails)).EndInit(); // Kết thúc khởi tạo DataGridViewOrderDetails
            this.ResumeLayout(false); // Tiếp tục cập nhật giao diện form
            this.PerformLayout(); // Thực hiện bố cục
        }

        private System.Windows.Forms.DataGridView dataGridViewOrders;
        private System.Windows.Forms.Button btnCreate;
        private System.Windows.Forms.Button btnViewDetails;
        private System.Windows.Forms.Button btnCancelOrder;
        private System.Windows.Forms.Button btnUpdateStatus;
        private System.Windows.Forms.ComboBox comboBoxStatus;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Panel panelOrderDetails;
        private System.Windows.Forms.Label lblCustomer;
        private System.Windows.Forms.ComboBox comboBoxCustomer;
        private System.Windows.Forms.Label lblProduct;
        private System.Windows.Forms.ComboBox comboBoxProduct;
        private System.Windows.Forms.Label lblQuantity;
        private System.Windows.Forms.TextBox txtQuantity;
        private System.Windows.Forms.Button btnAddProduct;
        private System.Windows.Forms.DataGridView dataGridViewOrderDetails;
        private System.Windows.Forms.Label lblTotalAmount;
        private System.Windows.Forms.Button btnPrintInvoice;
        private System.Windows.Forms.Button btnInvoiceDetails;
        private System.Windows.Forms.Button btnClearOrderDetails;
        private System.Windows.Forms.TextBox txtDeliveryAddress;
        private System.Windows.Forms.Label lblDeliveryAddress;
        private System.Windows.Forms.TextBox txtNotes;
        private System.Windows.Forms.Label lblNotes;
    }
}