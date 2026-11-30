namespace ParadiseFalls_Business
{
    public class clsCountryCode
    {
        public short CountryCodeID { get; set; }
        public string CountryCode { get; set; }
        public clsCountry Country { get; set; }
        //This constructor is for add new mode.
        public clsCountryCode() 
        {
            CountryCodeID = -1;
            CountryCode = "";
            Country = new clsCountry();
        }
        //This constructor is for find mode.
        public clsCountryCode(clsCountryCodeDTO CountryCodeDTO)
        {
            CountryCodeID = CountryCodeDTO.CountryCodeID;
            CountryCode = CountryCodeDTO.CountryCode;
            Country = new clsCountry(CountryCodeDTO.CountryDTO);
        }

        public static async Task<List<string>> GetAllCountryCodesAsync()
        {
            return await clsCountryCodeDataAccess.GetAllCountryCodesAsync();
        }
    }
}
