using System;
using System.Windows;
using System.Windows.Input;

namespace GORTEN.Pages
{
    public partial class ContractDetailsWindow : Window
    {
        public ContractDetailsWindow(ContractViewModel contract)
        {
            InitializeComponent();
            LoadData(contract);
            DataContext = this;
        }

        public string StatusColor { get; set; } = "Green";
        public string ExecStatusColor { get; set; } = "Blue";

        private void LoadData(ContractViewModel contract)
        {
            txtId.Text = contract.Id.ToString();
            txtCustomerName.Text = contract.CustomerName ?? "—";
            txtTenderName.Text = contract.TenderName ?? "—";
            txtAmount.Text = $"{contract.Amount:N2} ₽";
            txtLink.Text = string.IsNullOrEmpty(contract.Link) ? "—" : contract.Link;

            // Статус контракта
            txtStatus.Text = contract.Status ?? "—";
            if (contract.Status == "Выигран")
                StatusColor = "Green";
            else if (contract.Status == "Проигран")
                StatusColor = "Red";

            // Блок для выигранного контракта
            if (contract.Status == "Выигран")
            {
                pnlWon.Visibility = Visibility.Visible;
                pnlLost.Visibility = Visibility.Collapsed;

                txtConclusionDate.Text = contract.ConclusionDate?.ToString("dd.MM.yyyy") ?? "—";
                txtExecutionDeadline.Text = contract.ExecutionDeadline?.ToString("dd.MM.yyyy") ?? "—";
                txtExecutionStatus.Text = contract.ExecutionStatus ?? "—";

                if (contract.ExecutionStatus == "В работе")
                    ExecStatusColor = "Blue";
                else if (contract.ExecutionStatus == "Завершен")
                    ExecStatusColor = "Green";
                else if (contract.ExecutionStatus == "Просрочен")
                    ExecStatusColor = "Red";
            }
            else // Проигран
            {
                pnlWon.Visibility = Visibility.Collapsed;
                pnlLost.Visibility = Visibility.Visible;

                txtSubmissionDate.Text = contract.SubmissionDate?.ToString("dd.MM.yyyy") ?? "—";
                txtLossReason.Text = string.IsNullOrEmpty(contract.LossReason) ? "—" : contract.LossReason;
            }
        }

        private void BtnClose_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}