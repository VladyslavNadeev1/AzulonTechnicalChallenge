using System.Collections.Generic;
using UnityEngine;

namespace AzureLight.Content
{
    [CreateAssetMenu(menuName = "Azure Light/Game Balance", fileName = "GameBalance")]
    public sealed class GameBalance : ScriptableObject
    {
        [SerializeField] private List<KeeperRank> _ranksFromBest = new();

        [field: SerializeField] public string DefaultRankTitle { get; private set; }

        [field: SerializeField, Min(1)] public int SocketCount { get; private set; } = 5;

        [field: SerializeField, Min(0)] public int StartingEmbers { get; private set; } = 10;

        [field: SerializeField, Min(1)] public int DawnRadiance { get; private set; } = 100;

        public string RankTitleFor(int nights)
        {
            for (var i = 0; i < _ranksFromBest.Count; i++)
            {
                if (nights <= _ranksFromBest[i].MaxNights)
                {
                    return _ranksFromBest[i].Title;
                }
            }

            return DefaultRankTitle;
        }
    }
}
