using System;
using System.Collections.Generic;

namespace AzureLight.Core
{
    public sealed class ShipLane
    {
        private readonly IReadOnlyList<IShip> _ships;
        private readonly Horizon _horizon;
        private readonly IRandomSource _random;
        private readonly List<IShip> _candidates = new();

        public IShip Current { get; private set; }

        public ShipLane(IReadOnlyList<IShip> ships, Horizon horizon, IRandomSource random)
        {
            _ships = ships ?? throw new ArgumentNullException(nameof(ships));
            _horizon = horizon ?? throw new ArgumentNullException(nameof(horizon));
            _random = random ?? throw new ArgumentNullException(nameof(random));
        }

        public void CallNext()
        {
            _candidates.Clear();
            for (var i = 0; i < _ships.Count; i++)
            {
                if (_ships[i] != Current && _horizon.IsRevealed(_ships[i].HomeWater))
                {
                    _candidates.Add(_ships[i]);
                }
            }

            if (_candidates.Count > 0)
            {
                Current = _candidates[_random.Next(_candidates.Count)];
            }
        }

        public bool IsGuidedBy(Lantern lantern) =>
            Current != null && lantern.CountOf(Current.WantedAffinity) >= Current.WantedCount;
    }
}
