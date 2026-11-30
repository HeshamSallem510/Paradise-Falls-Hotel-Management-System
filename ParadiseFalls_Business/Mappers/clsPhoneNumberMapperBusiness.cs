namespace ParadiseFalls_Business.Mappers
{
    internal class clsPhoneNumberMapperBusiness
    {
        public static List<clsPhoneNumberDTO> ToDTO(List<clsPhoneNumber> PhoneNumbers)
        {
            List<clsPhoneNumberDTO> clsPhoneNumberDTOs = null; // to ensure we send null to database
            //safety check
            if (PhoneNumbers != null && PhoneNumbers.Count > 0)
            {
                clsPhoneNumberDTOs = new List<clsPhoneNumberDTO>();
                for (int i = 0; i < PhoneNumbers.Count; i++)
                {
                    clsCountryCodeDTO CountryCodeDTO = new clsCountryCodeDTO
                    (
                        PhoneNumbers[i].CountryCode.CountryCodeID
                    );
                    clsPhoneNumberDTO clsPhoneNumberDTO = new clsPhoneNumberDTO
                    (
                        PhoneNumbers[i].PhoneID,
                        PhoneNumbers[i].PhoneNumber,
                        CountryCodeDTO,
                        PhoneNumbers[i].IsPreferred
                    );
                    clsPhoneNumberDTOs.Add(clsPhoneNumberDTO);
                }
            }
            return clsPhoneNumberDTOs;
        }
    }
}
