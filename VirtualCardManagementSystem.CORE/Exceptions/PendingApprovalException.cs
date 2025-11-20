using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VirtualCardManagementSystem.CORE.ValueObjects;

namespace VirtualCardManagementSystem.CORE.Exceptions
{
    public sealed class PendingApprovalException : DomainException
    {
        public PermissionRequestID RequestId { get; }

        public PendingApprovalException(PermissionRequestID requestId)
            : base($"A pending approval request exists (ID: {requestId}). Cannot create new accounts until request is processed.")
        {
            RequestId = requestId;
        }
    }
}
