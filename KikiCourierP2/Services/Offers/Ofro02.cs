using KikiCourierP2.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KikiCourierP2.Services.Offers
{
    // OFR002 – 7% if distance in [50..150] and weight in [100..250]
    public sealed class Ofro02 : IOffer
    {
        public string Code => "OFR002";
        public decimal DiscountRate => 0.07m;

        public bool IsEligible(Package pkg)
            => pkg.DistanceKm >= 50m && pkg.DistanceKm <= 150m
            && pkg.WeightKg >= 100m && pkg.WeightKg <= 250m;
    }
}
