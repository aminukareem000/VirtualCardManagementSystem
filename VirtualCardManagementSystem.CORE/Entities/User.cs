using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VirtualCardManagementSystem.CORE.Enum;


namespace VirtualCardManagementSystem.CORE.Entities
{
    public class User
    {
        public Guid UserID { get; private set; }
        public string UserName { get; private set; }
        public UserRole Role { get; private set; }
        public List<string> Permissions { get; private set; }
        public DateTime CreatedAt { get; private set; }

        // Navigation property for audit logs
        private readonly List<AuditLog> _auditLogs = new();
        public IReadOnlyCollection<AuditLog> AuditLogs => _auditLogs.AsReadOnly();

        // Private constructor for EF Core
        //private User() { }

        public User(Guid userID, string username, UserRole role, List<string> permissions)
        {
            UserID = userID;
            UserName = username ?? throw new ArgumentNullException(nameof(username));
            Role = role;
            Permissions = permissions ?? new List<string>();
            CreatedAt = DateTime.UtcNow;
        }

        // Domain methods
        public void GrantPermission(string permission)
        {
            if (string.IsNullOrWhiteSpace(permission))
                throw new ArgumentException("Permission cannot be null or empty", nameof(permission));

            if (!Permissions.Contains(permission))
                Permissions.Add(permission);
        }

        public void RevokePermission(string permission)
        {
            Permissions.Remove(permission);
        }

        public bool HasPermission(string permission)
        {
            return Permissions.Contains(permission);
        }

        public void ChangeRole(UserRole newRole)
        {
            Role = newRole;
        }

        public void AddAuditLog(AuditLog log)
        {
            if (log == null)
                throw new ArgumentNullException(nameof(log));

            _auditLogs.Add(log);
        }
    }
}
