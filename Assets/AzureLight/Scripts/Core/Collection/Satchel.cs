using System;
using System.Collections.Generic;

namespace AzureLight.Core
{
    public sealed class Satchel
    {
        public event Action<IRelic> RelicAdded;

        private readonly List<IRelic> _relics = new();

        public IReadOnlyList<IRelic> Relics => _relics;

        public int Count => _relics.Count;

        public bool Contains(IRelic relic) => _relics.Contains(relic);

        public void Add(IRelic relic)
        {
            if (relic == null)
            {
                throw new ArgumentNullException(nameof(relic));
            }

            if (Contains(relic))
            {
                throw new InvalidOperationException($"{relic.DisplayName} is already in the satchel.");
            }

            _relics.Add(relic);
            RelicAdded?.Invoke(relic);
        }
    }
}
