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
    }
}
