using System.Text;
using System.Windows;
using ZooManagementApp.Services;

namespace ZooManagementApp.Views
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            TxtUserInfo.Text = $"Пользователь:\n{UserSession.FullName}\n\nРоль: {UserSession.RoleName}";
            MainFrame.Navigate(new MainPage());
        }

        private void BtnNavMain_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new MainPage());
        }

        private void BtnNavSettings_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new SettingsPage());
        }

        private void BtnLogout_Click(object sender, RoutedEventArgs e)
        {
            UserSession.Logout();
            LoginWindow login = new LoginWindow();
            login.Show();
            this.Close();
        }
    }
}