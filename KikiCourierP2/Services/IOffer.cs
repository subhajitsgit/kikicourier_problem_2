using KikiCourierP2.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KikiCourierP2.Services
{
    public interface IOffer
    {
        string Code { get; }
        decimal DiscountRate { get; }         // 0.10m for 10%
        bool IsEligible(Package pkg);
    }

}
