using System;
using System.Data.SqlClient;
using System.Windows.Forms;
using System.Reflection;
using System.Data;

namespace FruitStoreManagement
{
    public partial class EmployeeMainForm : Form
    {
        // Chuỗi kết nối đến cơ sở dữ liệu SQL Server
        private string connectionString = "Server=LAPTOP-AJ15RKUT\\SQL;Database=FruitStoreDB;Trusted_Connection=True;";
        // Biến timer để cập nhật thời gian
        private Timer timer;
        // ID nhân viên đang đăng nhập
        private readonly string loggedInUserId;

        // Hàm khởi tạo form chính của nhân viên
        public EmployeeMainForm(string userId)
        {
            // Kiểm tra tính hợp lệ của ID người dùng
            if (string.IsNullOrEmpty(userId) || !userId.StartsWith("U"))
                throw new ArgumentException("ID người dùng không hợp lệ.", nameof(userId));
            InitializeComponent(); // Khởi tạo các thành phần giao diện
            loggedInUserId = userId; // Lưu ID người dùng
            this.WindowState = FormWindowState.Maximized; // Tối đa hóa cửa sổ
            this.MaximizeBox = false; // Vô hiệu hóa nút phóng to
            this.FormBorderStyle = FormBorderStyle.Sizable; // Cho phép thay đổi kích thước
            InitializeTimer(); // Khởi tạo timer
            InitializeTabs(); // Khởi tạo các tab
            UpdateStatusBar(); // Cập nhật thanh trạng thái
        }

        // Khởi tạo timer để cập nhật thời gian thực
        private void InitializeTimer()
        {
            try
            {
                timer = new Timer(); // Tạo đối tượng Timer
                timer.Interval = 1000; // Đặt khoảng thời gian cập nhật là 1 giây
                timer.Tick += Timer_Tick; // Gán sự kiện Tick cho timer
                timer.Start(); // Bắt đầu timer
            }
            catch (Exception ex)
            {
                // Hiển thị thông báo lỗi nếu không khởi tạo được timer
                MessageBox.Show($"Lỗi khởi tạo timer: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Khởi tạo các tab chức năng
        private void InitializeTabs()
        {
            try
            {
                // Thêm các tab với các form tương ứng
                AddTabPage(new SummaryForm(), "Tổng quan");
                AddTabPage(new ProductManagementForm(false), "Quản lý sản phẩm"); // Form quản lý sản phẩm, không cho chỉnh sửa
                AddTabPage(new InventoryManagementForm(false), "Quản lý kho"); // Thêm tab quản lý kho ngay sau quản lý sản phẩm
                AddTabPage(new OrderManagementForm(), "Quản lý đơn hàng");
                AddTabPage(new CustomerManagementForm(), "Quản lý khách hàng");
                AddTabPage(new ReportForm(), "Quản lý Báo cáo");
                AddTabPage(new PersonalAccountManagementForm(loggedInUserId), "Quản lý tài khoản cá nhân");
                // Ghi log số lượng tab
                Console.WriteLine($"Số lượng tab: {tabControlEmployee.TabPages.Count}");
            }
            catch (Exception ex)
            {
                // Hiển thị thông báo lỗi nếu không khởi tạo được tab
                MessageBox.Show($"Lỗi khởi tạo tabs: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Thêm một tab page và nhúng control vào tab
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
                    // Cấu hình form để nhúng vào tab
                    form.TopLevel = false; // Không hiển thị như cửa sổ độc lập
                    form.FormBorderStyle = FormBorderStyle.None; // Xóa viền form
                    form.Dock = DockStyle.Fill; // Lấp đầy tab
                    // Xử lý sự kiện đóng form để làm mới SummaryForm nếu cần
                    form.FormClosed += (s, args) =>
                    {
                        if (tabControlEmployee.SelectedTab?.Text == "Tổng quan")
                        {
                            RefreshSummaryForm();
                        }
                    };
                    tabPage.Controls.Add(form); // Thêm form vào tab
                    form.Show(); // Hiển thị form
                }
                else
                {
                    tabPage.Controls.Add(control); // Thêm control vào tab nếu không phải form
                }
                tabControlEmployee.TabPages.Add(tabPage); // Thêm tab vào TabControl
                Console.WriteLine($"Đã thêm tab: {tabName}"); // Ghi log
            }
            catch (Exception ex)
            {
                // Hiển thị thông báo lỗi nếu không thêm được tab
                MessageBox.Show($"Lỗi khi thêm tab {tabName}: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Làm mới dữ liệu của SummaryForm
        private void RefreshSummaryForm()
        {
            try
            {
                foreach (Control control in tabControlEmployee.SelectedTab.Controls)
                {
                    if (control is SummaryForm summaryForm)
                    {
                        // Gọi phương thức LoadSummaryData của SummaryForm
                        var method = summaryForm.GetType().GetMethod("LoadSummaryData", BindingFlags.Public | BindingFlags.Instance);
                        if (method != null)
                        {
                            method.Invoke(summaryForm, null);
                        }
                        summaryForm.Refresh(); // Làm mới giao diện
                    }
                }
            }
            catch (Exception ex)
            {
                // Hiển thị thông báo lỗi nếu không làm mới được SummaryForm
                MessageBox.Show($"Lỗi làm mới SummaryForm: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Làm mới form trong tab được chọn
        private void RefreshFormInTab(TabPage tab)
        {
            try
            {
                foreach (Control control in tab.Controls)
                {
                    if (control is Form form)
                    {
                        // Xử lý từng loại form để làm mới dữ liệu
                        switch (form)
                        {
                            case SummaryForm summaryForm:
                                // Gọi phương thức LoadSummaryData
                                var summaryMethod = summaryForm.GetType().GetMethod("LoadSummaryData", BindingFlags.Public | BindingFlags.Instance);
                                if (summaryMethod != null)
                                {
                                    summaryMethod.Invoke(summaryForm, null);
                                }
                                break;

                            case ProductManagementForm productForm:
                                // Gọi các phương thức làm mới dữ liệu sản phẩm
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

                            case InventoryManagementForm inventoryForm:
                                // Gọi các phương thức làm mới dữ liệu kho
                                var inventoryLoadTransactionsMethod = inventoryForm.GetType().GetMethod("LoadTransactions", BindingFlags.Public | BindingFlags.Instance);
                                var inventoryLoadInventoryStatusMethod = inventoryForm.GetType().GetMethod("LoadInventoryStatus", BindingFlags.Public | BindingFlags.Instance);
                                var inventoryLoadProductsMethod = inventoryForm.GetType().GetMethod("LoadProducts", BindingFlags.NonPublic | BindingFlags.Instance);
                                var inventoryClearFieldsMethod = inventoryForm.GetType().GetMethod("ClearFields", BindingFlags.NonPublic | BindingFlags.Instance);
                                if (inventoryLoadTransactionsMethod != null)
                                {
                                    inventoryLoadTransactionsMethod.Invoke(inventoryForm, null);
                                }
                                if (inventoryLoadInventoryStatusMethod != null)
                                {
                                    inventoryLoadInventoryStatusMethod.Invoke(inventoryForm, null);
                                }
                                if (inventoryLoadProductsMethod != null)
                                {
                                    inventoryLoadProductsMethod.Invoke(inventoryForm, null);
                                }
                                if (inventoryClearFieldsMethod != null)
                                {
                                    inventoryClearFieldsMethod.Invoke(inventoryForm, null);
                                }
                                break;

                            case OrderManagementForm orderForm:
                                // Gọi các phương thức làm mới dữ liệu đơn hàng
                                var loadOrdersMethod = orderForm.GetType().GetMethod("LoadOrders", BindingFlags.NonPublic | BindingFlags.Instance);
                                var loadCustomersMethod = orderForm.GetType().GetMethod("LoadCustomers", BindingFlags.NonPublic | BindingFlags.Instance);
                                var loadProductsMethod = orderForm.GetType().GetMethod("LoadProducts", BindingFlags.NonPublic | BindingFlags.Instance);
                                var clearFieldsMethod = orderForm.GetType().GetMethod("ClearFields", BindingFlags.NonPublic | BindingFlags.Instance);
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
                                if (clearFieldsMethod != null)
                                {
                                    clearFieldsMethod.Invoke(orderForm, null);
                                }
                                else
                                {
                                    // Xóa các trường nhập liệu nếu không có ClearFields
                                    var txtDeliveryAddress = orderForm.GetType().GetField("txtDeliveryAddress", BindingFlags.NonPublic | BindingFlags.Instance)?.GetValue(orderForm) as TextBox;
                                    var txtNotes = orderForm.GetType().GetField("txtNotes", BindingFlags.NonPublic | BindingFlags.Instance)?.GetValue(orderForm) as TextBox;
                                    var orderDetailsTable = orderForm.GetType().GetField("orderDetailsTable", BindingFlags.NonPublic | BindingFlags.Instance)?.GetValue(orderForm) as DataTable;
                                    if (txtDeliveryAddress != null) txtDeliveryAddress.Text = "";
                                    if (txtNotes != null) txtNotes.Text = "";
                                    if (orderDetailsTable != null) orderDetailsTable.Clear();
                                }
                                // Cập nhật tổng giá trị đơn hàng
                                var updateTotalMethod = orderForm.GetType().GetMethod("UpdateTotal", BindingFlags.NonPublic | BindingFlags.Instance);
                                if (updateTotalMethod != null)
                                {
                                    updateTotalMethod.Invoke(orderForm, null);
                                }
                                break;

                            case CustomerManagementForm customerForm:
                                // Gọi các phương thức làm mới dữ liệu khách hàng
                                var customerMethod = customerForm.GetType().GetMethod("LoadCustomers", BindingFlags.Public | BindingFlags.Instance);
                                var customerClearFieldsMethod = customerForm.GetType().GetMethod("ClearFields", BindingFlags.NonPublic | BindingFlags.Instance);
                                if (customerMethod != null)
                                {
                                    customerMethod.Invoke(customerForm, null);
                                }
                                if (customerClearFieldsMethod != null)
                                {
                                    customerClearFieldsMethod.Invoke(customerForm, null);
                                }
                                break;

                            case ReportForm reportForm:
                                // Gọi phương thức làm mới báo cáo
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

                            case PersonalAccountManagementForm profileForm:
                                // Gọi phương thức làm mới thông tin hồ sơ
                                var profileMethod = profileForm.GetType().GetMethod("LoadUserProfile", BindingFlags.Public | BindingFlags.Instance);
                                if (profileMethod != null)
                                {
                                    profileMethod.Invoke(profileForm, null);
                                }
                                break;
                        }
                        form.Refresh(); // Làm mới giao diện form
                    }
                }
            }
            catch (Exception ex)
            {
                // Hiển thị thông báo lỗi nếu không làm mới được tab
                MessageBox.Show($"Lỗi làm mới tab {tab.Text}: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Xử lý sự kiện khi chuyển đổi giữa các tab
        private void tabControlEmployee_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (tabControlEmployee.SelectedTab != null)
            {
                RefreshFormInTab(tabControlEmployee.SelectedTab); // Làm mới form trong tab được chọn
            }
        }

        // Xử lý sự kiện Tick của timer để cập nhật thời gian
        private void Timer_Tick(object sender, EventArgs e)
        {
            UpdateStatusBar(); // Cập nhật thanh trạng thái
        }

        // Cập nhật thông tin trên thanh trạng thái
        private void UpdateStatusBar()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open(); // Mở kết nối đến cơ sở dữ liệu
                    // Lấy tên người dùng từ UserID
                    string query = "SELECT Username FROM Users WHERE UserID = @UserID";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@UserID", loggedInUserId);
                        string username = cmd.ExecuteScalar()?.ToString() ?? "Employee"; // Mặc định là "Employee" nếu không tìm thấy
                        lblUser.Text = $"Người dùng: {username}"; // Cập nhật nhãn người dùng
                    }
                    lblConnection.Text = "Kết nối: Đã kết nối"; // Cập nhật trạng thái kết nối
                }
            }
            catch (Exception ex)
            {
                // Hiển thị thông báo lỗi nếu không kết nối được
                MessageBox.Show($"Lỗi kết nối cơ sở dữ liệu: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                lblUser.Text = "Người dùng: Employee"; // Mặc định nếu lỗi
                lblConnection.Text = "Kết nối: Lỗi"; // Cập nhật trạng thái lỗi
            }
            lblDateTime.Text = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss"); // Cập nhật thời gian hiện tại
        }

        // Xử lý sự kiện khi nhấn nút Đăng xuất
        private void btnLogout_Click(object sender, EventArgs e)
        {
            // Xác nhận trước khi đăng xuất
            if (MessageBox.Show("Bạn có chắc chắn muốn đăng xuất?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                this.Close(); // Đóng form hiện tại
                LoginForm loginForm = new LoginForm(); // Mở form đăng nhập
                loginForm.Show();
            }
        }

        // Xử lý sự kiện khi form đang đóng
        private void EmployeeMainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (e.CloseReason == CloseReason.UserClosing)
            {
                // Xác nhận trước khi đóng ứng dụng
                if (MessageBox.Show("Bạn có muốn đóng ứng dụng?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                {
                    e.Cancel = true; // Hủy đóng form nếu người dùng chọn No
                }
            }
        }

        // Xử lý sự kiện khi form được tải
        private void EmployeeMainForm_Load(object sender, EventArgs e)
        {
            // Ghi log số lượng và tên các tab
            Console.WriteLine($"Số tab hiện tại: {tabControlEmployee.TabPages.Count}");
            foreach (TabPage tab in tabControlEmployee.TabPages)
            {
                Console.WriteLine($"Tab: {tab.Text}");
            }
            if (tabControlEmployee.TabPages.Count > 0)
            {
                tabControlEmployee.SelectedIndex = 0; // Chọn tab đầu tiên
                RefreshFormInTab(tabControlEmployee.SelectedTab); // Làm mới tab được chọn
            }
        }
    }
}