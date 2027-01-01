using System;
using System.Collections.Generic;

namespace AzureLight.Core
{
    public sealed class Shore
    {
        private readonly IReadOnlyList<IRelic> _relics;
        private readonly Satchel _satchel;
        private readonly EmberPurse _purse;
        private readonly Horizon _horizon;

        public IReadOnlyList<IRelic> Relics => _relics;

        public Shore(IReadOnlyList<IRelic> relics, Satchel satchel, EmberPurse purse, Horizon horizon)
        {
            _relics = relics ?? throw new ArgumentNullException(nameof(relics));
            _satchel = satchel ?? throw new ArgumentNullException(nameof(satchel));
            _purse = purse ?? throw new ArgumentNullException(nameof(purse));
            _horizon = horizon ?? throw new ArgumentNullException(nameof(horizon));
        }

        public SalvageStatus StatusOf(IRelic relic)
        {
            if (_satchel.Contains(relic))
            {
                return SalvageStatus.AlreadyOwned;
            }

            if (!_horizon.IsRevealed(relic.Water))
            {
                return SalvageStatus.WaterHidden;
            }

            return _purse.CanSpend(relic.Price) ? SalvageStatus.Available : SalvageStatus.NotEnoughEmbers;
        }

        public SalvageStatus Salvage(IRelic relic)
        {
            var status = StatusOf(relic);
            if (status == SalvageStatus.Available)
            {
                _purse.Spend(relic.Price);
                _satchel.Add(relic);
            }

            return status;
        }
    }
}
