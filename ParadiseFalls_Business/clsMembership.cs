namespace ParadiseFalls_Business
{
    public class clsMembership
    {
        public int MembershipID { get; set; }
        public short Year { get; set; }
        public short NumberOfNights { get; set; }
        public clsTier Tier { get; set; }
        //This constructor is for add new mode.

        public clsMembership() 
        {
            MembershipID = -1;
            Year = (short)DateTime.Now.Year;
            NumberOfNights = 0;
            Tier = new clsTier();
        }

        public clsMembership(clsMembershipDTO MembershipDTO)
        {
            MembershipID = MembershipDTO.MembershipID;
            Year = MembershipDTO.Year;
            NumberOfNights = MembershipDTO.NumberOfNights;
            Tier = new clsTier(MembershipDTO.Tier);
        }
    }
}
