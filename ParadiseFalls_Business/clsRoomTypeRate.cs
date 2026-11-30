using ParadiseFalls_Business.Rates;
using ParadiseFalls_Entities.Rates;
using System;
using System.Collections.Generic;
using System.ComponentModel;

namespace ParadiseFalls_Business
{
    public class clsRoomTypeRate
    {
        public byte RoomTypeID { get; set; }
        public List<clsRate> Rates { get; set; } = new List<clsRate>();

        private List<clsRate> GetNightlyRatesOfType(clsRate.enRateType rateType)
        {
            return Rates.Where(rate => rate.RateType == rateType).ToList();
        }

        public List<clsRate> GetNightlyBestAvailableRates => GetNightlyRatesOfType(clsRate.enRateType.BestAvailable);
        public List<clsRate> GetNightlyMembershipRates => GetNightlyRatesOfType(clsRate.enRateType.Membership);
        public List<clsRate> GetNightlyPointsRates => GetNightlyRatesOfType(clsRate.enRateType.Points);

        private decimal GetAverageRate(clsRate.enRateType type)
        {
            return Rates
                .Where(rate => rate.RateType == type)
                .Select(rate => rate.Rate)
                .DefaultIfEmpty(0)
                .Average();
        }

        public decimal AverageBestAvailableRateForStay
            => GetAverageRate(clsRate.enRateType.BestAvailable);

        public decimal AverageMembershipRateForStay
            => GetAverageRate(clsRate.enRateType.Membership);

        public decimal AveragePointsRateForStay
            => GetAverageRate(clsRate.enRateType.Points);

        internal static async Task<Dictionary<byte, clsRoomTypeRate>> GetRoomsRates(DateTime RequestedCheckIn, DateTime RequestedCheckOut)
        {
            Dictionary<byte, clsRoomTypeRateDTO> RoomsRatesDTO = 
                await clsRoomTypeRateDataAccess.GetRoomsRates(RequestedCheckIn, RequestedCheckOut);
            return _ToclsRoomTypeRate(RoomsRatesDTO);
        }

        private static Dictionary<byte, clsRoomTypeRate> _ToclsRoomTypeRate(Dictionary<byte, clsRoomTypeRateDTO> RoomTypeRatesDTOs)
        {
            Dictionary<byte, clsRoomTypeRate> RoomsRates = new Dictionary<byte, clsRoomTypeRate>();

            foreach (KeyValuePair<byte, clsRoomTypeRateDTO> RoomTypeRates in RoomTypeRatesDTOs)
            {
                clsRoomTypeRate clsRoomTypeRate = new clsRoomTypeRate();
                clsRoomTypeRate.RoomTypeID = RoomTypeRates.Key;
                foreach (clsRateDTO RateDTO in RoomTypeRates.Value.RateDTOs)
                {
                    clsRate Rate = new clsRate
                    {
                        Rate = RateDTO.Rate,
                        CheckInDate = RateDTO.CheckInDate,
                        RateType = (clsRate.enRateType)RateDTO.RateType
                    };
                    clsRoomTypeRate.Rates.Add(Rate);
                }
                RoomsRates.TryAdd(clsRoomTypeRate.RoomTypeID, clsRoomTypeRate);
            }

            return RoomsRates;
        }
    }
}
