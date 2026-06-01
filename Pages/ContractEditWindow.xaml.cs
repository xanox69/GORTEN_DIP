using System;
using System.Data;
using System.Windows;
using System.Windows.Controls;
using GORTEN.Database;

namespace GORTEN.Pages
{
    public partial class ContractEditWindow : Window
    {
        public int? ContractId { get; set; }
        public int CustomerId { get; set; }
        public string TenderName { get; set; }
        public decimal Amount { get; set; }
        public string Status { get; set; }
        public string Link { get; set; }
        public DateTime? ConclusionDate { get; set; }
        public DateTime? ExecutionDeadline { get; set; }
        public DateTime? SubmissionDate { get; set; }
        public string LossReason { get; set; }
        public string ExecutionStatus { get; set; }

        public ContractEditWindow()
        {
            InitializeComponent();
            LoadCustomers();
        }

        private void LoadCustomers()
        {
            DataTable dt = DatabaseHelper.ExecuteQuery("SELECT Id, Name FROM Customers ORDER BY Name");
            cmbCustomer.Items.Clear();
            foreach (DataRow row in dt.Rows)
            {
                cmbCustomer.Items.Add(new ComboBoxItem
                {
                    Content = row["Name"].ToString(),
                    Tag = row["Id"]
                });
            }
        }

        private void CmbStatus_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (cmbStatus.SelectedItem is ComboBoxItem selected)
            {
                bool isWon = selected.Content.ToString() == "Выигран";
                pnlWon.Visibility = isWon ? Visibility.Visible : Visibility.Collapsed;
                pnlLost.Visibility = isWon ? Visibility.Collapsed : Visibility.Visible;
            }
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            // Валидация
            if (cmbCustomer.SelectedItem == null)
            {
                MessageBox.Show("Выберите заказчика", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtTenderName.Text))
            {
                MessageBox.Show("Введите название тендера", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!decimal.TryParse(txtAmount.Text, out decimal amount))
            {
                MessageBox.Show("Введите корректную сумму", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Заполнение полей
            CustomerId = (int)((ComboBoxItem)cmbCustomer.SelectedItem).Tag;
            TenderName = txtTenderName.Text.Trim();
            Amount = amount;
            Status = (cmbStatus.SelectedItem as ComboBoxItem)?.Content.ToString() ?? "Выигран";
            Link = txtLink.Text.Trim();

            if (Status == "Выигран")
            {
                ConclusionDate = dpConclusionDate.SelectedDate;
                ExecutionDeadline = dpExecutionDeadline.SelectedDate;
                ExecutionStatus = (cmbExecutionStatus.SelectedItem as ComboBoxItem)?.Content.ToString();
                SubmissionDate = null;
                LossReason = null;
            }
            else
            {
                SubmissionDate = dpSubmissionDate.SelectedDate;
                LossReason = txtLossReason.Text.Trim();
                ConclusionDate = null;
                ExecutionDeadline = null;
                ExecutionStatus = null;
            }

            DialogResult = true;
            Close();
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }

        public void LoadDataForEdit()
        {
            lblTitle.Text = "✏️ Редактирование контракта";

            // Выбор заказчика
            foreach (ComboBoxItem item in cmbCustomer.Items)
            {
                if ((int)item.Tag == CustomerId)
                {
                    cmbCustomer.SelectedItem = item;
                    break;
                }
            }

            txtTenderName.Text = TenderName;
            txtAmount.Text = Amount.ToString("N2");
            txtLink.Text = Link;

            // Выбор статуса
            foreach (ComboBoxItem item in cmbStatus.Items)
            {
                if (item.Content.ToString() == Status)
                {
                    cmbStatus.SelectedItem = item;
                    break;
                }
            }

            // Заполнение полей для выигранного
            if (Status == "Выигран")
            {
                dpConclusionDate.SelectedDate = ConclusionDate;
                dpExecutionDeadline.SelectedDate = ExecutionDeadline;
                foreach (ComboBoxItem item in cmbExecutionStatus.Items)
                {
                    if (item.Content.ToString() == ExecutionStatus)
                    {
                        cmbExecutionStatus.SelectedItem = item;
                        break;
                    }
                }
            }
            else
            {
                dpSubmissionDate.SelectedDate = SubmissionDate;
                txtLossReason.Text = LossReason;
            }
        }
    }
}