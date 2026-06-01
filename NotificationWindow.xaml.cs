using System.Collections.Generic;
using System.Windows;
using GORTEN.Models;

namespace GORTEN
{
    public partial class NotificationWindow : Window
    {
        public NotificationWindow(List<Notification> notifications)
        {
            InitializeComponent();
            itemsControl.ItemsSource = notifications;
        }
    }
}