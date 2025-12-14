using System;
using System.Collections.Generic;

namespace Znakomstva.Data.Models
{
    public class Message
    {
        public int Id { get; set; }
        public string Content { get; set; }
        public DateTime SentAt { get; set; } = DateTime.UtcNow;
        public bool IsRead { get; set; }

        // Исправлено: эти поля должны быть string (ID пользователя)
        public string SenderId { get; set; }
        public UserProfile Sender { get; set; }

        public string ReceiverId { get; set; }
        public UserProfile Receiver { get; set; }
    }
}
