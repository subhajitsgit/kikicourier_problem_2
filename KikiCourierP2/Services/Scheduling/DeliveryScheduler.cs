using KikiCourierP2.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace KikiCourierP2.Services.Scheduling
{
    public sealed class DeliveryScheduler
    {
        private sealed class VehicleState
        {
            public int Id { get; }
            public decimal NextAvailableAt { get; set; } // hours
            public VehicleState(int id) { Id = id; NextAvailableAt = 0m; }
        }

        private readonly IShipmentSelector _selector;
        private readonly decimal _speedKmPerHr;
        private readonly decimal _capacity;

        public DeliveryScheduler(IShipmentSelector selector, decimal speedKmPerHr, decimal capacity)
        {
            _selector = selector;
            _speedKmPerHr = speedKmPerHr;
            _capacity = capacity;
        }

        public IReadOnlyDictionary<string, decimal> ScheduleAndReturnETAs(
            IReadOnlyList<Package> packages,
            int numVehicles)
        {
            var remaining = packages.ToList();
            var eta = new Dictionary<string, decimal>();

            // Min-heap by NextAvailableAt (simple list + sort each loop is fine for small N)
            var fleet = Enumerable.Range(1, numVehicles).Select(i => new VehicleState(i)).ToList();

            while (remaining.Count > 0)
            {
                // 1) pick earliest-available vehicle
                fleet.Sort((a, b) => a.NextAvailableAt.CompareTo(b.NextAvailableAt));
                var v = fleet[0];

                // 2) choose the best shipment from current remaining
                var shipment = _selector.SelectBestShipment(remaining, _capacity);
                if (shipment.Count == 0)
                    throw new InvalidOperationException("No deliverable shipment fits within capacity.");

                // 3) compute ETAs for packages in shipment
                var maxDistance = shipment.Max(p => p.DistanceKm);
                var roundTrip = 2m * (maxDistance / _speedKmPerHr);

                foreach (var p in shipment)
                {
                    var deliverTime = v.NextAvailableAt + (p.DistanceKm / _speedKmPerHr);
                    eta[p.Id] = Math.Round(deliverTime, 2, MidpointRounding.AwayFromZero);
                }

                // 4) remove from remaining, update vehicle availability
                foreach (var p in shipment)
                    remaining.Remove(p);

                v.NextAvailableAt += roundTrip;
            }

            return eta;
        }
    }
}
