namespace FruitStoreManagement
{
    partial class InventoryManagementForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            this.dataGridViewTransactions = new System.Windows.Forms.DataGridView();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.lblTitle = new System.Windows.Forms.Label();
            this.panelInput = new System.Windows.Forms.Panel();
            this.btnClear = new System.Windows.Forms.Button();
            this.txtNotes = new System.Windows.Forms.TextBox();
            this.lblNotes = new System.Windows.Forms.Label();
            this.txtQuantity = new System.Windows.Forms.TextBox();
            this.lblQuantity = new System.Windows.Forms.Label();
            this.comboBoxTransactionType = new System.Windows.Forms.ComboBox();
            this.lblTransactionType = new System.Windows.Forms.Label();
            this.comboBoxProduct = new System.Windows.Forms.ComboBox();
            this.lblProduct = new System.Windows.Forms.Label();
            this.dataGridViewInventoryStatus = new System.Windows.Forms.DataGridView();
            this.lblInventoryStatus = new System.Windows.Forms.Label();
            this.comboBoxProductFilter = new System.Windows.Forms.ComboBox();
            this.lblProductFilter = new System.Windows.Forms.Label();
            this.comboBoxTransactionTypeFilter = new System.Windows.Forms.ComboBox();
            this.lblTransactionTypeFilter = new System.Windows.Forms.Label();
            this.btnFilterTransactions = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewTransactions)).BeginInit();
            this.panelInput.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewInventoryStatus)).BeginInit();
            this.SuspendLayout();
            // 
            // dataGridViewTransactions
            // 
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.LightGreen;
            this.dataGridViewTransactions.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dataGridViewTransactions.BackgroundColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dataGridViewTransactions.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dataGridViewTransactions.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewTransactions.Location = new System.Drawing.Point(12, 104);
            this.dataGridViewTransactions.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.dataGridViewTransactions.Name = "dataGridViewTransactions";
            this.dataGridViewTransactions.RowHeadersWidth = 51;
            this.dataGridViewTransactions.Size = new System.Drawing.Size(1157, 300);
            this.dataGridViewTransactions.TabIndex = 0;
            this.dataGridViewTransactions.SelectionChanged += new System.EventHandler(this.dataGridViewTransactions_SelectionChanged);
            // 
            // btnAdd
            // 
            this.btnAdd.BackColor = System.Drawing.Color.Orange;
            this.btnAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAdd.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnAdd.ForeColor = System.Drawing.Color.White;
            this.btnAdd.Location = new System.Drawing.Point(15, 565);
            this.btnAdd.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(89, 37);
            this.btnAdd.TabIndex = 1;
            this.btnAdd.Text = "Thêm";
            this.btnAdd.UseVisualStyleBackColor = false;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // btnDelete
            // 
            this.btnDelete.BackColor = System.Drawing.Color.Orange;
            this.btnDelete.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDelete.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnDelete.ForeColor = System.Drawing.Color.White;
            this.btnDelete.Location = new System.Drawing.Point(110, 565);
            this.btnDelete.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(89, 37);
            this.btnDelete.TabIndex = 3;
            this.btnDelete.Text = "Xóa";
            this.btnDelete.UseVisualStyleBackColor = false;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(127)))), ((int)(((byte)(127)))));
            this.lblTitle.Location = new System.Drawing.Point(18, 16);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(200, 41);
            this.lblTitle.TabIndex = 8;
            this.lblTitle.Text = "Quản lý kho";
            // 
            // panelInput
            // 
            this.panelInput.BackColor = System.Drawing.Color.White;
            this.panelInput.Controls.Add(this.btnClear);
            this.panelInput.Controls.Add(this.txtNotes);
            this.panelInput.Controls.Add(this.lblNotes);
            this.panelInput.Controls.Add(this.txtQuantity);
            this.panelInput.Controls.Add(this.lblQuantity);
            this.panelInput.Controls.Add(this.comboBoxTransactionType);
            this.panelInput.Controls.Add(this.lblTransactionType);
            this.panelInput.Controls.Add(this.comboBoxProduct);
            this.panelInput.Controls.Add(this.lblProduct);
            this.panelInput.Controls.Add(this.btnAdd);
            this.panelInput.Controls.Add(this.btnDelete);
            this.panelInput.Location = new System.Drawing.Point(1175, 104);
            this.panelInput.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.panelInput.Name = "panelInput";
            this.panelInput.Size = new System.Drawing.Size(409, 620);
            this.panelInput.TabIndex = 13;
            // 
            // btnClear
            // 
            this.btnClear.BackColor = System.Drawing.Color.Orange;
            this.btnClear.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClear.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnClear.ForeColor = System.Drawing.Color.White;
            this.btnClear.Location = new System.Drawing.Point(205, 565);
            this.btnClear.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(89, 37);
            this.btnClear.TabIndex = 26;
            this.btnClear.Text = "Làm mới";
            this.btnClear.UseVisualStyleBackColor = false;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // txtNotes
            // 
            this.txtNotes.BackColor = System.Drawing.Color.PaleGreen;
            this.txtNotes.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtNotes.Location = new System.Drawing.Point(161, 141);
            this.txtNotes.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtNotes.Multiline = true;
            this.txtNotes.Name = "txtNotes";
            this.txtNotes.Size = new System.Drawing.Size(190, 60);
            this.txtNotes.TabIndex = 25;
            // 
            // lblNotes
            // 
            this.lblNotes.AutoSize = true;
            this.lblNotes.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblNotes.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(139)))), ((int)(((byte)(34)))));
            this.lblNotes.Location = new System.Drawing.Point(9, 144);
            this.lblNotes.Name = "lblNotes";
            this.lblNotes.Size = new System.Drawing.Size(72, 23);
            this.lblNotes.TabIndex = 24;
            this.lblNotes.Text = "Ghi chú:";
            // 
            // txtQuantity
            // 
            this.txtQuantity.BackColor = System.Drawing.Color.PaleGreen;
            this.txtQuantity.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtQuantity.Location = new System.Drawing.Point(161, 109);
            this.txtQuantity.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtQuantity.Name = "txtQuantity";
            this.txtQuantity.Size = new System.Drawing.Size(190, 30);
            this.txtQuantity.TabIndex = 23;
            // 
            // lblQuantity
            // 
            this.lblQuantity.AutoSize = true;
            this.lblQuantity.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblQuantity.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(139)))), ((int)(((byte)(34)))));
            this.lblQuantity.Location = new System.Drawing.Point(9, 112);
            this.lblQuantity.Name = "lblQuantity";
            this.lblQuantity.Size = new System.Drawing.Size(80, 23);
            this.lblQuantity.TabIndex = 22;
            this.lblQuantity.Text = "Số lượng:";
            // 
            // comboBoxTransactionType
            // 
            this.comboBoxTransactionType.BackColor = System.Drawing.Color.PaleGreen;
            this.comboBoxTransactionType.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.comboBoxTransactionType.FormattingEnabled = true;
            this.comboBoxTransactionType.Location = new System.Drawing.Point(161, 77);
            this.comboBoxTransactionType.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.comboBoxTransactionType.Name = "comboBoxTransactionType";
            this.comboBoxTransactionType.Size = new System.Drawing.Size(190, 31);
            this.comboBoxTransactionType.TabIndex = 21;
            // 
            // lblTransactionType
            // 
            this.lblTransactionType.AutoSize = true;
            this.lblTransactionType.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblTransactionType.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(139)))), ((int)(((byte)(34)))));
            this.lblTransactionType.Location = new System.Drawing.Point(9, 80);
            this.lblTransactionType.Name = "lblTransactionType";
            this.lblTransactionType.Size = new System.Drawing.Size(119, 23);
            this.lblTransactionType.TabIndex = 20;
            this.lblTransactionType.Text = "Loại giao dịch:";
            // 
            // comboBoxProduct
            // 
            this.comboBoxProduct.BackColor = System.Drawing.Color.PaleGreen;
            this.comboBoxProduct.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.comboBoxProduct.FormattingEnabled = true;
            this.comboBoxProduct.Location = new System.Drawing.Point(161, 13);
            this.comboBoxProduct.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.comboBoxProduct.Name = "comboBoxProduct";
            this.comboBoxProduct.Size = new System.Drawing.Size(190, 31);
            this.comboBoxProduct.TabIndex = 19;
            // 
            // lblProduct
            // 
            this.lblProduct.AutoSize = true;
            this.lblProduct.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblProduct.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(139)))), ((int)(((byte)(34)))));
            this.lblProduct.Location = new System.Drawing.Point(9, 16);
            this.lblProduct.Name = "lblProduct";
            this.lblProduct.Size = new System.Drawing.Size(88, 23);
            this.lblProduct.TabIndex = 18;
            this.lblProduct.Text = "Sản phẩm:";
            // 
            // dataGridViewInventoryStatus
            // 
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.LightGreen;
            this.dataGridViewInventoryStatus.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle3;
            this.dataGridViewInventoryStatus.BackgroundColor = System.Drawing.Color.White;
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle4.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle4.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle4.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle4.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dataGridViewInventoryStatus.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle4;
            this.dataGridViewInventoryStatus.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewInventoryStatus.Location = new System.Drawing.Point(12, 450);
            this.dataGridViewInventoryStatus.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.dataGridViewInventoryStatus.Name = "dataGridViewInventoryStatus";
            this.dataGridViewInventoryStatus.RowHeadersWidth = 51;
            this.dataGridViewInventoryStatus.Size = new System.Drawing.Size(1157, 300);
            this.dataGridViewInventoryStatus.TabIndex = 22;
            // 
            // lblInventoryStatus
            // 
            this.lblInventoryStatus.AutoSize = true;
            this.lblInventoryStatus.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblInventoryStatus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(139)))), ((int)(((byte)(34)))));
            this.lblInventoryStatus.Location = new System.Drawing.Point(12, 410);
            this.lblInventoryStatus.Name = "lblInventoryStatus";
            this.lblInventoryStatus.Size = new System.Drawing.Size(187, 28);
            this.lblInventoryStatus.TabIndex = 23;
            this.lblInventoryStatus.Text = "Trạng thái tồn kho:";
            // 
            // comboBoxProductFilter
            // 
            this.comboBoxProductFilter.BackColor = System.Drawing.Color.PaleGreen;
            this.comboBoxProductFilter.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.comboBoxProductFilter.FormattingEnabled = true;
            this.comboBoxProductFilter.Location = new System.Drawing.Point(107, 59);
            this.comboBoxProductFilter.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.comboBoxProductFilter.Name = "comboBoxProductFilter";
            this.comboBoxProductFilter.Size = new System.Drawing.Size(145, 31);
            this.comboBoxProductFilter.TabIndex = 24;
            // 
            // lblProductFilter
            // 
            this.lblProductFilter.AutoSize = true;
            this.lblProductFilter.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblProductFilter.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(139)))), ((int)(((byte)(34)))));
            this.lblProductFilter.Location = new System.Drawing.Point(18, 62);
            this.lblProductFilter.Name = "lblProductFilter";
            this.lblProductFilter.Size = new System.Drawing.Size(88, 23);
            this.lblProductFilter.TabIndex = 25;
            this.lblProductFilter.Text = "Sản phẩm:";
            // 
            // comboBoxTransactionTypeFilter
            // 
            this.comboBoxTransactionTypeFilter.BackColor = System.Drawing.Color.PaleGreen;
            this.comboBoxTransactionTypeFilter.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.comboBoxTransactionTypeFilter.FormattingEnabled = true;
            this.comboBoxTransactionTypeFilter.Location = new System.Drawing.Point(258, 59);
            this.comboBoxTransactionTypeFilter.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.comboBoxTransactionTypeFilter.Name = "comboBoxTransactionTypeFilter";
            this.comboBoxTransactionTypeFilter.Size = new System.Drawing.Size(145, 31);
            this.comboBoxTransactionTypeFilter.TabIndex = 26;
            // 
            // lblTransactionTypeFilter
            // 
            this.lblTransactionTypeFilter.AutoSize = true;
            this.lblTransactionTypeFilter.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblTransactionTypeFilter.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(139)))), ((int)(((byte)(34)))));
            this.lblTransactionTypeFilter.Location = new System.Drawing.Point(258, 36);
            this.lblTransactionTypeFilter.Name = "lblTransactionTypeFilter";
            this.lblTransactionTypeFilter.Size = new System.Drawing.Size(119, 23);
            this.lblTransactionTypeFilter.TabIndex = 27;
            this.lblTransactionTypeFilter.Text = "Loại giao dịch:";
            // 
            // btnFilterTransactions
            // 
            this.btnFilterTransactions.BackColor = System.Drawing.Color.Orange;
            this.btnFilterTransactions.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnFilterTransactions.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnFilterTransactions.ForeColor = System.Drawing.Color.White;
            this.btnFilterTransactions.Location = new System.Drawing.Point(409, 59);
            this.btnFilterTransactions.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnFilterTransactions.Name = "btnFilterTransactions";
            this.btnFilterTransactions.Size = new System.Drawing.Size(89, 37);
            this.btnFilterTransactions.TabIndex = 30;
            this.btnFilterTransactions.Text = "Lọc giao dịch";
            this.btnFilterTransactions.UseVisualStyleBackColor = false;
            this.btnFilterTransactions.Click += new System.EventHandler(this.btnFilterTransactions_Click);
            // 
            // InventoryManagementForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.LightYellow;
            this.ClientSize = new System.Drawing.Size(1835, 877);
            this.Controls.Add(this.btnFilterTransactions);
            this.Controls.Add(this.lblTransactionTypeFilter);
            this.Controls.Add(this.comboBoxTransactionTypeFilter);
            this.Controls.Add(this.lblProductFilter);
            this.Controls.Add(this.comboBoxProductFilter);
            this.Controls.Add(this.lblInventoryStatus);
            this.Controls.Add(this.dataGridViewInventoryStatus);
            this.Controls.Add(this.panelInput);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.dataGridViewTransactions);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.MaximizeBox = false;
            this.Name = "InventoryManagementForm";
            this.Text = "Quản lý kho";
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewTransactions)).EndInit();
            this.panelInput.ResumeLayout(false);
            this.panelInput.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewInventoryStatus)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dataGridViewTransactions;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Panel panelInput;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.TextBox txtNotes;
        private System.Windows.Forms.Label lblNotes;
        private System.Windows.Forms.TextBox txtQuantity;
        private System.Windows.Forms.Label lblQuantity;
        private System.Windows.Forms.ComboBox comboBoxTransactionType;
        private System.Windows.Forms.Label lblTransactionType;
        private System.Windows.Forms.ComboBox comboBoxProduct;
        private System.Windows.Forms.Label lblProduct;
        private System.Windows.Forms.DataGridView dataGridViewInventoryStatus;
        private System.Windows.Forms.Label lblInventoryStatus;
        private System.Windows.Forms.ComboBox comboBoxProductFilter;
        private System.Windows.Forms.Label lblProductFilter;
        private System.Windows.Forms.ComboBox comboBoxTransactionTypeFilter;
        private System.Windows.Forms.Label lblTransactionTypeFilter;
        private System.Windows.Forms.Button btnFilterTransactions;
    }
}