
namespace ParadiseFalls_Business.Mappers
{
    internal class clsUserMapperBusiness
    {
        public static clsUserDTO ToDTO(clsUser User)
        {//will take only the info we need for updating.
            clsCountryDTO CountryDTO = new clsCountryDTO
            (
                User.Country.CountryID
            );
            //Updated by and updated at are -1 and null in add new mode.
            clsCreationModificationInfoDTO CreationModificationDTO = new clsCreationModificationInfoDTO
            (
                User.CreationModificationInfo.CreatedByUserID,
                User.CreationModificationInfo.UpdatedByUserID,
                User.CreationModificationInfo.CreatedAt, 
                User.CreationModificationInfo.UpdatedAt
            );
            List<clsPhoneNumberDTO> clsPhoneNumberDTOs = clsPhoneNumberMapperBusiness.ToDTO(User.PhoneNumbers);
            clsUserDTO UserDTO = new clsUserDTO
            (
                User.UserID, User.UserName, User.Password, User.IsActive,
                (clsUserDTO.enPermission)User.Permission, User.PersonID, User.FirstName,
                User.LastName, User.Email, User.Address, clsPhoneNumberDTOs, CountryDTO, CreationModificationDTO
            );
            return UserDTO;
        }
    }
}
