using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VirtualCardManagementSystem.CORE.Entities;
using VirtualCardManagementSystem.CORE.ValueObjects;
using VirtualCardManagementSystem.CORE.ValueObjects.CustomerID;

namespace VirtualCardManagementSystem.CORE.Interface
{

    public interface IFundingRepository : IRepository<Funding, Guid>
    {
        Task<IEnumerable<Funding>> GetFundingsByCustomerIdAsync(CustomerID customerId, CancellationToken cancellationToken = default);
        Task<IEnumerable<Funding>> GetFundingsByCardIdAsync(VirtualAccountID cardId, CancellationToken cancellationToken = default);
        Task<IEnumerable<Funding>> GetFundingHistoryAsync(CustomerID customerId, DateTime startDate, DateTime endDate, CancellationToken cancellationToken = default);
    }
}
