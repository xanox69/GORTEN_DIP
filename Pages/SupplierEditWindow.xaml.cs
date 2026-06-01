using System.Windows;
using System.Windows.Controls;

namespace GORTEN.Pages
{
    public partial class SupplierEditWindow : Window
    {
        public int? SupplierId { get; set; }
        public string ProductGroup { get; set; }
        public string EquipmentType { get; set; }
        public string Name { get; set; }
        public string Website { get; set; }
        public string Contacts { get; set; }
        public string Status { get; set; }
        public string Inn { get; set; }
        public string Email { get; set; }

        public SupplierEditWindow()
        {
            InitializeComponent();
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Введите название поставщика", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            Name = txtName.Text.Trim();
            ProductGroup = txtProductGroup.Text.Trim();
            EquipmentType = txtEquipmentType.Text.Trim();
            Website = txtWebsite.Text.Trim();
            Contacts = txtContacts.Text.Trim();
            Inn = txtInn.Text.Trim();
            Email = txtEmail.Text.Trim();
            Status = (cmbStatus.SelectedItem as ComboBoxItem)?.Content.ToString();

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
            lblTitle.Text = "✏️ Редактирование поставщика";
            txtName.Text = Name;
            txtProductGroup.Text = ProductGroup;
            txtEquipmentType.Text = EquipmentType;
            txtWebsite.Text = Website;
            txtContacts.Text = Contacts;
            txtInn.Text = Inn;
            txtEmail.Text = Email;

            for (int i = 0; i < cmbStatus.Items.Count; i++)
            {
                var item = cmbStatus.Items[i] as ComboBoxItem;
                if (item != null && item.Content.ToString() == Status)
                {
                    cmbStatus.SelectedIndex = i;
                    break;
                }
            }
        }
    }
}