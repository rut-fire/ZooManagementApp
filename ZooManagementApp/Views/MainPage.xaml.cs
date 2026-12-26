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
    /// Логика взаимодействия для MainPage.xaml
    /// </summary>
    public class AnimalItem
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Species { get; set; } = string.Empty;
        public int BirthYear { get; set; }
        public string Gender { get; set; } = string.Empty;
        public string HealthStatus { get; set; } = string.Empty;
        public string EnclosureName { get; set; } = string.Empty;
    }

    public partial class MainPage : Page
    {
        private bool _isLoaded = false;

        public MainPage()
        {
            InitializeComponent();
            ApplyRoleRestrictions();
            LoadEnclosures();
            _isLoaded = true;
            LoadAnimals();
        }

        private void ApplyRoleRestrictions()
        {
            if (!UserSession.IsAdmin)
                BtnDeleteAnimal.Visibility = Visibility.Collapsed;

            if (!UserSession.IsAdmin && !UserSession.IsVet)
                PanelVetActions.Visibility = Visibility.Collapsed;
        }

        private void LoadEnclosures()
        {
            CmbEnclosureFilter.Items.Clear();
            CmbEnclosureFilter.Items.Add("Все вольеры");

            try
            {
                using (var conn = new SqlConnection(DatabaseService.ConnectionString))
                {
                    conn.Open();
                    using (var cmd = new SqlCommand("SELECT Name FROM Enclosures ORDER BY Name", conn))
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            CmbEnclosureFilter.Items.Add(reader.GetString(0));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки вольеров:\n{ex.Message}", "Ошибка");
            }

            CmbEnclosureFilter.SelectedIndex = 0;
        }

        private void LoadAnimals()
        {
            if (!_isLoaded) return;

            string search = TxtSearch.Text.Trim();
            string health = CmbHealthFilter.SelectedIndex > 0
                ? (CmbHealthFilter.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? ""
                : "";
            string gender = CmbGenderFilter.SelectedIndex > 0
                ? (CmbGenderFilter.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? ""
                : "";
            string enclosure = CmbEnclosureFilter.SelectedIndex > 0
                ? CmbEnclosureFilter.SelectedItem?.ToString() ?? ""
                : "";

            string orderBy = CmbSort.SelectedIndex switch
            {
                1 => "a.Name ASC",
                2 => "a.Name DESC",
                3 => "a.Species ASC, a.Name ASC",
                4 => "a.BirthYear DESC",
                5 => "a.BirthYear ASC",
                _ => "a.Id ASC"
            };

            List<AnimalItem> list = new List<AnimalItem>();

            try
            {
                using (var conn = new SqlConnection(DatabaseService.ConnectionString))
                {
                    conn.Open();

                    string query = $@"
                        SELECT a.Id, a.Name, a.Species, a.BirthYear, a.Gender, a.HealthStatus,
                               ISNULL(e.Name, N'Не назначен') AS EnclosureName
                        FROM Animals a
                        LEFT JOIN Enclosures e ON a.EnclosureId = e.Id
                        WHERE (@search = '' OR a.Name LIKE '%' + @search + '%' OR a.Species LIKE '%' + @search + '%')
                          AND (@health = '' OR a.HealthStatus = @health)
                          AND (@gender = '' OR a.Gender = @gender)
                          AND (@enclosure = '' OR e.Name = @enclosure)
                        ORDER BY {orderBy}";

                    using (var cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@search", search);
                        cmd.Parameters.AddWithValue("@health", health);
                        cmd.Parameters.AddWithValue("@gender", gender);
                        cmd.Parameters.AddWithValue("@enclosure", enclosure);

                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                list.Add(new AnimalItem
                                {
                                    Id = reader.GetInt32(0),
                                    Name = reader.GetString(1),
                                    Species = reader.GetString(2),
                                    BirthYear = reader.GetInt32(3),
                                    Gender = reader.GetString(4),
                                    HealthStatus = reader.GetString(5),
                                    EnclosureName = reader.GetString(6)
                                });
                            }
                        }
                    }
                }

                DgAnimals.ItemsSource = list;
                TxtCount.Text = $"Найдено животных: {list.Count}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных:\n{ex.Message}", "Ошибка");
            }
        }

        private void FilterChanged(object sender, RoutedEventArgs e)
        {
            LoadAnimals();
        }

        private void BtnResetFilters_Click(object sender, RoutedEventArgs e)
        {
            _isLoaded = false;
            TxtSearch.Clear();
            CmbHealthFilter.SelectedIndex = 0;
            CmbGenderFilter.SelectedIndex = 0;
            CmbEnclosureFilter.SelectedIndex = 0;
            CmbSort.SelectedIndex = 0;
            _isLoaded = true;

            LoadAnimals();
        }

        private void BtnUpdateStatus_Click(object sender, RoutedEventArgs e)
        {
            if (DgAnimals.SelectedItem is not AnimalItem selected)
            {
                MessageBox.Show("Сначала выберите животное в таблице.", "Внимание");
                return;
            }

            string newStatus = (CmbNewStatus.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? "Здоров";

            using (var conn = new SqlConnection(DatabaseService.ConnectionString))
            {
                conn.Open();
                string query = "UPDATE Animals SET HealthStatus = @status WHERE Id = @id";
                using (var cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@status", newStatus);
                    cmd.Parameters.AddWithValue("@id", selected.Id);
                    cmd.ExecuteNonQuery();
                }
            }

            MessageBox.Show($"Статус животного «{selected.Name}» изменён на «{newStatus}».", "Готово");
            LoadAnimals();
        }

        private void BtnDeleteAnimal_Click(object sender, RoutedEventArgs e)
        {
            if (DgAnimals.SelectedItem is not AnimalItem selected)
            {
                MessageBox.Show("Сначала выберите животное для удаления.", "Внимание");
                return;
            }

            var result = MessageBox.Show(
                $"Удалить животное «{selected.Name}» ({selected.Species})?",
                "Подтверждение удаления",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result != MessageBoxResult.Yes) return;

            using (var conn = new SqlConnection(DatabaseService.ConnectionString))
            {
                conn.Open();
                using (var cmd = new SqlCommand("DELETE FROM Animals WHERE Id = @id", conn))
                {
                    cmd.Parameters.AddWithValue("@id", selected.Id);
                    cmd.ExecuteNonQuery();
                }
            }

            LoadAnimals();
        }
    }
}
