using System.Collections.Generic;
using AzureLight.Core;
using UnityEngine;

namespace AzureLight.Content
{
    [CreateAssetMenu(menuName = "Azure Light/Game Catalog", fileName = "GameCatalog")]
    public sealed class GameCatalog : ScriptableObject, IGameRules
    {
        [SerializeField] private List<RelicDefinition> _relics = new();
        [SerializeField] private List<WaterDefinition> _waters = new();
        [SerializeField] private List<ShipDefinition> _ships = new();

        [field: SerializeField] public GameBalance Balance { get; private set; }

        public IReadOnlyList<RelicDefinition> Relics => _relics;

        public IReadOnlyList<WaterDefinition> Waters => _waters;

        public IReadOnlyList<ShipDefinition> Ships => _ships;

        public int SocketCount => Balance.SocketCount;

        public int StartingEmbers => Balance.StartingEmbers;

        public int DawnRadiance => Balance.DawnRadiance;

        IReadOnlyList<IRelic> IGameRules.Relics => _relics;

        IReadOnlyList<IWater> IGameRules.Waters => _waters;

        IReadOnlyList<IShip> IGameRules.Ships => _ships;
    }
}
