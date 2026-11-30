using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ParadiseFalls_Entities.Mappers
{
    public static class clsGuestMapper
    {
        public static clsGuestDTO ToDTO(SqlDataReader Reader)
        {
            clsCountryDTO CountryDTO = new clsCountryDTO
            (
                Reader.GetInt16(Reader.GetOrdinal("CountryID")),
                Reader.GetString(Reader.GetOrdinal("CountryName"))
            );
            clsCreationModificationInfoDTO CreationInfoDTO = new clsCreationModificationInfoDTO
            (
                Reader.GetInt32(Reader.GetOrdinal("CreatedByUserID")),
                Reader.IsDBNull(Reader.GetOrdinal("UpdatedByUserID"))
                ? -1 : Reader.GetInt32(Reader.GetOrdinal("UpdatedByUserID")),
                Reader.GetDateTime(Reader.GetOrdinal("CreatedAt")),
                Reader.IsDBNull(Reader.GetOrdinal("UpdatedAt"))
                ? null : Reader.GetDateTime(Reader.GetOrdinal("UpdatedAt"))
            );
            clsTierDTO TierDTO = new clsTierDTO
            (
                (clsTierDTO.enTier)Reader.GetInt16(Reader.GetOrdinal("TierID")),
                Reader.GetString(Reader.GetOrdinal("TierName")),
                Reader.GetInt16(Reader.GetOrdinal("RequiredNights"))
            );
            clsMembershipDTO MembershipDTO = new clsMembershipDTO
            (
                Reader.GetInt32(Reader.GetOrdinal("MembershipID")),
                Reader.GetInt16(Reader.GetOrdinal("Year")),
                Reader.GetInt16(Reader.GetOrdinal("NumberOfNights")),
                TierDTO
            );
            clsGuestDTO GuestDTO = new clsGuestDTO
            (
                Reader.GetInt32(Reader.GetOrdinal("GuestID")),
                Reader.GetString(Reader.GetOrdinal("LoyaltyNumber")),
                Reader.GetDateTime(Reader.GetOrdinal("EnrollmentDate")),
                Reader.GetInt32(Reader.GetOrdinal("TotalPoints")),
                MembershipDTO,
                Reader.GetInt32(Reader.GetOrdinal("PersonID")),
                Reader.GetString(Reader.GetOrdinal("FirstName")),
                Reader.GetString(Reader.GetOrdinal("LastName")),
                Reader.GetString(Reader.GetOrdinal("Email")),
                Reader.IsDBNull(Reader.GetOrdinal("Address"))
                ? "" : Reader.GetString(Reader.GetOrdinal("Address")),
                new List<clsPhoneNumberDTO>(), //Send a new empty to ensure we don't have any nulls
                CountryDTO,
                CreationInfoDTO
            );
            return GuestDTO;
        }
    }
}
