using ParadiseFalls_Business.Mappers;
using System;

namespace ParadiseFalls_Business
{
    public class clsReservation
    {
        private static readonly Random _random = new Random();
        public enum enMode { AddNew = 0, Update = 1 };
        public enMode Mode { get; set; }

        public int ReservationID { get; set; }
        public string ReservationNumber { get; set; }
        public DateTime CheckInDate { get; set; }
        public DateTime CheckOutDate { get; set; }
        public string SpecialRequests { get; set; }
        public int GuestMembershipID { get; set; }
        public clsReservationStatus ReservationStatus { get; set; }
        public clsCreationModificationInfo CreationModificationInfo { get; set; }
        public clsReservationGuestDetails ReservationGuestDetails { get; set; }
        public List<clsReservationItem> ReservationRooms { get; set; }

        public int TotalRooms => ReservationRooms.Count;
        public int TotalAdults => ReservationRooms.Sum(ReservationRoom => ReservationRoom.Adults);
        public int TotalChildren => ReservationRooms.Sum(ReservationRoom => ReservationRoom.Children);
        public int TotalNights =>
            (CheckOutDate - CheckInDate).Days;
        public decimal TotalForStay => 
            ReservationRooms.Sum(ReservationRoom => ReservationRoom.RoomRates.Sum(RoomRate => RoomRate.NightlyRate));

        //This constructor is for add new mode. 
        public clsReservation()
        {
            ReservationID = -1;
            ReservationNumber = "";
            CheckInDate = DateTime.Now;
            CheckOutDate = DateTime.Now.AddDays(1);
            SpecialRequests = "";
            GuestMembershipID = -1;
            ReservationStatus = new clsReservationStatus();
            CreationModificationInfo = new clsCreationModificationInfo();
            ReservationGuestDetails = new clsReservationGuestDetails();
            ReservationRooms = new List<clsReservationItem>();
        }

        //This constructor is for find mode. 
        private clsReservation(clsReservationDTO ReservationDTO)
        {
            ReservationID = ReservationDTO.ReservationID;
            ReservationNumber = ReservationDTO.ReservationNumber;
            CheckInDate = ReservationDTO.CheckInDate;
            CheckOutDate = ReservationDTO.CheckOutDate;
            SpecialRequests = ReservationDTO.SpecialRequests;
            GuestMembershipID = ReservationDTO.GuestMembershipID;
            ReservationStatus = new clsReservationStatus(ReservationDTO.ReservationStatus);
            CreationModificationInfo = new clsCreationModificationInfo(ReservationDTO.CreationModificationInfo);
            ReservationGuestDetails = new clsReservationGuestDetails(ReservationDTO.ReservationGuestDetails);
            ReservationRooms = new List<clsReservationItem>();
            foreach (clsReservationItemDTO ReservationItemDTO in ReservationDTO.ReservationRooms)
            {
                ReservationRooms.Add(new clsReservationItem(ReservationItemDTO));
            }
        }

        private async Task<bool> _AddNewReservationAsync()
        {
            clsReservationDTO ReservationDTO = clsReservationMapperBusiness.ToDTO(this);
            if (await clsReservationDataAccess.AddNewAsync(ReservationDTO))
            {
                this.ReservationID = ReservationDTO.ReservationID;
                this.ReservationGuestDetails.GuestIDNoMembership = ReservationDTO.ReservationGuestDetails.GuestIDNoMembership;

                return true;
            }
            return false;
        }

        private async Task<bool> _UpdateReservationAsync()
        {

            return false;
        }
        public async Task<bool> SaveAsync()
        {
            switch (Mode)
            {
                case enMode.AddNew:
                    do
                    {
                        this.ReservationNumber = GenerateReservationNumber();
                    } while (await IsReservationNumberExist());
                    if (await _AddNewReservationAsync())
                    {
                        Mode = enMode.Update;
                        return true;
                    }
                    else
                        return false;
                case enMode.Update:
                    return await _UpdateReservationAsync();
            }
            return false;
        }

        public static async Task<clsReservation> FindAsync(string ReservationNumber)
        {
            clsReservationDTO ReservationDTO = await clsReservationDataAccess.FindAsync(ReservationNumber);

            if (ReservationDTO != null)
            {
                return new clsReservation(ReservationDTO);
            }
            return null;
        }

        public async Task<bool> CancelReservationAsync(int UserID)
        {
            return await clsReservationDataAccess.CancelReservationAsync(ReservationID, UserID);
        }

        private static string GenerateReservationNumber()
        {
            // Generates a number between 100000000 and 999999999 (9 digits)
            int restofreservationnumber = _random.Next(100_000_000, 1_000_000_000);

            return "3" + restofreservationnumber.ToString();
        }

        private async Task<bool> IsReservationNumberExist()
        {
            return await clsReservationDataAccess.IsReservationNumberExist(this.ReservationNumber);
        }

    }
}
