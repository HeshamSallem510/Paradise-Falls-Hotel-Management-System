namespace ParadiseFalls_Business
{
    public class clsCountry
    {
        public short CountryID { get; set; }
        public string CountryName { get; set; }
        //This constructor is for add new mode.
        public clsCountry() 
        {
            CountryID = -1;
            CountryName = "";
        }
        //This constructor is for find mode. 
        public clsCountry(clsCountryDTO CountryDTO)
        {
            CountryID = CountryDTO.CountryID;
            CountryName = CountryDTO.CountryName;
        }

        public static async Task<List<string>> GetAllCountriesAsync()
        {
            return await clsCountryDataAccess.GetAllCountriesAsync();
        }
    }
}
