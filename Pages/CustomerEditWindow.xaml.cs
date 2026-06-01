using System.Windows;
using System.Windows.Controls;

namespace GORTEN.Pages
{
    public partial class CustomerEditWindow : Window
    {
        public int? CustomerId { get; set; }
        public string Name { get; set; }
        public string Inn { get; set; }
        public string ContactPerson { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public string Address { get; set; }

        public CustomerEditWindow()
        {
            InitializeComponent();
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            // Валидация
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Введите название заказчика", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Заполнение полей
            Name = txtName.Text.Trim();
            Inn = txtInn.Text.Trim();
            ContactPerson = txtContactPerson.Text.Trim();
            Phone = txtPhone.Text.Trim();
            Email = txtEmail.Text.Trim();
            Address = txtAddress.Text.Trim();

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
            lblTitle.Text = "✏️ Редактирование заказчика";
            txtName.Text = Name;
            txtInn.Text = Inn;
            txtContactPerson.Text = ContactPerson;
            txtPhone.Text = Phone;
            txtEmail.Text = Email;
            txtAddress.Text = Address;
        }
    }
}