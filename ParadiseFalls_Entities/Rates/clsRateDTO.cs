using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static ParadiseFalls_Entities.clsReservationItemRateDTO;

namespace ParadiseFalls_Entities.Rates
{
    public abstract class clsRateDTO
    {
        public enum enRateType
        {
            BestAvailable,
            Membership,
            Points
        }

        public decimal Rate { get; set; }
        public DateTime CheckInDate { get; set; }
        public enRateType RateType { get; set; }
    }
}
