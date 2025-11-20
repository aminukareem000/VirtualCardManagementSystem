using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VirtualCardManagement.Core.Entities;
using VirtualCardManagementSystem.CORE.Enum;
using VirtualCardManagementSystem.CORE.Events.Base;
using VirtualCardManagementSystem.CORE.Events.Customers;
using VirtualCardManagementSystem.CORE.Interface;
using VirtualCardManagementSystem.CORE.ValueObjects;
using VirtualCardManagementSystem.CORE.ValueObjects.CustomerID;

namespace VirtualCardManagementSystem.CORE.Entities
{
    // public class PermissionRequest : IEntity
    public class PermissionRequest
    {
        private readonly List<IDomainEvent> _domainEvents = new();
        public IReadOnlyCollection<IDomainEvent> DomainEvents => _domainEvents.AsReadOnly();

        public PermissionRequestID RequestId { get; private set; }
        public CustomerID CustomerId { get; private set; }
        public CustomerType CustomerType { get; private set; }
        public int RequestedAdditionalAccounts { get; private set; }
        public string Reason { get; private set; }
        public ApprovalStatus Status { get; private set; }
        public UserID ApprovedBy { get; private set; }
        public DateTime? ApprovalDate { get; private set; }
        public string ApprovalComments { get; private set; }
        public string IpAddress { get; private set; }
        public string DeviceMetadata { get; private set; }
        public DateTime RequestedAt { get; private set; }

        // Navigation property
        public Customer Customer { get; private set; }

        private PermissionRequest() { }

        public PermissionRequest(
            PermissionRequestID requestId,
            CustomerID customerId,
            CustomerType customerType,
            int requestedAdditionalAccounts,
            string reason,
            string ipAddress,
            string deviceMetadata = null)
        {
            if (requestedAdditionalAccounts <= 0)
                throw new ArgumentException("Requested additional accounts must be greater than zero", nameof(requestedAdditionalAccounts));

            RequestId = requestId ?? throw new ArgumentNullException(nameof(requestId));
            CustomerId = customerId ?? throw new ArgumentNullException(nameof(customerId));
            CustomerType = customerType;
            RequestedAdditionalAccounts = requestedAdditionalAccounts;
            Reason = reason ?? string.Empty;
            Status = ApprovalStatus.Pending;
            IpAddress = ipAddress ?? string.Empty;
            DeviceMetadata = deviceMetadata ?? string.Empty;
            RequestedAt = DateTime.UtcNow;
        }

        public void Approve(UserID approver, string comments = null)
        {
            if (Status != ApprovalStatus.Pending)
                throw new InvalidOperationException($"Cannot approve request in {Status} status");

            ApprovedBy = approver ?? throw new ArgumentNullException(nameof(approver));
            Status = ApprovalStatus.Approved;
            ApprovalDate = DateTime.UtcNow;
            ApprovalComments = comments ?? string.Empty;

            AddDomainEvent(new AccountLimitIncreaseApprovedEvent(
                RequestId,
                CustomerId,
                RequestedAdditionalAccounts,
                approver
            ));
        }

        public void Reject(UserID rejector, string rejectionReason)
        {
            if (Status != ApprovalStatus.Pending)
                throw new InvalidOperationException($"Cannot reject request in {Status} status");

            ApprovedBy = rejector ?? throw new ArgumentNullException(nameof(rejector));
            Status = ApprovalStatus.Rejected;
            ApprovalDate = DateTime.UtcNow;
            ApprovalComments = rejectionReason ?? "No reason provided";

            AddDomainEvent(new AccountLimitIncreaseRejectedEvent(
                RequestId,
                CustomerId,
                rejector,
                rejectionReason
            ));
        }

        public bool IsPending() => Status == ApprovalStatus.Pending;
        public bool IsApproved() => Status == ApprovalStatus.Approved;
        public bool IsRejected() => Status == ApprovalStatus.Rejected;

        public void AddDomainEvent(IDomainEvent eventItem) => _domainEvents.Add(eventItem);
        public void RemoveDomainEvent(IDomainEvent eventItem) => _domainEvents.Remove(eventItem);
        public void ClearDomainEvents() => _domainEvents.Clear();
    }
}
