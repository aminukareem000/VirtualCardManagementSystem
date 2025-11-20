using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace VirtualCardManagement.Core.Entities
{

    using VirtualCardManagementSystem.CORE.Entities;
    using VirtualCardManagementSystem.CORE.Enum;
    using VirtualCardManagementSystem.CORE.Events.Base;
    using VirtualCardManagementSystem.CORE.Interface;


    /// User Entity - Represents system administrators/internal users

    //public class User : IEntity
    public class User
    {
        private readonly List<IDomainEvent> _domainEvents = new();
        public IReadOnlyCollection<IDomainEvent> DomainEvents => _domainEvents.AsReadOnly();

        public UserID UserId { get; private set; }
        public string Username { get; private set; }
        public string PasswordHash { get; private set; }
        public UserRole Role { get; private set; }
        public List<string> Permissions { get; private set; }
        public DateTime CreatedAt { get; private set; }

        private readonly List<AuditLog> _auditLogs = new();
        public IReadOnlyCollection<AuditLog> AuditLogs => _auditLogs.AsReadOnly();

        private User() { }

        public User(UserID userId, string username, string passwordHash,
                   UserRole role, List<string> permissions)
        {
            UserId = userId ?? throw new ArgumentNullException(nameof(userId));
            Username = username ?? throw new ArgumentNullException(nameof(username));
            PasswordHash = passwordHash ?? throw new ArgumentNullException(nameof(passwordHash));
            Role = role;
            Permissions = permissions ?? new List<string>();
            CreatedAt = DateTime.UtcNow;
        }

        public void GrantPermission(string permission)
        {
            if (string.IsNullOrWhiteSpace(permission))
                throw new ArgumentException("Permission cannot be null or empty");

            if (!Permissions.Contains(permission))
                Permissions.Add(permission);
        }

        public void RevokePermission(string permission) => Permissions.Remove(permission);
        public bool HasPermission(string permission) => Permissions.Contains(permission);
        public void ChangeRole(UserRole newRole) => Role = newRole;

        public void AddDomainEvent(IDomainEvent eventItem) => _domainEvents.Add(eventItem);
        public void RemoveDomainEvent(IDomainEvent eventItem) => _domainEvents.Remove(eventItem);
        public void ClearDomainEvents() => _domainEvents.Clear();
    }
}