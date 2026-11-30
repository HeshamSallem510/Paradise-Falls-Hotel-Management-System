namespace ParadiseFalls_Entities
{
    public class clsReservationDTO
    {
        public int ReservationID { get; set; }
        public string ReservationNumber { get; set; }
        public DateTime CheckInDate { get; set; }
        public DateTime CheckOutDate { get; set; }
        public string SpecialRequests { get; set; }
        public int GuestMembershipID { get; set; }
        public clsReservationStatusDTO ReservationStatus { get; set; }
        public clsCreationModificationInfoDTO CreationModificationInfo { get; set; }
        public clsReservationGuestDetailsDTO ReservationGuestDetails { get; set; }
        public List<clsReservationItemDTO> ReservationRooms { get; set; }

        public clsReservationDTO(int ReservationID, string ReservationNumber, DateTime CheckInDate, DateTime CheckOutDate,
            string SpecialRequests, int GuestMembershipID, clsReservationStatusDTO ReservationStatus,
            clsCreationModificationInfoDTO CreationModificationInfo, clsReservationGuestDetailsDTO ReservationGuestDetails,
            List<clsReservationItemDTO> ReservationRooms)
        {
            this.ReservationID = ReservationID;
            this.ReservationNumber = ReservationNumber;
            this.CheckInDate = CheckInDate;
            this.CheckOutDate = CheckOutDate;
            this.SpecialRequests = SpecialRequests;
            this.GuestMembershipID = GuestMembershipID;
            this.ReservationStatus = ReservationStatus;
            this.CreationModificationInfo = CreationModificationInfo;
            this.ReservationGuestDetails = ReservationGuestDetails;
            this.ReservationRooms = ReservationRooms;
        }
    }
}
