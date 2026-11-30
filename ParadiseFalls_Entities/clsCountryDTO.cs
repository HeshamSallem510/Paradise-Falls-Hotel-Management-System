namespace ParadiseFalls_Entities
{
    public class clsCountryDTO
    {
        public short CountryID { get; set; }
        public string CountryName { get; set; }

        //This is for add new mode.
        public clsCountryDTO(short CountryID)
        {
            this.CountryID = CountryID;
            CountryName = "";
        }
        //This is for find mode.
        public clsCountryDTO(short CountryID, string CountryName) 
        {
            this.CountryID = CountryID;
            this.CountryName = CountryName;
        }
    }
}
