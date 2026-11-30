
namespace ParadiseFalls_Business.Mappers
{
    public class clsGuestMapperBusiness
    {
        public static clsGuestDTO ToDTO(clsGuest Guest)
        {//will take only the info we need for updating and adding new.
            clsCountryDTO CountryDTO = new clsCountryDTO
            (
                Guest.Country.CountryID
            );
            //Updated by and updated at are -1 and null in add new mode.
            clsCreationModificationInfoDTO CreationModificationDTO = new clsCreationModificationInfoDTO
            (
                Guest.CreationModificationInfo.CreatedByUserID,
                Guest.CreationModificationInfo.UpdatedByUserID,
                Guest.CreationModificationInfo.CreatedAt,
                Guest.CreationModificationInfo.UpdatedAt
            );
            List<clsPhoneNumberDTO> clsPhoneNumberDTOs = clsPhoneNumberMapperBusiness.ToDTO(Guest.PhoneNumbers);
            clsTierDTO TierDTO = new clsTierDTO
            (
                (clsTierDTO.enTier)Guest.Membership.Tier.TierID
            );
            clsMembershipDTO MembershipDTO = new clsMembershipDTO
            (
                Guest.Membership.MembershipID,
                TierDTO
            );
            clsGuestDTO GuestDTO = new clsGuestDTO
            (
                Guest.GuestID, Guest.LoyaltyNumber, Guest.EnrollmentDate, Guest.TotalPoints, MembershipDTO,
                Guest.PersonID, Guest.FirstName, Guest.LastName, Guest.Email, Guest.Address, clsPhoneNumberDTOs, CountryDTO, CreationModificationDTO
            );
            return GuestDTO;
        }
    }
}
