using System;
using UnityEngine;

namespace AzureLight.Content
{
    [Serializable]
    public sealed class KeeperRank
    {
        [field: SerializeField] public string Title { get; private set; }

        [field: SerializeField, Min(1)] public int MaxNights { get; private set; } = 1;
    }
}
