using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VirtualCardManagement.Core.Entities;
using VirtualCardManagementSystem.CORE.ValueObjects.CustomerID;

namespace VirtualCardManagementSystem.CORE.Interface
{
    public interface ICustomerRepository : IRepository<Customer, CustomerID>
    {
        Task<Customer> GetByEmailAsync(string email, CancellationToken cancellationToken = default);
        Task<bool> ExistsByEmailAsync(string email, CancellationToken cancellationToken = default);
        Task<IEnumerable<Customer>> GetCustomersByKycLevelAsync(Enum.KycLevel kycLevel, CancellationToken cancellationToken = default);
        Task<Customer> GetCustomerWithCardsAsync(CustomerID customerId, CancellationToken cancellationToken = default);
    }

}
