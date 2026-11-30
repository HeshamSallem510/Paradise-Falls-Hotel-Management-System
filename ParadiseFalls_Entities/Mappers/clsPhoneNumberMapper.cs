using System.Reflection.PortableExecutable;

namespace ParadiseFalls_Entities.Mappers
{
    public static class clsPhoneNumberMapper
    {
        public static async Task<List<clsPhoneNumberDTO>> ToDTO(SqlDataReader Reader)
        {
            List<clsPhoneNumberDTO> clsPhoneNumberDTOs = new List<clsPhoneNumberDTO>();
            while (await Reader.ReadAsync())
            {
                clsCountryDTO CountryDTO = new clsCountryDTO
                (
                    Reader.GetInt16(Reader.GetOrdinal("CountryID")),
                    Reader.GetString(Reader.GetOrdinal("CountryName"))
                );
                clsCountryCodeDTO CountryCodeDTO = new clsCountryCodeDTO
                (
                    Reader.GetInt16(Reader.GetOrdinal("CountryCodeID")),
                    Reader.GetString(Reader.GetOrdinal("CountryCode")),
                    CountryDTO
                );
                clsPhoneNumberDTOs.Add(new clsPhoneNumberDTO
                (
                    Reader.GetInt32(Reader.GetOrdinal("PhoneID")),
                    Reader.GetString(Reader.GetOrdinal("PhoneNumber")),
                    CountryCodeDTO,
                    Reader.GetBoolean(Reader.GetOrdinal("IsPreferred"))
                ));
            }
            return clsPhoneNumberDTOs;
        }
    }
}
