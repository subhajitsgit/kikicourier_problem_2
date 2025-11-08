using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KikiCourierP2.Domain
{
    public sealed record ResultRow(
    string PackageId,
    decimal Discount,
    decimal TotalCost,
    decimal EstimatedTimeHours
);
}
