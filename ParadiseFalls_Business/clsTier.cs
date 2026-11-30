namespace ParadiseFalls_Business
{
    public class clsTier
    {
        public enum enTier
        {
            White = 1,
            Silver = 2,
            Gold = 3,
            Titanium = 4,
            Platinum = 5
        }
        public enTier TierID { get; set; }
        public string TierName { get; set; }
        public short RequiredNights { get; set; }
        //Initial membership starts with these values
        //This constructor is for add new mode. 

        public clsTier()
        {
            TierID = enTier.White;
            TierName = TierID.ToString();
            RequiredNights = 0;
        }

        public clsTier(clsTierDTO TierDTO)
        {
            this.TierID = (enTier)TierDTO.TierID;
            TierName = TierDTO.TierName;
            RequiredNights = TierDTO.RequiredNights;
        }
    }
}
