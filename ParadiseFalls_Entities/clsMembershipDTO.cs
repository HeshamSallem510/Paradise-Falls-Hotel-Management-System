namespace ParadiseFalls_Entities
{
    public class clsMembershipDTO
    {
        public int MembershipID { get; set; }
        public short Year { get; set; }
        public short NumberOfNights { get; set; }
        public clsTierDTO Tier { get; set; }
        //will send -1 for add new, an ID for update.
        public clsMembershipDTO(int MembershipID, clsTierDTO Tier)
        {
            this.MembershipID = MembershipID;
            Year = (short)DateTime.Now.Year;
            NumberOfNights = 0;
            this.Tier = Tier;
        }
        public clsMembershipDTO(int membershipID, short year, short numberOfNights, clsTierDTO tier)
        {
            MembershipID = membershipID;
            Year = year;
            NumberOfNights = numberOfNights;
            Tier = tier;
        }
    }
}
