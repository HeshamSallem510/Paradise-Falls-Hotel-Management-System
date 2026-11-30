using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static ParadiseFalls_Entities.Rates.clsRateDTO;

namespace ParadiseFalls_Entities
{
    public class clsReservationItemRateDTO
    {
        public enum enRateType { Money = 1, Points = 2 }
        public int ReservationRateID { get; set; }
        public int ReservationItemID { get; set; }
        public DateTime Night { get; set; }
        public decimal NightlyRate { get; set; }
        public enRateType RateType { get; set; }
        //This is for add new mode
        public clsReservationItemRateDTO(DateTime Night, decimal NightlyRate, enRateType RateType)
        {
            this.Night = Night;
            this.NightlyRate = NightlyRate;
            this.RateType = RateType;
        }

        // This is for find mode
        public clsReservationItemRateDTO(int ReservationRateID, int ReservationItemID,
            DateTime Night, decimal NightlyRate, enRateType RateType)
        {
            this.ReservationRateID = ReservationRateID;
            this.ReservationItemID = ReservationItemID;
            this.Night = Night;
            this.NightlyRate = NightlyRate;
            this.RateType = RateType;
        }
    }
}
