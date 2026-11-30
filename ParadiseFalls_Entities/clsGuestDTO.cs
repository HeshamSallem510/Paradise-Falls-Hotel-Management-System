namespace ParadiseFalls_Entities
{
    public class clsGuestDTO : clsPersonDTO
    {
        public int GuestID { get; set; }
        public string LoyaltyNumber { get; set; }
        public DateTime EnrollmentDate { get; set; }
        public int TotalPoints { get; set; }
        public clsMembershipDTO Membership { get; set; }

        public clsGuestDTO(int GuestID, string LoyaltyNumber, DateTime EnrollmentDate, int TotalPoints, clsMembershipDTO Membership,
            int PersonID, string FirstName, string LastName, string Email, string Address,
            List<clsPhoneNumberDTO> PhoneNumbers, clsCountryDTO Country, clsCreationModificationInfoDTO CreationModificationInfo)
          : base(PersonID, FirstName, LastName, Email, Address, Country, CreationModificationInfo, PhoneNumbers)
        {
            this.GuestID = GuestID;
            this.LoyaltyNumber = LoyaltyNumber;
            this.EnrollmentDate = EnrollmentDate;
            this.TotalPoints = TotalPoints;
            this.Membership = Membership;
        }
    }
}
