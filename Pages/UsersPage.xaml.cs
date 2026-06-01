using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows;
using System.Windows.Controls;
using GORTEN.Database;

namespace GORTEN.Pages
{
    public partial class UsersPage : Page
    {
        public UsersPage()
        {
            InitializeComponent();
            LoadData();
        }

        private void LoadData()
        {
            string query = @"SELECT u.Id, u.LastName, u.FirstName, u.Patronymic, u.Login, u.RoleId, r.Name as RoleName 
                           FROM Users u 
                           INNER JOIN Roles r ON u.RoleId = r.Id
                           ORDER BY u.Id";
            DataTable dt = DatabaseHelper.ExecuteQuery(query);
            dgUsers.ItemsSource = dt.DefaultView;
        }

        private void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new UserEditWindow();
            if (dialog.ShowDialog() == true)
            {
                string query = @"INSERT INTO Users (LastName, FirstName, Patronymic, Login, PasswordHash, RoleId) 
                               VALUES (@LastName, @FirstName, @Patronymic, @Login, @PasswordHash, @RoleId)";
                DatabaseHelper.ExecuteNonQuery(query,
                    new SqlParameter("@LastName", dialog.LastName),
                    new SqlParameter("@FirstName", dialog.FirstName),
                    new SqlParameter("@Patronymic", dialog.Patronymic ?? ""),
                    new SqlParameter("@Login", dialog.Login),
                    new SqlParameter("@PasswordHash", dialog.Password),
                    new SqlParameter("@RoleId", dialog.RoleId));
                LoadData();
            }
        }

        private void BtnEdit_Click(object sender, RoutedEventArgs e)
        {
            if (dgUsers.SelectedItem is DataRowView row)
            {
                var dialog = new UserEditWindow(
                    row["LastName"].ToString(),
                    row["FirstName"].ToString(),
                    row["Patronymic"].ToString(),
                    row["Login"].ToString(),
                    Convert.ToInt32(row["RoleId"])
                );

                if (dialog.ShowDialog() == true)
                {
                    string query = @"UPDATE Users SET LastName=@LastName, FirstName=@FirstName, 
                                   Patronymic=@Patronymic, Login=@Login, RoleId=@RoleId WHERE Id=@Id";
                    DatabaseHelper.ExecuteNonQuery(query,
                        new SqlParameter("@Id", Convert.ToInt32(row["Id"])),
                        new SqlParameter("@LastName", dialog.LastName),
                        new SqlParameter("@FirstName", dialog.FirstName),
                        new SqlParameter("@Patronymic", dialog.Patronymic ?? ""),
                        new SqlParameter("@Login", dialog.Login),
                        new SqlParameter("@RoleId", dialog.RoleId));
                    LoadData();
                }
            }
            else
            {
                MessageBox.Show("Выберите пользователя для редактирования", "Внимание",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (dgUsers.SelectedItem is DataRowView row)
            {
                if (MessageBox.Show("Удалить выбранного пользователя?", "Подтверждение",
                    MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
                {
                    string query = "DELETE FROM Users WHERE Id=@Id";
                    DatabaseHelper.ExecuteNonQuery(query, new SqlParameter("@Id", Convert.ToInt32(row["Id"])));
                    LoadData();
                }
            }
            else
            {
                MessageBox.Show("Выберите пользователя для удаления", "Внимание",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void BtnResetPassword_Click(object sender, RoutedEventArgs e)
        {
            if (dgUsers.SelectedItem is DataRowView row)
            {
                string newPassword = "123456";

                string query = "UPDATE Users SET PasswordHash=@PasswordHash WHERE Id=@Id";
                DatabaseHelper.ExecuteNonQuery(query,
                    new SqlParameter("@Id", Convert.ToInt32(row["Id"])),
                    new SqlParameter("@PasswordHash", newPassword));

                MessageBox.Show($"Пароль сброшен. Новый пароль: {newPassword}", "Успех",
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
            else
            {
                MessageBox.Show("Выберите пользователя для сброса пароля", "Внимание",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }
    }
}