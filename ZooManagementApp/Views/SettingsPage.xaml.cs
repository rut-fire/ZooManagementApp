using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using ZooManagementApp.Services;

namespace ZooManagementApp.Views
{
    /// <summary>
    /// Логика взаимодействия для SettingsPage.xaml
    /// </summary>
    public partial class SettingsPage : Page
    {
        public SettingsPage()
        {
            InitializeComponent();
            ShowRoleInfo();
        }

        private void ShowRoleInfo()
        {
            string rights = UserSession.RoleName switch
            {
                "Администратор" => "Полный доступ: просмотр, поиск, фильтры, сортировка, удаление животных, изменение статуса здоровья.",
                "Ветеринар" => "Просмотр, поиск, фильтры, сортировка и изменение статуса здоровья животных.",
                _ => "Только просмотр, поиск, фильтры и сортировка."
            };

            TxtRoleDescription.Text = $"Текущая роль: {UserSession.RoleName}\n{rights}";
        }

        private void CmbTheme_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (CmbTheme.SelectedIndex == 1)
            {
                Application.Current.Resources["PageBg"] = new SolidColorBrush(Color.FromRgb(30, 39, 46));
                Application.Current.Resources["CardBg"] = new SolidColorBrush(Color.FromRgb(47, 54, 64));
                Application.Current.Resources["TextMain"] = new SolidColorBrush(Colors.White);
            }
            else
            {
                Application.Current.Resources["PageBg"] = new SolidColorBrush(Color.FromRgb(245, 246, 250));
                Application.Current.Resources["CardBg"] = new SolidColorBrush(Colors.White);
                Application.Current.Resources["TextMain"] = new SolidColorBrush(Color.FromRgb(44, 62, 80));
            }
        }

        private void BtnChangePassword_Click(object sender, RoutedEventArgs e)
        {
            string newPass = TxtNewPassword.Password.Trim();
            if (string.IsNullOrEmpty(newPass))
            {
                MessageBox.Show("Введите новый пароль.", "Внимание");
                return;
            }

            using (var conn = new SqlConnection(DatabaseService.ConnectionString))
            {
                conn.Open();
                string query = "UPDATE Users SET Password = @password WHERE Id = @id";
                using (var cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@password", newPass);
                    cmd.Parameters.AddWithValue("@id", UserSession.UserId);
                    cmd.ExecuteNonQuery();
                }
            }

            MessageBox.Show("Пароль успешно изменён!", "Готово");
            TxtNewPassword.Clear();
        }
    }
}
