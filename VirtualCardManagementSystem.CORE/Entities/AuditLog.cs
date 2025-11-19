using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VirtualCardManagement.Core.Entities;
using VirtualCardManagementSystem.CORE.Enum;

namespace VirtualCardManagementSystem.CORE.Entities
{
    public class AuditLog
    {
        public Guid LogId { get; private set; }
        public string Action { get; private set; }
        public Guid PerformedBy { get; private set; } // Can be AdminId or UserId
        public string PerformedByType { get; private set; } // "Admin" or "User"
        public DateTime Timestamp { get; private set; }
        public string IpAddress { get; private set; }
        public string Details { get; private set; }

        // Navigation property (polymorphic - can reference Admin or User)
        public User user { get; private set; }

        // Private constructor for EF Core
        //private AuditLog() { }

        public AuditLog(Guid logId, string action, Guid performedBy,
                       string performedByType, string ipAddress, string details = null)
        {
            LogId = logId;
            Action = action ?? throw new ArgumentNullException(nameof(action));
            PerformedBy = performedBy;
            PerformedByType = performedByType ?? throw new ArgumentNullException(nameof(performedByType));
            IpAddress = ipAddress ?? string.Empty;
            Details = details ?? string.Empty;
            Timestamp = DateTime.UtcNow;
        }

        public static AuditLog CreateForAdmin(Guid adminId, string action, string ipAddress, string details = null)
        {
            return new AuditLog(Guid.NewGuid(), action, adminId, "Admin", ipAddress, details);
        }

        public static AuditLog CreateForUser(UserID userId, string action, string ipAddress, string details = null)
        {
            return new AuditLog(Guid.NewGuid(), action, userId.Value, "User", ipAddress, details);
        }
    }
}

