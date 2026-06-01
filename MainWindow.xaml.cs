using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using GORTEN.Helpers;
using GORTEN.Models;
using GORTEN.Pages;

namespace GORTEN
{
    public partial class MainWindow : Window
    {
        private User currentUser;
        private NotificationHelper notificationHelper;

        public MainWindow(User user)
        {
            InitializeComponent();
            currentUser = user;

            txtUserName.Text = user.FullName;
            txtUserRole.Text = user.RoleName;

            SetupMenu();
            ShowWelcome();
            StartNotifications();
        }

        private void SetupMenu()
        {
            menuPanel.Children.Clear();

            if (currentUser.RoleName == "Пользователь")
            {
                AddMenuButton("📋 Поставщики", () => contentFrame.Navigate(new SuppliersPage()));
                AddMenuButton("🏢 Заказчики", () => contentFrame.Navigate(new CustomersPage()));
                AddMenuButton("📄 Контракты", () => contentFrame.Navigate(new ContractsPage()));
                AddMenuButton("📎 Документы", () => contentFrame.Navigate(new DocumentsPage()));
                AddMenuButton("📚 Справочная информация", () => contentFrame.Navigate(new ReferencePage()));
                AddMenuButton("🧮 Калькулятор", () => contentFrame.Navigate(new CalculatorPage()));

                AddSeparator();
                AddMenuButton("🚪 Выход", () => Logout());
            }
            else if (currentUser.RoleName == "Бухгалтер")
            {
                AddMenuButton("📊 Отчетности", () => contentFrame.Navigate(new ReportsPage()));
                AddMenuButton("👥 Управление пользователями", () => contentFrame.Navigate(new UsersPage()));

                AddSeparator();
                AddMenuButton("🚪 Выход", () => Logout());
            }
        }

        private void AddMenuButton(string text, Action onClick)
        {
            Button btn = new Button
            {
                Content = text,
                Style = (Style)FindResource("NavButton"),
                HorizontalAlignment = HorizontalAlignment.Stretch,
                Margin = new Thickness(0, 2, 0, 2)
            };
            btn.Click += (s, e) => onClick();
            menuPanel.Children.Add(btn);
        }

        private void AddSeparator()
        {
            Border separator = new Border
            {
                Height = 1,
                Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#5C7A8A")),
                Margin = new Thickness(10, 10, 10, 10)
            };
            menuPanel.Children.Add(separator);
        }

        private void ShowWelcome()
        {
            contentFrame.Navigate(new WelcomePage());
        }

        private void StartNotifications()
        {
            notificationHelper = new NotificationHelper(OnNotificationTriggered);
            notificationHelper.Start();
            UpdateNotificationBadge();
        }

        private void BtnNotification_Click(object sender, RoutedEventArgs e)
        {
            var notifications = NotificationHelper.GetAllNotifications();

            if (notifications.Count == 0)
            {
                MessageBox.Show("Нет новых уведомлений", "Уведомления",
                    MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            NotificationWindow notificationWindow = new NotificationWindow(notifications);
            notificationWindow.ShowDialog();
            UpdateNotificationBadge();
        }

        private void OnNotificationTriggered(Notification notification)
        {
            Dispatcher.Invoke(() =>
            {
                MessageBox.Show(notification.ReminderText, "🔔 Напоминание",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                UpdateNotificationBadge();
            });
        }

        private void UpdateNotificationBadge()
        {
            int count = NotificationHelper.GetUnreadCount();
            if (count > 0)
            {
                txtNotificationCount.Text = count.ToString();
                badgeBorder.Visibility = Visibility.Visible;
            }
            else
            {
                badgeBorder.Visibility = Visibility.Collapsed;
            }
        }

        private void Logout()
        {
            notificationHelper?.Stop();

            if (MessageBox.Show("Вы уверены, что хотите выйти из системы?", "Выход",
                MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                // Полное закрытие приложения
                Application.Current.Shutdown();
            }
        }
    }
}