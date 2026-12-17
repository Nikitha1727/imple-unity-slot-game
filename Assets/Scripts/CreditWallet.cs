using System;

namespace SimpleSlots
{
    public class CreditWallet
    {
        public long Balance { get; private set; }
        private readonly int startingCredits;

        public CreditWallet(int startingCredits)
        {
            if (startingCredits < 0) throw new ArgumentOutOfRangeException(nameof(startingCredits));
            this.startingCredits = startingCredits;
            Reset();
        }

        public bool TrySpend(int amount)
        {
            if (amount <= 0) throw new ArgumentOutOfRangeException(nameof(amount));
            if (Balance < amount) return false;
            Balance -= amount;
            return true;
        }

        public void AddPayout(int amount)
        {
            if (amount < 0) throw new ArgumentOutOfRangeException(nameof(amount));
            Balance = checked(Balance + amount);
        }

        public void Reset() { Balance = startingCredits; }
    }
}
