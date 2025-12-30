using System;
using System.Data.SqlClient;
using System.Windows.Forms;
using System.Reflection;
using System.Data;


namespace FruitStoreManagement
{
    public partial class AdminMainForm : Form
    {
        // Chuỗi kết nối đến cơ sở dữ liệu SQL Server
        private string connectionString = "Server=LAPTOP-AJ15RKUT\\SQL;Database=FruitStoreDB;Trusted_Connection=True;";
        // Timer để cập nhật thời gian trên thanh trạng thái
        private Timer timer;
        // Lưu ID của admin đang đăng nhập (định dạng string)
        private readonly string loggedInUserId;

        // Hàm khởi tạo form chính của admin với UserID kiểu string
        public AdminMainForm(string userId)
        {
            if (string.IsNullOrEmpty(userId) || !userId.StartsWith("U")) throw new ArgumentException("ID người dùng không hợp lệ.", nameof(userId));
            InitializeComponent(); // Khởi tạo các thành phần giao diện từ Designer
            loggedInUserId = userId; // Lưu ID người dùng kiểu string
            this.WindowState = FormWindowState.Maximized; // Chế độ toàn màn hình
            this.MaximizeBox = false; // Vô hiệu hóa nút phóng to
            this.FormBorderStyle = FormBorderStyle.Sizable; // Giữ viền để có nút đóng
            InitializeTimer(); // Khởi tạo timer để cập nhật thời gian
            InitializeTabs(); // Khởi tạo các tab và nhúng form
            UpdateStatusBar(); // Cập nhật thông tin trên thanh trạng thái
        }

        // Khởi tạo timer để cập nhật thời gian thực trên thanh trạng thái
        private void InitializeTimer()
        {
            try
            {
                timer = new Timer();
                timer.Interval = 1000; // Cập nhật mỗi giây (1000ms)
                timer.Tick += Timer_Tick; // Gắn sự kiện cập nhật thời gian
                timer.Start(); // Bắt đầu timer
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khởi tạo timer: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Khởi tạo các tab và nhúng các form quản lý vào tab
        private void InitializeTabs()
        {
            try
            {
                // Thêm tab Tổng quan với SummaryForm
                AddTabPage(new SummaryForm(), "Tổng quan");
                // Thêm tab Quản lý sản phẩm với ProductManagementForm
                AddTabPage(new ProductManagementForm(), "Quản lý sản phẩm");
                // Thêm tab Quản lý đơn hàng với OrderManagementForm
                AddTabPage(new OrderManagementForm(), "Quản lý đơn hàng");
                // Thêm tab Quản lý khách hàng với CustomerManagementForm
                AddTabPage(new CustomerManagementForm(), "Quản lý khách hàng");
                // Thêm tab Quản lý nhà cung cấp với SupplierManagementForm
                AddTabPage(new SupplierManagementForm(), "Quản lý nhà cung cấp");
                // Thêm tab Quản lý kho với InventoryManagementForm
                AddTabPage(new InventoryManagementForm(isAdmin: true), "Quản lý kho");
                // Thêm tab Báo cáo với ReportForm
                AddTabPage(new ReportForm(), "Quản lý Báo cáo");
                // Thêm tab Quản lý người dùng với UserManagementForm
                AddTabPage(new UserManagementForm(), "Quản lý người dùng");
                Console.WriteLine($"Số lượng tab: {tabControlAdmin.TabPages.Count}");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khởi tạo tabs: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Thêm một tab page và nhúng control (form hoặc panel) vào tab
        private void AddTabPage(Control control, string tabName)
        {
            try
            {
                TabPage tabPage = new TabPage
                {
                    Text = tabName // Đặt tên tab
                };
                if (control is Form form)
                {
                    form.TopLevel = false; // Đặt form không phải top-level để nhúng vào tab
                    form.FormBorderStyle = FormBorderStyle.None; // Xóa viền form
                    form.Dock = DockStyle.Fill; // Đặt form lấp đầy toàn bộ tab
                    form.FormClosed += (s, args) =>
                    {
                        // Khi form trong tab đóng, nếu tab hiện tại là Tổng quan, làm mới dữ liệu
                        if (tabControlAdmin.SelectedTab?.Text == "Tổng quan")
                        {
                            RefreshSummaryForm();
                        }
                    };
                    tabPage.Controls.Add(form);
                    form.Show(); // Hiển thị form trong tab
                }
                else
                {
                    tabPage.Controls.Add(control);
                }
                tabControlAdmin.TabPages.Add(tabPage); // Thêm tab vào TabPages
                Console.WriteLine($"Đã thêm tab: {tabName}");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi thêm tab {tabName}: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Làm mới dữ liệu của SummaryForm
        private void RefreshSummaryForm()
        {
            try
            {
                foreach (Control control in tabControlAdmin.SelectedTab.Controls)
                {
                    if (control is SummaryForm summaryForm)
                    {
                        var method = summaryForm.GetType().GetMethod("LoadSummaryData", BindingFlags.Public | BindingFlags.Instance);
                        if (method != null)
                        {
                            method.Invoke(summaryForm, null);
                        }
                        summaryForm.Refresh(); // Vẽ lại giao diện
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi làm mới SummaryForm: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Làm mới form trong tab được chọn, bao gồm dữ liệu và trạng thái
        private void RefreshFormInTab(TabPage tab)
        {
            try
            {
                foreach (Control control in tab.Controls)
                {
                    if (control is Form form)
                    {
                        // Sử dụng reflection để gọi các phương thức tải dữ liệu
                        switch (form)
                        {
                            case SummaryForm summaryForm:
                                var summaryMethod = summaryForm.GetType().GetMethod("LoadSummaryData", BindingFlags.Public | BindingFlags.Instance);
                                if (summaryMethod != null)
                                {
                                    summaryMethod.Invoke(summaryForm, null);
                                }
                                break;

                            case OrderManagementForm orderForm:
                                var loadOrdersMethod = orderForm.GetType().GetMethod("LoadOrders", BindingFlags.NonPublic | BindingFlags.Instance);
                                var loadCustomersMethod = orderForm.GetType().GetMethod("LoadCustomers", BindingFlags.NonPublic | BindingFlags.Instance);
                                var loadProductsMethod = orderForm.GetType().GetMethod("LoadProducts", BindingFlags.NonPublic | BindingFlags.Instance);
                                if (loadOrdersMethod != null)
                                {
                                    loadOrdersMethod.Invoke(orderForm, null);
                                }
                                if (loadCustomersMethod != null)
                                {
                                    loadCustomersMethod.Invoke(orderForm, new object[] { null });
                                }
                                if (loadProductsMethod != null)
                                {
                                    loadProductsMethod.Invoke(orderForm, null);
                                }
                                var clearFieldsMethod = orderForm.GetType().GetMethod("ClearFields", BindingFlags.NonPublic | BindingFlags.Instance);
                                if (clearFieldsMethod != null)
                                {
                                    clearFieldsMethod.Invoke(orderForm, null);
                                }
                                else
                                {
                                    var txtDeliveryAddress = orderForm.GetType().GetField("txtDeliveryAddress", BindingFlags.NonPublic | BindingFlags.Instance)?.GetValue(orderForm) as TextBox;
                                    var txtNotes = orderForm.GetType().GetField("txtNotes", BindingFlags.NonPublic | BindingFlags.Instance)?.GetValue(orderForm) as TextBox;
                                    var orderDetailsTable = orderForm.GetType().GetField("orderDetailsTable", BindingFlags.NonPublic | BindingFlags.Instance)?.GetValue(orderForm) as DataTable;
                                    if (txtDeliveryAddress != null) txtDeliveryAddress.Text = "";
                                    if (txtNotes != null) txtNotes.Text = "";
                                    if (orderDetailsTable != null) orderDetailsTable.Clear();
                                }
                                var updateTotalMethod = orderForm.GetType().GetMethod("UpdateTotal", BindingFlags.NonPublic | BindingFlags.Instance);
                                if (updateTotalMethod != null)
                                {
                                    updateTotalMethod.Invoke(orderForm, null);
                                }
                                break;

                            case ProductManagementForm productForm:
                                var productLoadProductsMethod = productForm.GetType().GetMethod("LoadProducts", BindingFlags.Public | BindingFlags.Instance);
                                var productLoadCategoriesMethod = productForm.GetType().GetMethod("LoadCategories", BindingFlags.NonPublic | BindingFlags.Instance);
                                var productLoadSuppliersMethod = productForm.GetType().GetMethod("LoadSuppliers", BindingFlags.NonPublic | BindingFlags.Instance);
                                var productClearFieldsMethod = productForm.GetType().GetMethod("ClearFields", BindingFlags.NonPublic | BindingFlags.Instance);
                                if (productLoadProductsMethod != null)
                                {
                                    productLoadProductsMethod.Invoke(productForm, null);
                                }
                                if (productLoadCategoriesMethod != null)
                                {
                                    productLoadCategoriesMethod.Invoke(productForm, null);
                                }
                                if (productLoadSuppliersMethod != null)
                                {
                                    productLoadSuppliersMethod.Invoke(productForm, null);
                                }
                                if (productClearFieldsMethod != null)
                                {
                                    productClearFieldsMethod.Invoke(productForm, null);
                                }
                                break;

                            case CustomerManagementForm customerForm:
                                var customerMethod = customerForm.GetType().GetMethod("LoadCustomers", BindingFlags.Public | BindingFlags.Instance);
                                if (customerMethod != null)
                                {
                                    customerMethod.Invoke(customerForm, null);
                                }
                                var customerClearFieldsMethod = customerForm.GetType().GetMethod("ClearFields", BindingFlags.NonPublic | BindingFlags.Instance);
                                if (customerClearFieldsMethod != null)
                                {
                                    customerClearFieldsMethod.Invoke(customerForm, null);
                                }
                                break;

                            case SupplierManagementForm supplierForm:
                                var supplierMethod = supplierForm.GetType().GetMethod("LoadSuppliers", BindingFlags.Public | BindingFlags.Instance);
                                if (supplierMethod != null)
                                {
                                    supplierMethod.Invoke(supplierForm, null);
                                }
                                var supplierClearFieldsMethod = supplierForm.GetType().GetMethod("ClearFields", BindingFlags.NonPublic | BindingFlags.Instance);
                                if (supplierClearFieldsMethod != null)
                                {
                                    supplierClearFieldsMethod.Invoke(supplierForm, null);
                                }
                                break;

                            case InventoryManagementForm inventoryForm:
                                var inventoryLoadProductsMethod = inventoryForm.GetType().GetMethod("LoadProducts", BindingFlags.NonPublic | BindingFlags.Instance);
                                var inventoryLoadInventoryStatusMethod = inventoryForm.GetType().GetMethod("LoadInventoryStatus", BindingFlags.NonPublic | BindingFlags.Instance);
                                var inventoryClearFieldsMethod = inventoryForm.GetType().GetMethod("ClearFields", BindingFlags.NonPublic | BindingFlags.Instance);
                                if (inventoryLoadProductsMethod != null)
                                {
                                    inventoryLoadProductsMethod.Invoke(inventoryForm, null);
                                }
                                if (inventoryLoadInventoryStatusMethod != null)
                                {
                                    inventoryLoadInventoryStatusMethod.Invoke(inventoryForm, null);
                                }
                                if (inventoryClearFieldsMethod != null)
                                {
                                    inventoryClearFieldsMethod.Invoke(inventoryForm, null);
                                }
                                break;

                            case ReportForm reportForm:
                                var reportMethod = reportForm.GetType().GetMethod("LoadReports", BindingFlags.Public | BindingFlags.Instance);
                                if (reportMethod != null)
                                {
                                    reportMethod.Invoke(reportForm, null);
                                }
                                else
                                {
                                    reportForm.Refresh(); // Làm mới giao diện nếu không có LoadReports
                                }
                                break;

                            case UserManagementForm userForm:
                                var userMethod = userForm.GetType().GetMethod("LoadUsers", BindingFlags.Public | BindingFlags.Instance);
                                if (userMethod != null)
                                {
                                    userMethod.Invoke(userForm, null);
                                }
                                var userClearFieldsMethod = userForm.GetType().GetMethod("ClearFields", BindingFlags.NonPublic | BindingFlags.Instance);
                                if (userClearFieldsMethod != null)
                                {
                                    userClearFieldsMethod.Invoke(userForm, null);
                                }
                                break;
                        }
                        form.Refresh(); // Vẽ lại giao diện form
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi làm mới tab {tab.Text}: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Xử lý sự kiện khi chuyển tab
        private void tabControlAdmin_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (tabControlAdmin.SelectedTab != null)
            {
                RefreshFormInTab(tabControlAdmin.SelectedTab); // Làm mới form trong tab được chọn
            }
        }

        // Cập nhật thời gian trên thanh trạng thái
        private void Timer_Tick(object sender, EventArgs e)
        {
            UpdateStatusBar(); // Cập nhật thông tin trên thanh trạng thái
        }

        // Cập nhật thông tin trên thanh trạng thái
        private void UpdateStatusBar()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "SELECT Username FROM Users WHERE UserID = @UserID";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@UserID", loggedInUserId); // Truyền string
                        string username = cmd.ExecuteScalar()?.ToString() ?? "Admin";
                        lblUser.Text = $"Người dùng: {username}";
                    }
                    lblConnection.Text = "Kết nối: Đã kết nối";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi kết nối cơ sở dữ liệu: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                lblUser.Text = "Người dùng: Admin";
                lblConnection.Text = "Kết nối: Lỗi";
            }
            lblDateTime.Text = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss"); // Cập nhật thời gian hiện tại
        }

        // Xử lý sự kiện nút Đăng xuất
        private void btnLogout_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn có chắc chắn muốn đăng xuất?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                this.Close(); // Đóng form hiện tại
                LoginForm loginForm = new LoginForm();
                loginForm.Show(); // Mở form đăng nhập
            }
        }

        // Xử lý sự kiện khi form đóng (nhấn nút X)
        private void AdminMainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (e.CloseReason == CloseReason.UserClosing)
            {
                if (MessageBox.Show("Bạn có muốn đóng ứng dụng?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                {
                    e.Cancel = true; // Hủy đóng form nếu người dùng chọn No
                }
            }
        }

        // Xử lý sự kiện khi form tải
        private void AdminMainForm_Load(object sender, EventArgs e)
        {
            Console.WriteLine($"Số tab hiện tại: {tabControlAdmin.TabPages.Count}");
            foreach (TabPage tab in tabControlAdmin.TabPages)
            {
                Console.WriteLine($"Tab: {tab.Text}");
            }
            if (tabControlAdmin.TabPages.Count > 0)
            {
                tabControlAdmin.SelectedIndex = 0; // Chọn tab đầu tiên
                RefreshFormInTab(tabControlAdmin.SelectedTab); // Làm mới tab đầu tiên
            }
        }
    }
}