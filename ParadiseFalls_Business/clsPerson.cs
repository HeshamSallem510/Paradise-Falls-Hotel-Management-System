
namespace ParadiseFalls_Business
{
    public abstract class clsPerson
    {
        public enum enMode { AddNew = 0, Update = 1 };
        
        public enMode Mode { get; set; }
        public int PersonID { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string Address { get; set; }
        public List<clsPhoneNumber> PhoneNumbers { get; set; }
        public clsCountry Country { get; set; }
        public clsCreationModificationInfo CreationModificationInfo { get; set; }
        public string FullName
        {
            get
            {
                return FirstName + " " + LastName;
            }
        }

        public clsPhoneNumber GetPreferredPhoneNumber
        {
            get
            {
                return PhoneNumbers?.Find(p => p.IsPreferred);
            }
        }
        //This is for add new mode.
        public clsPerson()
        {
            PersonID = -1;
            FirstName = "";
            LastName = "";
            Email = "";
            Address = "";
            PhoneNumbers = new List<clsPhoneNumber>(); //create a new list so that we can add phone numbers directly.
            Country = new clsCountry();
            CreationModificationInfo = new clsCreationModificationInfo();
            Mode = enMode.AddNew;
        }
        //This is for find mode. 
        public clsPerson(string FirstName, string LastName, string Email, clsCountryDTO CountryDTO, 
            clsCreationModificationInfoDTO CreationModificationDTO, List<clsPhoneNumberDTO> PhoneNumbersDTO,
            string Address, int PersonID)
        {
            this.FirstName = FirstName;
            this.LastName = LastName;
            this.Email = Email;
            Country = new clsCountry(CountryDTO);
            CreationModificationInfo = new clsCreationModificationInfo(CreationModificationDTO);
            PhoneNumbers = PhoneNumbersDTO?.Select(Record => new clsPhoneNumber(Record)).ToList() ?? new List<clsPhoneNumber>();
            this.Address = Address;
            this.PersonID = PersonID;
            this.Mode = enMode.Update;
        }


        public static async Task<bool> IsEmailExist(string EmailAddress, int PersonID = -1)
        {
            return await clsPersonDataAccess.IsEmailExist(EmailAddress, PersonID);
        }
        //This function will ensure person has only one preferred phone number. 
        public void UpdatePreferredPhoneNumber(int index)
        {
            if (PhoneNumbers != null)
            {
                if (PhoneNumbers[index].IsPreferred)
                {
                    for (int i = 0; i < PhoneNumbers.Count; i++)
                    {
                        if (i != index)
                            PhoneNumbers[i].IsPreferred = false;

                    }
                }
            }
        }
    }
}
