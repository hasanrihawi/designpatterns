using System;
using ApprovalCommon;

namespace Approval
{
    class EndOfChainExpenseHandler : IInfoUpdatedHandler
    {
        private EndOfChainExpenseHandler() { }

        public static EndOfChainExpenseHandler Instance
        {
            get { return _instance; }
        }

        public HandleResponse Handle(IEvent expenseReport)
        {
            return HandleResponse.Denied;
        }

        public void RegisterNext(IInfoUpdatedHandler next)
        {
            throw new InvalidOperationException("End of chain handler must be the end of the chain!");
        }

        private static readonly EndOfChainExpenseHandler _instance = new EndOfChainExpenseHandler();
    }
}
