using System;
using System.Data.SqlClient;
using System.Windows;
using System.Windows.Input;
using GORTEN.Database;
using GORTEN.Models;

namespace GORTEN
{
    public partial class LoginWindow : Window
    {
        public LoginWindow()
        {
            InitializeComponent();

            // Установка фокуса на поле логина
            Loaded += (s, e) => txtLogin.Focus();
        }

        // Перетаскивание окна
        private void Window_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (e.ButtonState == MouseButtonState.Pressed)
                this.DragMove();
        }

        // Закрытие окна
        private void BtnClose_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }

        private void BtnLogin_Click(object sender, RoutedEventArgs e)
        {
            string login = txtLogin.Text.Trim();
            string password = txtPassword.Password;

            if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(password))
            {
                ShowError("Введите логин и пароль!");
                return;
            }

            try
            {
                using (SqlConnection connection = new SqlConnection(DatabaseHelper.ConnectionString))
                {
                    connection.Open();

                    // Прямое сравнение паролей (без хэширования)
                    string query = @"SELECT u.Id, u.LastName, u.FirstName, u.Patronymic, 
                                           u.Login, u.RoleId, r.Name AS RoleName
                                    FROM Users u
                                    INNER JOIN Roles r ON u.RoleId = r.Id
                                    WHERE u.Login = @Login AND u.PasswordHash = @Password";

                    using (SqlCommand cmd = new SqlCommand(query, connection))
                    {
                        cmd.Parameters.AddWithValue("@Login", login);
                        cmd.Parameters.AddWithValue("@Password", password);

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                User user = new User
                                {
                                    Id = reader.GetInt32(0),
                                    LastName = reader.GetString(1),
                                    FirstName = reader.GetString(2),
                                    Patronymic = reader.IsDBNull(3) ? null : reader.GetString(3),
                                    Login = reader.GetString(4),
                                    RoleId = reader.GetInt32(5),
                                    RoleName = reader.GetString(6)
                                };

                                MainWindow mainWindow = new MainWindow(user);
                                mainWindow.Show();
                                this.Close();
                            }
                            else
                            {
                                ShowError("Неверный логин или пароль!");
                                txtPassword.Clear();
                                txtLogin.Focus();
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка подключения к базе данных:\n{ex.Message}",
                               "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ShowError(string message)
        {
            txtError.Text = message;
            errorBorder.Visibility = Visibility.Visible;

            // Плавное появление блока с ошибкой
            var animation = new System.Windows.Media.Animation.DoubleAnimation
            {
                From = 0,
                To = 1,
                Duration = TimeSpan.FromMilliseconds(200)
            };
            errorBorder.BeginAnimation(OpacityProperty, animation);
        }
    }
}