using KikiCourierP2.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KikiCourierP2.Services
{
    public sealed class OfferEngine
    {
        private readonly IReadOnlyDictionary<string, IOffer> _offers;

        public OfferEngine(IEnumerable<IOffer> offers)
        {
            _offers = offers.ToDictionary(
                o => o.Code.Trim().ToUpperInvariant(),
                o => o
            );
        }

        public decimal ComputeDiscount(decimal preDiscountCharge, Package pkg)
        {
            if (string.IsNullOrWhiteSpace(pkg.OfferCode)) return 0m;
            var code = pkg.OfferCode.Trim().ToUpperInvariant();
            if (code == "NA" || code == "-") return 0m;
            if (!_offers.TryGetValue(code, out var offer)) return 0m;
            if (!offer.IsEligible(pkg)) return 0m;

            return Math.Round(preDiscountCharge * offer.DiscountRate, 2, MidpointRounding.AwayFromZero);
        }
    }
}
