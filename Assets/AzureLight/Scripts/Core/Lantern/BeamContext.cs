using System;

namespace AzureLight.Core
{
    public sealed class BeamContext
    {
        private readonly Lantern _lantern;
        private readonly Satchel _satchel;
        private readonly int[] _bonusGlow;

        public int Socket { get; private set; }

        public int BoostPercent { get; private set; }

        public int BonusEmbers { get; private set; }

        public int SocketCount => _lantern.SocketCount;

        public int OwnedRelicCount => _satchel.Count;

        public IRelic Relic => _lantern.RelicAt(Socket);

        public IRelic PreviousNeighbour => _lantern.RelicAt(_lantern.PreviousSocket(Socket));

        public IRelic NextNeighbour => _lantern.RelicAt(_lantern.NextSocket(Socket));

        public BeamContext(Lantern lantern, Satchel satchel)
        {
            _lantern = lantern ?? throw new ArgumentNullException(nameof(lantern));
            _satchel = satchel ?? throw new ArgumentNullException(nameof(satchel));
            _bonusGlow = new int[lantern.SocketCount];
        }

        public IRelic RelicAt(int socket) => _lantern.RelicAt(socket);

        public int CountOf(IAffinity affinity) => _lantern.CountOf(affinity);

        public int CountEmptySockets()
        {
            var count = 0;
            for (var i = 0; i < SocketCount; i++)
            {
                if (RelicAt(i) == null)
                {
                    count++;
                }
            }

            return count;
        }

        public int CountDistinctAffinities()
        {
            var count = 0;
            for (var i = 0; i < SocketCount; i++)
            {
                if (RelicAt(i) != null && IsFirstOfItsAffinity(i))
                {
                    count++;
                }
            }

            return count;
        }

        public void AddGlow(int glow) => _bonusGlow[Socket] += glow;

        public void AddGlowToNeighbours(int glow)
        {
            if (PreviousNeighbour != null)
            {
                _bonusGlow[_lantern.PreviousSocket(Socket)] += glow;
            }

            if (NextNeighbour != null)
            {
                _bonusGlow[_lantern.NextSocket(Socket)] += glow;
            }
        }

        public void AddBoost(int percent) => BoostPercent += percent;

        public void AddEmbers(int embers) => BonusEmbers += embers;

        internal int BonusGlowAt(int socket) => _bonusGlow[socket];

        internal void Reset()
        {
            Array.Clear(_bonusGlow, 0, _bonusGlow.Length);
            BoostPercent = 0;
            BonusEmbers = 0;
            Socket = 0;
        }

        internal void MoveTo(int socket) => Socket = socket;

        private bool IsFirstOfItsAffinity(int socket)
        {
            for (var i = 0; i < socket; i++)
            {
                if (RelicAt(i) != null && RelicAt(i).Affinity == RelicAt(socket).Affinity)
                {
                    return false;
                }
            }

            return true;
        }
    }
}
