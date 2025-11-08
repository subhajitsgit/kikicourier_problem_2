using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KikiCourierP2.Domain
{
    public sealed record Package(
    string Id,
    decimal WeightKg,
    decimal DistanceKm,
    string OfferCode // "NA" or "-" means none
);
}
