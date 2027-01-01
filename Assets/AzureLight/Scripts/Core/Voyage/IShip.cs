namespace AzureLight.Core
{
    public interface IShip
    {
        string DisplayName { get; }

        string Message { get; }

        IAffinity WantedAffinity { get; }

        int WantedCount { get; }

        int Reward { get; }

        IWater HomeWater { get; }
    }
}
