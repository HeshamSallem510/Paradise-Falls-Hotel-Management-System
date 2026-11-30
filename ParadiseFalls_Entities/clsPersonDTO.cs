using System.Diagnostics.Metrics;
using System.Net;

namespace ParadiseFalls_Entities
{
    public abstract class clsPersonDTO
    {
        public int PersonID { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string Address { get; set; }
        public List<clsPhoneNumberDTO> PhoneNumbers { get; set; }
        public clsCountryDTO Country { get; set; }
        public clsCreationModificationInfoDTO CreationModificationInfo { get; set; }

        public string FullName
        {
            get
            {
                return FirstName + " " + LastName;
            }
        }
        //No need for any other constructor.
        public clsPersonDTO(int PersonID, string FirstName, string LastName, string Email, string Address,
            clsCountryDTO Country, clsCreationModificationInfoDTO CreationModificationInfo, List<clsPhoneNumberDTO> PhoneNumbers)
        {
            this.PersonID = PersonID;
            this.FirstName = FirstName;
            this.LastName = LastName;
            this.Email = Email;
            this.Address = Address;
            this.Country = Country;
            this.CreationModificationInfo = CreationModificationInfo;
            this.PhoneNumbers = PhoneNumbers;
        }
    }
}
