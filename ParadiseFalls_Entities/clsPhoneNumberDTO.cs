namespace ParadiseFalls_Entities
{
    public class clsPhoneNumberDTO
    {
        public int PhoneID { get; set; }
        public string PhoneNumber { get; set; }
        public clsCountryCodeDTO CountryCode { get; set; }
        public bool IsPreferred { get; set; }
        
        //This is for add new mode.
        public clsPhoneNumberDTO(string PhoneNumber, clsCountryCodeDTO CountryCode, bool IsPreferred)
        {
            PhoneID = -1;
            this.PhoneNumber = PhoneNumber;
            this.CountryCode = CountryCode;
            this.IsPreferred = IsPreferred;
        }

        //This is for find mode.
        public clsPhoneNumberDTO(int PhoneID, string PhoneNumber, clsCountryCodeDTO CountryCode, bool IsPreferred) 
        {
            this.PhoneID = PhoneID;
            this.PhoneNumber = PhoneNumber;
            this.CountryCode = CountryCode;
            this.IsPreferred = IsPreferred;
        }
    }
}
