using KikiCourierP2.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KikiCourierP2.Services.Offers
{
    // OFR001 – 10% if distance < 200 and weight in [70..200]
    public sealed class Ofro01 : IOffer
    {
        public string Code => "OFR001";
        public decimal DiscountRate => 0.10m;

        public bool IsEligible(Package pkg)
            => pkg.DistanceKm < 200m && pkg.WeightKg >= 70m && pkg.WeightKg <= 200m;
    }
}
