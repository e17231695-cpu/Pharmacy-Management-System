using System.Windows;
using SmartPharmacy.ViewModels;

namespace SmartPharmacy
{
    public partial class DashboardWindow : Window
    {
        public DashboardWindow(string role)
        {
            InitializeComponent();

            // إنشاء الـ ViewModel وتمرير الصلاحية له
            var viewModel = new DashboardViewModel(role);

            // الاستماع لحدث الخروج (لإغلاق النافذة وفتح شاشة الدخول)
            viewModel.RequestClose += () =>
            {
                MainWindow loginScreen = new MainWindow();
                loginScreen.Show();
                this.Close();
            };

            // تعيين الـ DataContext
            this.DataContext = viewModel;
        }
    }
}