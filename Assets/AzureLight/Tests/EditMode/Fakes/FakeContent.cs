using System;
using System.Collections.Generic;
using AzureLight.Core;

namespace AzureLight.Tests
{
    internal sealed class FakeAffinity : IAffinity
    {
        public string DisplayName { get; set; } = "Affinity";
    }

    internal sealed class FakeWater : IWater
    {
        public string DisplayName { get; set; } = "Water";

        public int RequiredReach { get; set; }
    }

    internal sealed class FakeRelic : IRelic
    {
        public string DisplayName { get; set; } = "Relic";

        public IAffinity Affinity { get; set; } = new FakeAffinity();

        public IWater Water { get; set; } = new FakeWater();

        public int Glow { get; set; } = 1;

        public int Price { get; set; } = 1;

        public IReadOnlyList<IRelicEffect> Effects { get; set; } = Array.Empty<IRelicEffect>();
    }

    internal sealed class FakeEffect : IRelicEffect
    {
        private readonly Action<BeamContext> _apply;

        public string Description => "Effect";

        public FakeEffect(Action<BeamContext> apply)
        {
            _apply = apply;
        }

        public void Apply(BeamContext context) => _apply(context);
    }

    internal sealed class FakeShip : IShip
    {
        public string DisplayName { get; set; } = "Ship";

        public string Message { get; set; } = "Message";

        public IAffinity WantedAffinity { get; set; } = new FakeAffinity();

        public int WantedCount { get; set; } = 1;

        public int Reward { get; set; } = 5;

        public IWater HomeWater { get; set; } = new FakeWater();
    }

    internal sealed class FirstChoice : IRandomSource
    {
        public int Next(int exclusiveMax) => 0;
    }

    internal sealed class FakeRules : IGameRules
    {
        public IReadOnlyList<IRelic> Relics { get; set; } = Array.Empty<IRelic>();

        public IReadOnlyList<IWater> Waters { get; set; } = Array.Empty<IWater>();

        public IReadOnlyList<IShip> Ships { get; set; } = Array.Empty<IShip>();

        public int SocketCount { get; set; } = 5;

        public int StartingEmbers { get; set; } = 10;

        public int DawnRadiance { get; set; } = 100;
    }
}
