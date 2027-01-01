using UnityEngine;

namespace AzureLight.Presentation
{
    public sealed class SocketRing
    {
        private const float QuarterTurn = Mathf.PI * 0.5f;
        private const float FullTurn = Mathf.PI * 2f;

        private readonly int _socketCount;
        private readonly float _radius;

        public SocketRing(int socketCount, float radius)
        {
            _socketCount = socketCount;
            _radius = radius;
        }

        public Vector2 PositionOf(int socket)
        {
            var angle = QuarterTurn - FullTurn * socket / _socketCount;
            return new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * _radius;
        }
    }
}
