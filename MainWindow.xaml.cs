using System.Windows;
using SmartPharmacy.ViewModels;

namespace SmartPharmacy
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            // ربط الأكشن الخاص بالنجاح لفتح الداشبورد
            if (this.DataContext is LoginViewModel vm)
            {
                vm.OnLoginSuccess = (role) =>
                {
                    // تأكد أن عندك نافذة اسمها DashboardWindow
                    DashboardWindow dashboard = new DashboardWindow(role);
                    dashboard.Show();
                    this.Close(); // إغلاق شاشة الدخول
                };
            }
        }
    }
}