using System.ComponentModel;

namespace ParadiseFalls_Business
{
    public class clsPhoneNumber
    {
        public int PhoneID { get; set; }
        public string PhoneNumber { get; set; }
        public clsCountryCode CountryCode { get; set; }
        public bool IsPreferred { get; set; }
        // This constructor is for add new. 
        public clsPhoneNumber()
        {
            PhoneID = -1;
            PhoneNumber = "";
            CountryCode = new clsCountryCode();
            IsPreferred = false;
        }
        //This constructor is for find mode. 
        public clsPhoneNumber(clsPhoneNumberDTO PhoneNumberDTO) 
        {
            PhoneID = PhoneNumberDTO.PhoneID;
            PhoneNumber = PhoneNumberDTO.PhoneNumber;
            CountryCode = new clsCountryCode(PhoneNumberDTO.CountryCode);
            IsPreferred = PhoneNumberDTO.IsPreferred;
        }
        //Ensures phone numbers are added for the person (guest, user, etc.) polymorphically if any by sending the object to update it. 
        //In case a phone number is added succesffully using the DTO, we find the corresponding phone number in the base class.
        internal static async Task AddPhoneNumbersAsync(clsPerson Person, List<clsPhoneNumberDTO> PhoneNumbers)
        {
            foreach (clsPhoneNumberDTO PhoneNumber in PhoneNumbers)
            {
                if (await clsPhoneNumberDataAccess.AddNewAsync(PhoneNumber, Person.PersonID))
                {//If added, match phone number dto with list in person, to update the phoneID
                    int index = Person.PhoneNumbers.FindIndex(p => p.PhoneNumber == PhoneNumber.PhoneNumber 
                    && p.CountryCode.CountryCodeID == PhoneNumber.CountryCode.CountryCodeID);
                    if (index != -1)
                        Person.PhoneNumbers[index].PhoneID = PhoneNumber.PhoneID;
                }
            }
        }

        internal static async Task UpdatePhoneNumbersAsync(clsPerson Person, List<clsPhoneNumberDTO> PhoneNumbers)
        {
            foreach (clsPhoneNumberDTO PhoneNumber in PhoneNumbers)
            {
                if (PhoneNumber.PhoneID == -1)
                {
                    if (await clsPhoneNumberDataAccess.AddNewAsync(PhoneNumber, Person.PersonID))
                    {
                        int index = Person.PhoneNumbers.FindIndex(p => p.PhoneNumber == PhoneNumber.PhoneNumber
                        && p.CountryCode.CountryCodeID == PhoneNumber.CountryCode.CountryCodeID);
                        if (index != -1)
                            Person.PhoneNumbers[index].PhoneID = PhoneNumber.PhoneID;
                    }
                }
                else
                    await clsPhoneNumberDataAccess.UpdateAsync(PhoneNumber);
            }
        }

    }
}
