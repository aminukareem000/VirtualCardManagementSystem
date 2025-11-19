using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VirtualCardManagement.Core.Entities;
using VirtualCardManagementSystem.CORE.ValueObjects;
using VirtualCardManagementSystem.CORE.ValueObjects.CustomerID;

namespace VirtualCardManagementSystem.CORE.Interface
{
    public interface IVirtualCardRepository : IRepository<VirtualCard, VirtualAccountID>
    {
        Task<IEnumerable<VirtualCard>> GetCardsByCustomerIdAsync(CustomerID customerId, CancellationToken cancellationToken = default);
        Task<IEnumerable<VirtualCard>> GetActiveCardsByCustomerIdAsync(CustomerID customerId, CancellationToken cancellationToken = default);
        Task<VirtualCard> GetCardWithTransactionsAsync(VirtualAccountID cardId, CancellationToken cancellationToken = default);
        Task<bool> ExistsByCardNumberAsync(string maskedCardNumber, CancellationToken cancellationToken = default);
        Task<IEnumerable<VirtualCard>> GetExpiredCardsAsync(CancellationToken cancellationToken = default);
    }
}
