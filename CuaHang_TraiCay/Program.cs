using System;
using System.Windows.Forms;

namespace FruitStoreManagement
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new LoginForm()); // Chạy LoginForm thay vì MainForm
        }
    }
}