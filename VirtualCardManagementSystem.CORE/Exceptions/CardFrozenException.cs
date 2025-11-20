using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VirtualCardManagementSystem.CORE.ValueObjects;

namespace VirtualCardManagementSystem.CORE.Exceptions
{
    public sealed class CardFrozenException : DomainException
    {
        public VirtualAccountID CardId { get; }

        public CardFrozenException(VirtualAccountID cardId)
            : base($"Card {cardId} is frozen and cannot perform this operation")
        {
            CardId = cardId;
        }
    }

}
