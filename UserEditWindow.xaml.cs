using System;
using System.Data;
using System.Windows;
using System.Windows.Controls;
using GORTEN.Database;

namespace GORTEN
{
    public partial class UserEditWindow : Window
    {
        public string LastName { get; private set; }
        public string FirstName { get; private set; }
        public string Patronymic { get; private set; }
        public string Login { get; private set; }
        public string Password { get; private set; }
        public int RoleId { get; private set; }

        private bool isEdit;

        public UserEditWindow()
        {
            InitializeComponent();
            LoadRoles();
            isEdit = false;
        }

        public UserEditWindow(string lastName, string firstName, string patronymic, string login, int roleId)
        {
            InitializeComponent();
            LoadRoles();

            txtLastName.Text = lastName;
            txtFirstName.Text = firstName;
            txtPatronymic.Text = patronymic;
            txtLogin.Text = login;

            foreach (ComboBoxItem item in cmbRole.Items)
            {
                if ((int)item.Tag == roleId)
                {
                    cmbRole.SelectedItem = item;
                    break;
                }
            }

            isEdit = true;
        }

        private void LoadRoles()
        {
            var dt = DatabaseHelper.ExecuteQuery("SELECT Id, Name FROM Roles");
            foreach (DataRow row in dt.Rows)
            {
                cmbRole.Items.Add(new ComboBoxItem
                {
                    Content = row["Name"].ToString(),
                    Tag = row["Id"]
                });
            }
        }

        private void BtnOk_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtLastName.Text) ||
                string.IsNullOrWhiteSpace(txtFirstName.Text) ||
                string.IsNullOrWhiteSpace(txtLogin.Text))
            {
                MessageBox.Show("Заполните все обязательные поля", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!isEdit && string.IsNullOrWhiteSpace(txtPassword.Password))
            {
                MessageBox.Show("Введите пароль", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            LastName = txtLastName.Text.Trim();
            FirstName = txtFirstName.Text.Trim();
            Patronymic = txtPatronymic.Text.Trim();
            Login = txtLogin.Text.Trim();
            Password = txtPassword.Password;
            RoleId = (int)((ComboBoxItem)cmbRole.SelectedItem).Tag;

            DialogResult = true;
            Close();
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }

        private void BtnClose_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}