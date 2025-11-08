using KikiCourierP2.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KikiCourierP2.Services.Offers
{
    // OFR003 – 5% if distance in [50..250] and weight in [10..150]
    public sealed class Ofro03 : IOffer
    {
        public string Code => "OFR003";
        public decimal DiscountRate => 0.05m;

        public bool IsEligible(Package pkg)
            => pkg.DistanceKm >= 50m && pkg.DistanceKm <= 250m
            && pkg.WeightKg >= 10m && pkg.WeightKg <= 150m;
    }
}
