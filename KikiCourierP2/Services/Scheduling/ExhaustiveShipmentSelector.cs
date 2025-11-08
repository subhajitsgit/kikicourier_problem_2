using KikiCourierP2.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KikiCourierP2.Services.Scheduling
{
    public sealed class ExhaustiveShipmentSelector : IShipmentSelector
    {
        public IReadOnlyList<Package> SelectBestShipment(
            IReadOnlyList<Package> remaining,
            decimal maxCarriableWeight)
        {
            var best = Array.Empty<Package>();
            decimal bestTotalWeight = 0m;
            decimal bestMaxDistance = decimal.MaxValue;

            int n = remaining.Count;
            if (n == 0) return best;

            // Enumerate all non-empty subsets
            for (int mask = 1; mask < (1 << n); mask++)
            {
                var subset = new List<Package>(n);
                decimal w = 0m;
                decimal maxDist = 0m;

                for (int i = 0; i < n; i++)
                {
                    if ((mask & (1 << i)) == 0) continue;
                    var p = remaining[i];
                    w += p.WeightKg;
                    if (w > maxCarriableWeight) { subset.Clear(); break; } // capacity exceeded
                    subset.Add(p);
                    if (p.DistanceKm > maxDist) maxDist = p.DistanceKm;
                }
                if (subset.Count == 0) continue;

                if (IsBetter(subset, w, maxDist, best, bestTotalWeight, bestMaxDistance))
                {
                    best = subset.ToArray();
                    bestTotalWeight = w;
                    bestMaxDistance = maxDist;
                }
            }

            return best;
        }

        private static bool IsBetter(
            IReadOnlyList<Package> cand, decimal candW, decimal candMaxD,
            IReadOnlyList<Package> best, decimal bestW, decimal bestMaxD)
        {
            if (cand.Count != best.Count) return cand.Count > best.Count;
            if (candW != bestW) return candW > bestW;
            return candMaxD < bestMaxD;
        }
    }
}
