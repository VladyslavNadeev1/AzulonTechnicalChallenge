using System;

namespace AzureLight.Core
{
    public sealed class Beam
    {
        private const int WholePercent = 100;

        private readonly Lantern _lantern;
        private readonly BeamContext _context;

        public int BoostPercent => _context.BoostPercent;

        public int BonusEmbers => _context.BonusEmbers;

        public int TotalGlow
        {
            get
            {
                var total = 0;
                for (var i = 0; i < _lantern.SocketCount; i++)
                {
                    total += GlowAt(i);
                }

                return total;
            }
        }

        public int Radiance => TotalGlow * (WholePercent + BoostPercent) / WholePercent;

        public Beam(Lantern lantern, Satchel satchel)
        {
            _lantern = lantern ?? throw new ArgumentNullException(nameof(lantern));
            _context = new BeamContext(lantern, satchel);
        }

        public int GlowAt(int socket)
        {
            var relic = _lantern.RelicAt(socket);
            return relic == null ? 0 : relic.Glow + _context.BonusGlowAt(socket);
        }

        public int BonusGlowAt(int socket) => _context.BonusGlowAt(socket);

        public void Recalculate()
        {
            _context.Reset();
            for (var i = 0; i < _lantern.SocketCount; i++)
            {
                var relic = _lantern.RelicAt(i);
                if (relic == null)
                {
                    continue;
                }

                _context.MoveTo(i);
                for (var j = 0; j < relic.Effects.Count; j++)
                {
                    relic.Effects[j].Apply(_context);
                }
            }
        }
    }
}
