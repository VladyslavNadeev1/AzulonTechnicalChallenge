using System;

namespace AzureLight.Core
{
    public sealed class EmberPurse
    {
        public event Action Changed;

        public int Amount { get; private set; }

        public EmberPurse(int startingAmount)
        {
            if (startingAmount < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(startingAmount));
            }

            Amount = startingAmount;
        }

        public bool CanSpend(int cost) => cost >= 0 && cost <= Amount;

        public void Earn(int embers)
        {
            if (embers < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(embers));
            }

            if (embers == 0)
            {
                return;
            }

            Amount += embers;
            Changed?.Invoke();
        }

        public void Spend(int cost)
        {
            if (!CanSpend(cost))
            {
                throw new InvalidOperationException($"Cannot spend {cost} embers out of {Amount}.");
            }

            if (cost == 0)
            {
                return;
            }

            Amount -= cost;
            Changed?.Invoke();
        }
    }
}
