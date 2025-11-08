using KikiCourierP2.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KikiCourierP2.Services
{
    public interface ICostCalculator
    {
        decimal ComputeBaseCharge(decimal baseDeliveryCost, Package pkg);
    }
}
