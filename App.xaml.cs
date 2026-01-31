using System.Windows;
using SmartPharmacy.Database; // تأكد من وجود هذا السطر لاستدعاء الكلاس

namespace SmartPharmacy
{
    public partial class App : Application
    {
        // نحتاج لإضافة دالة OnStartup لتشغيل كود قاعدة البيانات
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            try
            {
                // استدعاء دالة تهيئة قاعدة البيانات وإنشاء ملف الـ admin
                DatabaseHelper.InitializeDatabase();
            }
            catch (System.Exception ex)
            {
                MessageBox.Show("فشل تشغيل قاعدة البيانات: " + ex.Message);
            }
        }
    }
}