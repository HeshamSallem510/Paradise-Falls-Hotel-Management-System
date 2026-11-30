namespace ParadiseFalls_Entities
{
    public class clsUserDTO : clsPersonDTO
    {
        [Flags]
        public enum enPermission : short
        {
            All = -1, BookAndModify = 1, CheckInOut = 2, UpdateGuestInfo = 4,
            ModifyUsers = 8
        };

        public enPermission Permission { get; set; }
        public int UserID { get; set; }
        public string UserName { get; set; }
        public string Password { get; set; }
        public bool IsActive { get; set; }
        //No need for any other constructor.
        public clsUserDTO(int UserID, string UserName, string Password, bool IsActive, enPermission Permission,
            int PersonID, string FirstName, string LastName, string Email, string Address,
            List<clsPhoneNumberDTO> PhoneNumbers, clsCountryDTO Country, clsCreationModificationInfoDTO CreationModificationInfo)
            : base(PersonID, FirstName, LastName, Email, Address, Country, CreationModificationInfo,PhoneNumbers)
        {
            this.UserID = UserID;
            this.UserName = UserName;
            this.Password = Password;
            this.IsActive = IsActive;
            this.Permission = Permission;
        }

    }
}
