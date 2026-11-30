namespace ParadiseFalls_Entities
{
    public class clsTierDTO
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

        public clsTierDTO(enTier TierID) 
        {
            this.TierID = TierID;
            TierName = "";
            RequiredNights = 0;
        }

        public clsTierDTO(enTier TierID, string TierName, short RequiredNights)
        {
            this.TierID = TierID;
            this.TierName = TierName;
            this.RequiredNights = RequiredNights;
        }
    }
}
