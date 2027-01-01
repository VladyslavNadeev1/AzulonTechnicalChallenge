using System;
using System.Collections.Generic;

namespace AzureLight.Core
{
    public sealed class Horizon
    {
        private readonly IReadOnlyList<IWater> _waters;

        public int Reach { get; private set; }

        public IReadOnlyList<IWater> Waters => _waters;

        public Horizon(IReadOnlyList<IWater> waters)
        {
            _waters = waters ?? throw new ArgumentNullException(nameof(waters));
        }

        public bool IsRevealed(IWater water) => water.RequiredReach <= Reach;

        public IReadOnlyList<IWater> Extend(int radiance)
        {
            var revealed = new List<IWater>();
            for (var i = 0; i < _waters.Count; i++)
            {
                if (!IsRevealed(_waters[i]) && _waters[i].RequiredReach <= radiance)
                {
                    revealed.Add(_waters[i]);
                }
            }

            Reach = Math.Max(Reach, radiance);
            return revealed;
        }
    }
}
