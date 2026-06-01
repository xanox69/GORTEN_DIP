using System;
using System.Collections.ObjectModel;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using GORTEN.Database;

namespace GORTEN.Pages
{
    public partial class ContractsPage : Page
    {
        private ObservableCollection<ContractViewModel> allContracts = new ObservableCollection<ContractViewModel>();
        private ContractViewModel selectedContract;

        public ContractsPage()
        {
            InitializeComponent();
            LoadData();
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

        private void LoadData()
        {
            try
            {
                string query = @"SELECT c.*, cust.Name as CustomerName 
                               FROM Contracts c 
                               LEFT JOIN Customers cust ON c.CustomerId = cust.Id
                               ORDER BY c.Id DESC";
                DataTable dt = DatabaseHelper.ExecuteQuery(query);

                allContracts.Clear();
                foreach (DataRow row in dt.Rows)
                {
                    allContracts.Add(new ContractViewModel
                    {
                        Id = Convert.ToInt32(row["Id"]),
                        CustomerId = row["CustomerId"] == DBNull.Value ? 0 : Convert.ToInt32(row["CustomerId"]),
                        CustomerName = row["CustomerName"]?.ToString(),
                        TenderName = row["TenderName"]?.ToString(),
                        Amount = row["Amount"] == DBNull.Value ? 0 : Convert.ToDecimal(row["Amount"]),
                        Status = row["Status"]?.ToString(),
                        Link = row["Link"]?.ToString(),
                        ConclusionDate = row["ConclusionDate"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(row["ConclusionDate"]),
                        ExecutionDeadline = row["ExecutionDeadline"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(row["ExecutionDeadline"]),
                        SubmissionDate = row["SubmissionDate"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(row["SubmissionDate"]),
                        LossReason = row["LossReason"]?.ToString(),
                        ExecutionStatus = row["ExecutionStatus"]?.ToString()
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
                if (cmbStatusFilter == null || txtSearch == null || cardsItemsControl == null)
                    return;

                string searchText = txtSearch.Text?.Trim();
                if (searchText == "Поиск по названию..." || searchText == null)
                    searchText = "";

                string statusFilter = "Все";
                if (cmbStatusFilter.SelectedItem != null)
                    statusFilter = (cmbStatusFilter.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? "Все";

                string executionFilter = "Все";
                if (cmbExecutionFilter.SelectedItem != null)
                    executionFilter = (cmbExecutionFilter.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? "Все";

                var filtered = allContracts.Where(c =>
                {
                    if (statusFilter != "Все" && c.Status != statusFilter)
                        return false;

                    if (executionFilter != "Все")
                    {
                        if (string.IsNullOrEmpty(c.ExecutionStatus))
                            return false;
                        if (c.ExecutionStatus != executionFilter)
                            return false;
                    }

                    if (!string.IsNullOrEmpty(searchText))
                    {
                        if (c.TenderName == null || c.TenderName.IndexOf(searchText, StringComparison.OrdinalIgnoreCase) < 0)
                            return false;
                    }

                    return true;
                });

                cardsItemsControl.ItemsSource = filtered;
                selectedContract = null;

                lblCount.Text = $"Всего: {allContracts.Count}";

                if (filtered.Count() != allContracts.Count)
                {
                    lblFilteredCount.Text = $"Показано: {filtered.Count()}";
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

        private void Card_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            var card = sender as Border;
            if (card?.Tag is ContractViewModel contract)
            {
                selectedContract = contract;
            }
        }

        private void OpenLink_Click(object sender, MouseButtonEventArgs e)
        {
            if (sender is TextBlock textBlock && !string.IsNullOrEmpty(textBlock.Text))
            {
                try
                {
                    var psi = new System.Diagnostics.ProcessStartInfo
                    {
                        FileName = textBlock.Text,
                        UseShellExecute = true
                    };
                    System.Diagnostics.Process.Start(psi);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Не удалось открыть ссылку: {ex.Message}", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                }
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
            if (cmbExecutionFilter != null)
                cmbExecutionFilter.SelectedIndex = 0;
            Dispatcher.BeginInvoke(new Action(() => ApplyFilters()));
        }

        private void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new ContractEditWindow();
            if (dialog.ShowDialog() == true)
            {
                SaveContract(dialog, null);
                LoadData();
            }
        }

        private void BtnEdit_Click(object sender, RoutedEventArgs e)
        {
            if (selectedContract != null)
            {
                var dialog = new ContractEditWindow
                {
                    ContractId = selectedContract.Id,
                    CustomerId = selectedContract.CustomerId,
                    TenderName = selectedContract.TenderName,
                    Amount = selectedContract.Amount,
                    Status = selectedContract.Status,
                    Link = selectedContract.Link,
                    ConclusionDate = selectedContract.ConclusionDate,
                    ExecutionDeadline = selectedContract.ExecutionDeadline,
                    SubmissionDate = selectedContract.SubmissionDate,
                    LossReason = selectedContract.LossReason,
                    ExecutionStatus = selectedContract.ExecutionStatus
                };
                dialog.LoadDataForEdit();

                if (dialog.ShowDialog() == true)
                {
                    SaveContract(dialog, dialog.ContractId);
                    LoadData();
                }
            }
            else
            {
                MessageBox.Show("Выберите контракт для редактирования", "Внимание",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void SaveContract(ContractEditWindow dialog, int? contractId)
        {
            try
            {
                if (contractId.HasValue)
                {
                    string query = @"UPDATE Contracts SET 
                                    CustomerId = @CustomerId,
                                    TenderName = @TenderName,
                                    Amount = @Amount,
                                    Status = @Status,
                                    Link = @Link,
                                    ConclusionDate = @ConclusionDate,
                                    ExecutionDeadline = @ExecutionDeadline,
                                    SubmissionDate = @SubmissionDate,
                                    LossReason = @LossReason,
                                    ExecutionStatus = @ExecutionStatus
                                    WHERE Id = @Id";

                    var parameters = new SqlParameter[]
                    {
                        new SqlParameter("@Id", contractId.Value),
                        new SqlParameter("@CustomerId", dialog.CustomerId),
                        new SqlParameter("@TenderName", dialog.TenderName),
                        new SqlParameter("@Amount", dialog.Amount),
                        new SqlParameter("@Status", dialog.Status),
                        new SqlParameter("@Link", string.IsNullOrEmpty(dialog.Link) ? (object)DBNull.Value : dialog.Link),
                        new SqlParameter("@ConclusionDate", dialog.ConclusionDate.HasValue ? (object)dialog.ConclusionDate.Value : DBNull.Value),
                        new SqlParameter("@ExecutionDeadline", dialog.ExecutionDeadline.HasValue ? (object)dialog.ExecutionDeadline.Value : DBNull.Value),
                        new SqlParameter("@SubmissionDate", dialog.SubmissionDate.HasValue ? (object)dialog.SubmissionDate.Value : DBNull.Value),
                        new SqlParameter("@LossReason", string.IsNullOrEmpty(dialog.LossReason) ? (object)DBNull.Value : dialog.LossReason),
                        new SqlParameter("@ExecutionStatus", string.IsNullOrEmpty(dialog.ExecutionStatus) ? (object)DBNull.Value : dialog.ExecutionStatus)
                    };
                    DatabaseHelper.ExecuteNonQuery(query, parameters);
                }
                else
                {
                    string query = @"INSERT INTO Contracts (
                                    CustomerId, TenderName, Amount, Status, Link,
                                    ConclusionDate, ExecutionDeadline, SubmissionDate,
                                    LossReason, ExecutionStatus)
                                    VALUES (
                                    @CustomerId, @TenderName, @Amount, @Status, @Link,
                                    @ConclusionDate, @ExecutionDeadline, @SubmissionDate,
                                    @LossReason, @ExecutionStatus)";

                    var parameters = new SqlParameter[]
                    {
                        new SqlParameter("@CustomerId", dialog.CustomerId),
                        new SqlParameter("@TenderName", dialog.TenderName),
                        new SqlParameter("@Amount", dialog.Amount),
                        new SqlParameter("@Status", dialog.Status),
                        new SqlParameter("@Link", string.IsNullOrEmpty(dialog.Link) ? (object)DBNull.Value : dialog.Link),
                        new SqlParameter("@ConclusionDate", dialog.ConclusionDate.HasValue ? (object)dialog.ConclusionDate.Value : DBNull.Value),
                        new SqlParameter("@ExecutionDeadline", dialog.ExecutionDeadline.HasValue ? (object)dialog.ExecutionDeadline.Value : DBNull.Value),
                        new SqlParameter("@SubmissionDate", dialog.SubmissionDate.HasValue ? (object)dialog.SubmissionDate.Value : DBNull.Value),
                        new SqlParameter("@LossReason", string.IsNullOrEmpty(dialog.LossReason) ? (object)DBNull.Value : dialog.LossReason),
                        new SqlParameter("@ExecutionStatus", string.IsNullOrEmpty(dialog.ExecutionStatus) ? (object)DBNull.Value : dialog.ExecutionStatus)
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
            if (selectedContract != null)
            {
                if (MessageBox.Show($"Удалить контракт \"{selectedContract.TenderName}\"?", "Подтверждение",
                    MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
                {
                    try
                    {
                        string query = "DELETE FROM Contracts WHERE Id = @Id";
                        DatabaseHelper.ExecuteNonQuery(query, new SqlParameter("@Id", selectedContract.Id));
                        selectedContract = null;
                        LoadData();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Ошибка удаления: {ex.Message}", "Ошибка",
                            MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
            else
            {
                MessageBox.Show("Выберите контракт для удаления", "Внимание",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void BtnDetails_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            if (button?.Tag is ContractViewModel contract)
            {
                var detailsWindow = new ContractDetailsWindow(contract);
                detailsWindow.ShowDialog();
            }
        }
    }



    public class ContractViewModel
    {
        public int Id { get; set; }
        public int CustomerId { get; set; }
        public string CustomerName { get; set; }
        public string TenderName { get; set; }
        public decimal Amount { get; set; }
        public string Status { get; set; }
        public string Link { get; set; }
        public DateTime? ConclusionDate { get; set; }
        public DateTime? ExecutionDeadline { get; set; }
        public DateTime? SubmissionDate { get; set; }
        public string LossReason { get; set; }
        public string ExecutionStatus { get; set; }
    }
}