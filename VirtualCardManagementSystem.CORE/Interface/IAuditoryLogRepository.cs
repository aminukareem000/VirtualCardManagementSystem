using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VirtualCardManagementSystem.CORE.Entities;

namespace VirtualCardManagementSystem.CORE.Interface
{
    public interface IAuditLogRepository
    {
        Task AddAsync(AuditLog auditLog, CancellationToken cancellationToken = default);
        Task<IEnumerable<AuditLog>> GetLogsByUserIdAsync(Guid userId, CancellationToken cancellationToken = default);
        Task<IEnumerable<AuditLog>> GetLogsByDateRangeAsync(DateTime startDate, DateTime endDate, CancellationToken cancellationToken = default);
        Task<IEnumerable<AuditLog>> GetLogsByActionAsync(string action, CancellationToken cancellationToken = default);
    }

}
