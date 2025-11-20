using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VirtualCardManagementSystem.CORE.Entities;
using VirtualCardManagementSystem.CORE.Enum;
using VirtualCardManagementSystem.CORE.ValueObjects;
using VirtualCardManagementSystem.CORE.ValueObjects.CustomerID;

namespace VirtualCardManagementSystem.CORE.Interface
{
    public interface ITransactionRepository : IRepository<Transaction, TransactionID>
    {
        Task<IEnumerable<Transaction>> GetTransactionsByCardIdAsync(VirtualAccountID cardId, CancellationToken cancellationToken = default);
        Task<IEnumerable<Transaction>> GetTransactionsByCustomerIdAsync(CustomerID customerId, CancellationToken cancellationToken = default);
        Task<IEnumerable<Transaction>> GetTransactionsByDateRangeAsync(VirtualAccountID cardId, DateTime startDate, DateTime endDate, CancellationToken cancellationToken = default);
        Task<IEnumerable<Transaction>> GetTransactionsByStatusAsync(TransactionStatus status, CancellationToken cancellationToken = default);
        Task<decimal> GetDailySpendingAsync(VirtualAccountID cardId, DateTime date, CancellationToken cancellationToken = default);
    }

}
