using System.Data;

namespace ParadiseFalls_DataAccess
{
    public static class clsCountryDataAccess
    {
        public static async Task<List<string>> GetAllCountriesAsync()
        {
            try
            {
                using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                {
                    using (SqlCommand Command = new SqlCommand("SP_GetAllCountries", Connection))
                    {
                        List<string> Countries = new List<string>();
                        await Connection.OpenAsync();

                        using (SqlDataReader Reader = await Command.ExecuteReaderAsync())
                        {
                            if (Reader.HasRows)
                            {
                                while (await Reader.ReadAsync())
                                {
                                    Countries.Add(Reader.GetString(Reader.GetOrdinal("CountryName")));
                                }
                            }
                        }
                        return Countries;
                    }
                }
            }
            catch (Exception ex)
            {
                ParadiseFalls_Common.clsEventLogging.Log(ex.Message, System.Diagnostics.EventLogEntryType.Error);
            }
            return null;
        }
    }
}
