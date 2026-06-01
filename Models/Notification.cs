using System;

namespace GORTEN.Models
{
    public class Notification
    {
        public int Id { get; set; }
        public int ContractId { get; set; }
        public string ReminderText { get; set; }
        public DateTime ReminderDateTime { get; set; }
        public bool IsSent { get; set; }
    }
}
