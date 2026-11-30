namespace ParadiseFalls_Entities
{
    public class clsCountryCodeDTO
    {
        public short CountryCodeID { get; set; }
        public string CountryCode { get; set; }
        public clsCountryDTO CountryDTO { get; set; }

        //This is for add new mode.
        public clsCountryCodeDTO(short CountryCodeID)
        {
            this.CountryCodeID = CountryCodeID;
            CountryCode = "";
            CountryDTO = new clsCountryDTO(-1); // To ensure we don't have any nulls, we insert an arbitrary value, will not 
            //affect anything.
        }
        //This is for find mode. 
        public clsCountryCodeDTO(short CountryCodeID, string CountryCode, clsCountryDTO CountryDTO) 
        {
            this.CountryCodeID = CountryCodeID;
            this.CountryCode = CountryCode;
            this.CountryDTO = CountryDTO;
        }
    }
}
