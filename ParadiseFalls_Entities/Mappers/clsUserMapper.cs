namespace ParadiseFalls_Entities.Mappers
{
    public static class clsUserMapper
    {
        public static clsUserDTO ToDTO(SqlDataReader Reader)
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
            clsUserDTO UserDTO = new clsUserDTO
            (
                Reader.GetInt32(Reader.GetOrdinal("UserID")),
                Reader.GetString(Reader.GetOrdinal("UserName")),
                Reader.GetString(Reader.GetOrdinal("Password")),
                Reader.GetBoolean(Reader.GetOrdinal("IsActive")),
                (clsUserDTO.enPermission)Reader.GetInt16(Reader.GetOrdinal("Permission")),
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
            return UserDTO;
        }
    }
}
