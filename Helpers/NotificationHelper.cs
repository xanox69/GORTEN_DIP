using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Threading;
using GORTEN.Database;
using GORTEN.Models;

namespace GORTEN.Helpers
{
    public class NotificationHelper
    {
        private DispatcherTimer timer;
        private Action<Notification> onNotificationTriggered;

        public NotificationHelper(Action<Notification> onTriggered)
        {
            onNotificationTriggered = onTriggered;
            timer = new DispatcherTimer();
            timer.Interval = TimeSpan.FromMinutes(5);
            timer.Tick += Timer_Tick;
        }

        public void Start()
        {
            CheckNotifications();
            timer.Start();
        }

        public void Stop()
        {
            timer.Stop();
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            CheckNotifications();
        }

        public void CheckNotifications()
        {
            string query = @"SELECT Id, ContractId, ReminderText, ReminderDateTime, IsSent 
                           FROM Notifications 
                           WHERE IsSent = 0 AND ReminderDateTime <= @CurrentTime";
            
            var parameters = new SqlParameter[]
            {
                new SqlParameter("@CurrentTime", DateTime.Now)
            };

            DataTable dt = DatabaseHelper.ExecuteQuery(query, parameters);

            foreach (DataRow row in dt.Rows)
            {
                var notification = new Notification
                {
                    Id = Convert.ToInt32(row["Id"]),
                    ContractId = Convert.ToInt32(row["ContractId"]),
                    ReminderText = row["ReminderText"].ToString(),
                    ReminderDateTime = Convert.ToDateTime(row["ReminderDateTime"]),
                    IsSent = false
                };

                onNotificationTriggered?.Invoke(notification);

                // Помечаем как отправленное
                string updateQuery = "UPDATE Notifications SET IsSent = 1 WHERE Id = @Id";
                DatabaseHelper.ExecuteNonQuery(updateQuery, new SqlParameter("@Id", notification.Id));
            }
        }

        public static List<Notification> GetAllNotifications()
        {
            string query = @"SELECT Id, ContractId, ReminderText, ReminderDateTime, IsSent 
                           FROM Notifications 
                           ORDER BY ReminderDateTime DESC";
            
            DataTable dt = DatabaseHelper.ExecuteQuery(query);
            List<Notification> notifications = new List<Notification>();

            foreach (DataRow row in dt.Rows)
            {
                notifications.Add(new Notification
                {
                    Id = Convert.ToInt32(row["Id"]),
                    ContractId = Convert.ToInt32(row["ContractId"]),
                    ReminderText = row["ReminderText"].ToString(),
                    ReminderDateTime = Convert.ToDateTime(row["ReminderDateTime"]),
                    IsSent = Convert.ToBoolean(row["IsSent"])
                });
            }

            return notifications;
        }

        public static int GetUnreadCount()
        {
            string query = "SELECT COUNT(*) FROM Notifications WHERE IsSent = 0 AND ReminderDateTime <= @CurrentTime";
            var result = DatabaseHelper.ExecuteScalar(query, new SqlParameter("@CurrentTime", DateTime.Now));
            return Convert.ToInt32(result);
        }
    }
}
