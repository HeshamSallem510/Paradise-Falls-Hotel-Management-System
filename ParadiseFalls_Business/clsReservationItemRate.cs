using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace ParadiseFalls_Business
{
    public class clsReservationItemRate
    {
        public enum enRateType { Money = 1, Points = 2 }
        public int ReservationRateID { get; set; }
        public int ReservationItemID { get; set; }
        public DateTime Night { get; set; }
        public decimal NightlyRate { get; set; }
        public enRateType RateType { get; set; }

        public clsReservationItemRate ()
        {
            ReservationRateID = -1;
            Night = DateTime.Now;
            NightlyRate = -1;
            RateType = enRateType.Money;
        }
        //This constructor is for find mode
        public clsReservationItemRate(clsReservationItemRateDTO ReservationItemRateDTO)
        {
            ReservationRateID = ReservationItemRateDTO.ReservationRateID;
            ReservationItemID = ReservationItemRateDTO.ReservationItemID;
            Night = ReservationItemRateDTO.Night;
            NightlyRate = ReservationItemRateDTO.NightlyRate;
            RateType = (enRateType)ReservationItemRateDTO.RateType;
        }
    }
}
