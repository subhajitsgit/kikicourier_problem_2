using KikiCourierP2.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KikiCourierP2.Services.Scheduling
{
    public interface IShipmentSelector
    {
        /// Select a shipment from 'remaining' respecting capacity.
        /// Rule: max package count, then max total weight, then min max distance.
        IReadOnlyList<Package> SelectBestShipment(
            IReadOnlyList<Package> remaining,
            decimal maxCarriableWeight);
    }

}
