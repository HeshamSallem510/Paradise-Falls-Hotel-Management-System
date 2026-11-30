using ParadiseFalls_Business.Mappers;
using ParadiseFalls_Common;
using System.Net.Mail;

namespace ParadiseFalls_Business
{
    public class clsUser : clsPerson
    {
        [Flags]
        public enum enPermission : short
        {
            All = -1, BookAndModify = 1, CheckInOut = 2, UpdateGuestInfo = 4,
            ModifyUsers = 8
        };

        private bool _IsPasswordChanged;

        private string _Password;

        public enPermission Permission { get; set; }
        public int UserID { get; set; }
        public string UserName { get; set; }

        public string Password 
        { 
            get
            {
                return _Password;
            }
            set
            {
                _Password = value;
                _IsPasswordChanged = true; // to ensure hashing
            }
        }
        public bool IsActive { get; set; }

        //This constructor is for add new mode.
        public clsUser()
        {
            UserID = -1;
            UserName = "";
            Password = "";
            Permission = enPermission.CheckInOut;
            IsActive = true;
        }

        //This constructor is for find mode. 
        public clsUser(clsUserDTO UserDTO) : 
            base(UserDTO.FirstName, UserDTO.LastName, UserDTO.Email, UserDTO.Country, UserDTO.CreationModificationInfo,
                UserDTO.PhoneNumbers, UserDTO.Address, UserDTO.PersonID)
        {
            UserID = UserDTO.UserID;
            UserName = UserDTO.UserName;
            Password = UserDTO.Password;
            IsActive = UserDTO.IsActive;
            Permission = (enPermission)UserDTO.Permission;
            _IsPasswordChanged = false;//so if user saves again without modifying anything, password doesn't get hashed again.
        }

        private async Task<bool> _AddNewUserAsync()
        {
            clsUserDTO UserDTO = clsUserMapperBusiness.ToDTO(this);
            if (await clsUserDataAccess.AddNewAsync(UserDTO))
            {
                this.PersonID = UserDTO.PersonID;
                this.UserID = UserDTO.UserID;
                
                if (UserDTO.PhoneNumbers != null && UserDTO.PhoneNumbers.Count > 0)
                {
                    await clsPhoneNumber.AddPhoneNumbersAsync(this, UserDTO.PhoneNumbers);
                }
                return true;
            }
            return false;
        }

        private async Task<bool> _UpdateUserAsync()
        {
            clsUserDTO UserDTO = clsUserMapperBusiness.ToDTO(this);
            if (await clsUserDataAccess.UpdateAsync(UserDTO))
            {
                if (UserDTO.PhoneNumbers != null && UserDTO.PhoneNumbers.Count > 0)
                {
                    await clsPhoneNumber.UpdatePhoneNumbersAsync(this, UserDTO.PhoneNumbers);
                }
                return true;
            }
            return false;
        }
        public static async Task<bool> DeleteAsync(int UserID)
        {
            return await clsUserDataAccess.DeleteAsync(UserID);
        }

        public static async Task<clsUser> FindAsync(string UserName)
        {
            clsUserDTO UserDTO = await clsUserDataAccess.FindAsync(UserName);
            if (UserDTO != null)
            {
                return new clsUser(UserDTO);
            }
            return null;
        }

        public static async Task<clsUser> FindAsync(int UserID)
        {
            clsUserDTO UserDTO = await clsUserDataAccess.FindAsync(UserID);
            if (UserDTO != null)
            {
                return new clsUser(UserDTO);
            }
            return null;
        }

        private void _HashIfPasswordChanged()
        {
            if (_IsPasswordChanged)
            {
                _Password = clsCryptography.HashPassword(_Password);
                _IsPasswordChanged = false;
            }
        }

        public async Task<bool> SaveAsync()
        {
            _HashIfPasswordChanged();
            _NormalizePermissions();
            switch (Mode)
            {
                case enMode.AddNew:
                    if (await _AddNewUserAsync())
                    {
                        Mode = enMode.Update;
                        return true;
                    }
                    else
                        return false;
                case enMode.Update:
                    return await _UpdateUserAsync();
            }
            return false;
        }

        public async Task<bool> SavePasswordAsync()
        {
            _HashIfPasswordChanged();
            return await clsUserDataAccess.UpdatePasswordAsync(UserID, _Password);
        }

        public static async Task<bool> IsUserNameExist(string UserName, int UserID = -1)
        {
            return await clsUserDataAccess.IsUserNameExist(UserName, UserID);
        }

        public async Task<bool> DeactivateUserAsync()
        {
            return await clsUserDataAccess.DeactivateUserAsync(UserID);
        }

        public bool CheckAccessPermission(enPermission Permission)
        {
            if (this.Permission == enPermission.All)
                return true;

            if ((Permission & this.Permission) == Permission)
                return true;
            else
                return false;
        }
        //This function ensures permissions are added correctly, permission 4 for example includes all permissions below it
        //So will end up being 7
        private void _NormalizePermissions()
        {
            if (Permission == enPermission.All)
                return;

            Permission = (enPermission)(((short)Permission << 1) - 1);
        }
    }
}
