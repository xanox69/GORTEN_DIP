using System;
using System.Collections.ObjectModel;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using GORTEN.Database;

namespace GORTEN.Pages
{
    public partial class SuppliersPage : Page
    {
        private ObservableCollection<SupplierViewModel> allSuppliers = new ObservableCollection<SupplierViewModel>();
        private ObservableCollection<SupplierViewModel> filteredSuppliers = new ObservableCollection<SupplierViewModel>();
        private SupplierViewModel selectedSupplier;

        public SuppliersPage()
        {
            InitializeComponent();
            LoadData();
            dgSuppliers.SelectionChanged += DgSuppliers_SelectionChanged;
            SetSearchPlaceholder();
        }

        private void SetSearchPlaceholder()
        {
            txtSearch.Text = "Поиск по названию...";
            txtSearch.Foreground = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromRgb(136, 136, 136));
            txtSearch.GotFocus += (s, e) =>
            {
                if (txtSearch.Text == "Поиск по названию...")
                {
                    txtSearch.Text = "";
                    txtSearch.Foreground = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromRgb(255, 255, 255));
                }
            };
            txtSearch.LostFocus += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(txtSearch.Text))
                {
                    txtSearch.Text = "Поиск по названию...";
                    txtSearch.Foreground = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromRgb(136, 136, 136));
                }
            };
        }

        private void DgSuppliers_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (dgSuppliers.SelectedItem is SupplierViewModel supplier)
                selectedSupplier = supplier;
        }

        private void LoadData()
        {
            try
            {
                string query = "SELECT * FROM Suppliers ORDER BY Id DESC";
                DataTable dt = DatabaseHelper.ExecuteQuery(query);

                allSuppliers.Clear();
                foreach (DataRow row in dt.Rows)
                {
                    allSuppliers.Add(new SupplierViewModel
                    {
                        Id = Convert.ToInt32(row["Id"]),
                        ProductGroup = row["ProductGroup"]?.ToString(),
                        EquipmentType = row["EquipmentType"]?.ToString(),
                        Name = row["Name"]?.ToString(),
                        Website = row["Website"]?.ToString(),
                        Contacts = row["Contacts"]?.ToString(),
                        Status = row["Status"]?.ToString(),
                        Inn = row["Inn"]?.ToString(),
                        Email = row["Email"]?.ToString()
                    });
                }

                Dispatcher.BeginInvoke(new Action(() => ApplyFilters()));
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ApplyFilters()
        {
            try
            {
                if (cmbStatusFilter == null || txtSearch == null || dgSuppliers == null)
                    return;

                filteredSuppliers.Clear();

                string searchText = txtSearch.Text?.Trim();
                if (searchText == "Поиск по названию..." || searchText == null)
                    searchText = "";

                string statusFilter = "Все";
                if (cmbStatusFilter.SelectedItem != null)
                    statusFilter = (cmbStatusFilter.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? "Все";

                var filtered = allSuppliers.Where(s =>
                {
                    if (statusFilter != "Все" && s.Status != statusFilter)
                        return false;

                    if (!string.IsNullOrEmpty(searchText))
                    {
                        if (s.Name == null || s.Name.IndexOf(searchText, StringComparison.OrdinalIgnoreCase) < 0)
                            return false;
                    }

                    return true;
                });

                foreach (var item in filtered)
                    filteredSuppliers.Add(item);

                dgSuppliers.ItemsSource = filteredSuppliers;
                lblCount.Text = $"Всего: {allSuppliers.Count}";

                if (filteredSuppliers.Count != allSuppliers.Count)
                {
                    lblFilteredCount.Text = $"Показано: {filteredSuppliers.Count}";
                    lblFilteredCount.Visibility = Visibility.Visible;
                }
                else
                {
                    lblFilteredCount.Visibility = Visibility.Collapsed;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка фильтрации: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void FilterChanged(object sender, SelectionChangedEventArgs e)
        {
            Dispatcher.BeginInvoke(new Action(() => ApplyFilters()));
        }

        private void TxtSearch_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (txtSearch.Text != "Поиск по названию...")
                Dispatcher.BeginInvoke(new Action(() => ApplyFilters()));
        }

        private void BtnResetFilters_Click(object sender, RoutedEventArgs e)
        {
            SetSearchPlaceholder();
            if (cmbStatusFilter != null)
                cmbStatusFilter.SelectedIndex = 0;
            Dispatcher.BeginInvoke(new Action(() => ApplyFilters()));
        }

        private void BtnDetails_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            if (button?.Tag is SupplierViewModel supplier)
            {
                var detailsWindow = new SupplierDetailsWindow(supplier);
                detailsWindow.ShowDialog();
            }
        }

        private void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new SupplierEditWindow();
            if (dialog.ShowDialog() == true)
            {
                SaveSupplier(dialog, null);
                LoadData();
            }
        }

        private void BtnEdit_Click(object sender, RoutedEventArgs e)
        {
            if (selectedSupplier != null)
            {
                var dialog = new SupplierEditWindow
                {
                    SupplierId = selectedSupplier.Id,
                    ProductGroup = selectedSupplier.ProductGroup,
                    EquipmentType = selectedSupplier.EquipmentType,
                    Name = selectedSupplier.Name,
                    Website = selectedSupplier.Website,
                    Contacts = selectedSupplier.Contacts,
                    Status = selectedSupplier.Status,
                    Inn = selectedSupplier.Inn,
                    Email = selectedSupplier.Email
                };
                dialog.LoadDataForEdit();

                if (dialog.ShowDialog() == true)
                {
                    SaveSupplier(dialog, dialog.SupplierId);
                    LoadData();
                }
            }
            else
            {
                MessageBox.Show("Выберите поставщика для редактирования", "Внимание",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void SaveSupplier(SupplierEditWindow dialog, int? supplierId)
        {
            try
            {
                if (supplierId.HasValue)
                {
                    string query = @"UPDATE Suppliers SET 
                                    ProductGroup = @ProductGroup,
                                    EquipmentType = @EquipmentType,
                                    Name = @Name,
                                    Website = @Website,
                                    Contacts = @Contacts,
                                    Status = @Status,
                                    Inn = @Inn,
                                    Email = @Email
                                    WHERE Id = @Id";

                    var parameters = new SqlParameter[]
                    {
                        new SqlParameter("@Id", supplierId.Value),
                        new SqlParameter("@ProductGroup", string.IsNullOrEmpty(dialog.ProductGroup) ? (object)DBNull.Value : dialog.ProductGroup),
                        new SqlParameter("@EquipmentType", string.IsNullOrEmpty(dialog.EquipmentType) ? (object)DBNull.Value : dialog.EquipmentType),
                        new SqlParameter("@Name", dialog.Name),
                        new SqlParameter("@Website", string.IsNullOrEmpty(dialog.Website) ? (object)DBNull.Value : dialog.Website),
                        new SqlParameter("@Contacts", string.IsNullOrEmpty(dialog.Contacts) ? (object)DBNull.Value : dialog.Contacts),
                        new SqlParameter("@Status", string.IsNullOrEmpty(dialog.Status) ? (object)DBNull.Value : dialog.Status),
                        new SqlParameter("@Inn", string.IsNullOrEmpty(dialog.Inn) ? (object)DBNull.Value : dialog.Inn),
                        new SqlParameter("@Email", string.IsNullOrEmpty(dialog.Email) ? (object)DBNull.Value : dialog.Email)
                    };
                    DatabaseHelper.ExecuteNonQuery(query, parameters);
                }
                else
                {
                    string query = @"INSERT INTO Suppliers (ProductGroup, EquipmentType, Name, Website, Contacts, Status, Inn, Email) 
                                   VALUES (@ProductGroup, @EquipmentType, @Name, @Website, @Contacts, @Status, @Inn, @Email)";

                    var parameters = new SqlParameter[]
                    {
                        new SqlParameter("@ProductGroup", string.IsNullOrEmpty(dialog.ProductGroup) ? (object)DBNull.Value : dialog.ProductGroup),
                        new SqlParameter("@EquipmentType", string.IsNullOrEmpty(dialog.EquipmentType) ? (object)DBNull.Value : dialog.EquipmentType),
                        new SqlParameter("@Name", dialog.Name),
                        new SqlParameter("@Website", string.IsNullOrEmpty(dialog.Website) ? (object)DBNull.Value : dialog.Website),
                        new SqlParameter("@Contacts", string.IsNullOrEmpty(dialog.Contacts) ? (object)DBNull.Value : dialog.Contacts),
                        new SqlParameter("@Status", string.IsNullOrEmpty(dialog.Status) ? (object)DBNull.Value : dialog.Status),
                        new SqlParameter("@Inn", string.IsNullOrEmpty(dialog.Inn) ? (object)DBNull.Value : dialog.Inn),
                        new SqlParameter("@Email", string.IsNullOrEmpty(dialog.Email) ? (object)DBNull.Value : dialog.Email)
                    };
                    DatabaseHelper.ExecuteNonQuery(query, parameters);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            // Проверяем, выбран ли поставщик
            if (selectedSupplier != null)
            {
                // Запрашиваем подтверждение удаления
                if (MessageBox.Show($"Удалить поставщика \"{selectedSupplier.Name}\"?", "Подтверждение",
                    MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
                {
                    try
                    {
                        // SQL-запрос на удаление поставщика по ID
                        string query = "DELETE FROM Suppliers WHERE Id = @Id";
                        DatabaseHelper.ExecuteNonQuery(query, new SqlParameter("@Id", selectedSupplier.Id));

                        selectedSupplier = null; // Сбрасываем выбранного поставщика
                        LoadData();              // Обновляем таблицу
                    }
                    catch (Exception ex)
                    {
                        // Выводим сообщение об ошибке
                        MessageBox.Show($"Ошибка удаления: {ex.Message}", "Ошибка",
                            MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
            else
            {
                // Если поставщик не выбран - предупреждение
                MessageBox.Show("Выберите поставщика для удаления", "Внимание",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }
    }

    public class SupplierViewModel
    {
        public int Id { get; set; }
        public string ProductGroup { get; set; }
        public string EquipmentType { get; set; }
        public string Name { get; set; }
        public string Website { get; set; }
        public string Contacts { get; set; }
        public string Status { get; set; }
        public string Inn { get; set; }
        public string Email { get; set; }
    }
}