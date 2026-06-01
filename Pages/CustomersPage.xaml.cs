using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows;
using System.Windows.Controls;
using GORTEN.Database;

namespace GORTEN.Pages
{
    public partial class CustomersPage : Page
    {
        public CustomersPage()
        {
            InitializeComponent();
            LoadData();
        }

        private void LoadData()
        {
            string query = "SELECT * FROM Customers ORDER BY Id DESC";
            DataTable dt = DatabaseHelper.ExecuteQuery(query);
            dgCustomers.ItemsSource = dt.DefaultView;
        }

        private void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new CustomerEditWindow();
            if (dialog.ShowDialog() == true)
            {
                SaveCustomer(dialog, null);
                LoadData();
            }
        }

        private void BtnEdit_Click(object sender, RoutedEventArgs e)
        {
            if (dgCustomers.SelectedItem is DataRowView row)
            {
                var dialog = new CustomerEditWindow
                {
                    CustomerId = Convert.ToInt32(row["Id"]),
                    Name = row["Name"].ToString(),
                    Inn = row["Inn"].ToString(),
                    ContactPerson = row["ContactPerson"]?.ToString(),
                    Phone = row["Phone"]?.ToString(),
                    Email = row["Email"]?.ToString(),
                    Address = row["Address"]?.ToString()
                };
                dialog.LoadDataForEdit();

                if (dialog.ShowDialog() == true)
                {
                    SaveCustomer(dialog, dialog.CustomerId);
                    LoadData();
                }
            }
            else
            {
                MessageBox.Show("Выберите заказчика для редактирования", "Внимание",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void SaveCustomer(CustomerEditWindow dialog, int? customerId)
        {
            if (customerId.HasValue)
            {
                string query = @"UPDATE Customers SET 
                                Name = @Name,
                                Inn = @Inn,
                                ContactPerson = @ContactPerson,
                                Phone = @Phone,
                                Email = @Email,
                                Address = @Address
                                WHERE Id = @Id";

                SqlParameter[] parameters = new SqlParameter[]
                {
                    new SqlParameter("@Id", customerId.Value),
                    new SqlParameter("@Name", dialog.Name),
                    new SqlParameter("@Inn", string.IsNullOrEmpty(dialog.Inn) ? (object)DBNull.Value : dialog.Inn),
                    new SqlParameter("@ContactPerson", string.IsNullOrEmpty(dialog.ContactPerson) ? (object)DBNull.Value : dialog.ContactPerson),
                    new SqlParameter("@Phone", string.IsNullOrEmpty(dialog.Phone) ? (object)DBNull.Value : dialog.Phone),
                    new SqlParameter("@Email", string.IsNullOrEmpty(dialog.Email) ? (object)DBNull.Value : dialog.Email),
                    new SqlParameter("@Address", string.IsNullOrEmpty(dialog.Address) ? (object)DBNull.Value : dialog.Address)
                };
                DatabaseHelper.ExecuteNonQuery(query, parameters);
            }
            else
            {
                string query = @"INSERT INTO Customers (Name, Inn, ContactPerson, Phone, Email, Address) 
                               VALUES (@Name, @Inn, @ContactPerson, @Phone, @Email, @Address)";

                SqlParameter[] parameters = new SqlParameter[]
                {
                    new SqlParameter("@Name", dialog.Name),
                    new SqlParameter("@Inn", string.IsNullOrEmpty(dialog.Inn) ? (object)DBNull.Value : dialog.Inn),
                    new SqlParameter("@ContactPerson", string.IsNullOrEmpty(dialog.ContactPerson) ? (object)DBNull.Value : dialog.ContactPerson),
                    new SqlParameter("@Phone", string.IsNullOrEmpty(dialog.Phone) ? (object)DBNull.Value : dialog.Phone),
                    new SqlParameter("@Email", string.IsNullOrEmpty(dialog.Email) ? (object)DBNull.Value : dialog.Email),
                    new SqlParameter("@Address", string.IsNullOrEmpty(dialog.Address) ? (object)DBNull.Value : dialog.Address)
                };
                DatabaseHelper.ExecuteNonQuery(query, parameters);
            }
        }

        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (dgCustomers.SelectedItem is DataRowView row)
            {
                if (MessageBox.Show("Удалить выбранного заказчика?", "Подтверждение",
                    MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
                {
                    string query = "DELETE FROM Customers WHERE Id = @Id";
                    DatabaseHelper.ExecuteNonQuery(query, new SqlParameter("@Id", Convert.ToInt32(row["Id"])));
                    LoadData();
                }
            }
            else
            {
                MessageBox.Show("Выберите заказчика для удаления", "Внимание",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }
    }
}