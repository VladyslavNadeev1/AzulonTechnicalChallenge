namespace AzureLight.Core
{
    public interface IRelic
    {
        string DisplayName { get; }

        IAffinity Affinity { get; }

        IWater Water { get; }

        int Glow { get; }

        int Price { get; }
    }
}
