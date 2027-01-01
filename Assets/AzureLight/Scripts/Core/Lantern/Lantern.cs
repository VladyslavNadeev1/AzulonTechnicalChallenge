using System;

namespace AzureLight.Core
{
    public sealed class Lantern
    {
        public event Action Changed;

        public const int NoSocket = -1;

        private readonly IRelic[] _sockets;

        public int SocketCount => _sockets.Length;

        public Lantern(int socketCount)
        {
            if (socketCount < 1)
            {
                throw new ArgumentOutOfRangeException(nameof(socketCount));
            }

            _sockets = new IRelic[socketCount];
        }

        public IRelic RelicAt(int socket) => _sockets[socket];

        public int SocketOf(IRelic relic) => relic == null ? NoSocket : Array.IndexOf(_sockets, relic);

        public int FirstEmptySocket() => Array.IndexOf(_sockets, null);

        public int NextSocket(int socket) => (socket + 1) % SocketCount;

        public int PreviousSocket(int socket) => (socket + SocketCount - 1) % SocketCount;

        public int CountOf(IAffinity affinity)
        {
            var count = 0;
            for (var i = 0; i < _sockets.Length; i++)
            {
                if (_sockets[i] != null && _sockets[i].Affinity == affinity)
                {
                    count++;
                }
            }

            return count;
        }

        public void Place(IRelic relic, int socket)
        {
            if (relic == null)
            {
                throw new ArgumentNullException(nameof(relic));
            }

            var origin = SocketOf(relic);
            if (origin == socket)
            {
                return;
            }

            if (origin != NoSocket)
            {
                _sockets[origin] = _sockets[socket];
            }

            _sockets[socket] = relic;
            Changed?.Invoke();
        }

        public void Clear(int socket)
        {
            if (_sockets[socket] == null)
            {
                return;
            }

            _sockets[socket] = null;
            Changed?.Invoke();
        }
    }
}
