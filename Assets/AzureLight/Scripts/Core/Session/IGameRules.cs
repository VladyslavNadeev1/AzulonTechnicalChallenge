using System.Collections.Generic;

namespace AzureLight.Core
{
    public interface IGameRules
    {
        IReadOnlyList<IRelic> Relics { get; }

        IReadOnlyList<IWater> Waters { get; }

        IReadOnlyList<IShip> Ships { get; }

        int SocketCount { get; }

        int StartingEmbers { get; }

        int DawnRadiance { get; }
    }
}
