using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ParadiseFalls_DataAccess
{
    public static class clsCountryCodeDataAccess
    {
        public static async Task<List<string>> GetAllCountryCodesAsync()
        {
            try
            {
                using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                {
                    using (SqlCommand Command = new SqlCommand("SP_GetAllCountryCodes", Connection))
                    {
                        List<string> CountryCodes = new List<string>();
                        await Connection.OpenAsync();

                        using (SqlDataReader Reader = await Command.ExecuteReaderAsync())
                        {
                            if (Reader.HasRows)
                            {
                                while (await Reader.ReadAsync())
                                {
                                    CountryCodes.Add(Reader.GetString(Reader.GetOrdinal("CountryCode")));
                                }
                            }
                        }
                        return CountryCodes;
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
