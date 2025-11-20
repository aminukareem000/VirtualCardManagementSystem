using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VirtualCardManagementSystem.CORE.ValueObjects;

namespace VirtualCardManagementSystem.CORE.Exceptions
{

    public sealed class CardNotActiveException : DomainException
    {
        public VirtualAccountID CardId { get; }

        public CardNotActiveException(VirtualAccountID cardId)
            : base($"Card {cardId} is not active")
        {
            CardId = cardId;
        }
    }
}
