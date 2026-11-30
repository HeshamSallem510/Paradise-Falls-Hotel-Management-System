using System.Data;

namespace ParadiseFalls_DataAccess
{
    public static class clsPhoneNumberDataAccess
    {
        //public static async Task<List<clsPhoneNumberDTO>> FindAsync(int PersonID)
        //{
        //    try
        //    {
        //        using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
        //        {
        //            using (SqlCommand Command = new SqlCommand("SP_FindPhoneNumbersByPersonID", Connection))
        //            {
        //                Command.CommandType = System.Data.CommandType.StoredProcedure;
        //                Command.Parameters.AddWithValue("@PersonID", PersonID);

        //                await Connection.OpenAsync();

        //                using (SqlDataReader Reader = await Command.ExecuteReaderAsync())
        //                {
        //                    if (Reader.HasRows)
        //                    {
        //                        return clsPhoneNumberMapper.ToDTO(Reader);
        //                    }
        //                }
        //            }
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        ParadiseFalls_Common.clsEventLogging.Log(ex.Message, System.Diagnostics.EventLogEntryType.Error);
        //    }
        //    return null;
        //}

        public static async Task<bool> AddNewAsync(clsPhoneNumberDTO PhoneNumber, int PersonID)
        {
            try
            {
                using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                {
                    using (SqlCommand Command = new SqlCommand("SP_AddPhoneNumberByPersonID", Connection))
                    {
                        Command.CommandType = System.Data.CommandType.StoredProcedure;
                        Command.Parameters.AddWithValue("@PhoneNumber", PhoneNumber.PhoneNumber);
                        Command.Parameters.AddWithValue("@CountryCodeID", PhoneNumber.CountryCode.CountryCodeID);
                        Command.Parameters.AddWithValue("@IsPreferred", PhoneNumber.IsPreferred);
                        Command.Parameters.AddWithValue("@PersonID", PersonID);

                        SqlParameter OutputPhoneID = new SqlParameter("@PhoneID", SqlDbType.Int)
                        {
                            Direction = ParameterDirection.Output
                        };

                        Command.Parameters.Add(OutputPhoneID);

                        await Connection.OpenAsync();
                        int RowsAffected = await Command.ExecuteNonQueryAsync();

                        if (RowsAffected > 0)
                        {
                            PhoneNumber.PhoneID = (int)OutputPhoneID.Value;
                            return true;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ParadiseFalls_Common.clsEventLogging.Log(ex.Message, System.Diagnostics.EventLogEntryType.Error);
            }
            return false;
        }

        public static async Task<bool> UpdateAsync(clsPhoneNumberDTO PhoneNumber)
        {
            try
            {
                using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                {
                    using (SqlCommand Command = new SqlCommand("SP_UpdatePhoneNumbersByPhoneID", Connection))
                    {
                        Command.CommandType = System.Data.CommandType.StoredProcedure;
                        Command.Parameters.AddWithValue("@PhoneID", PhoneNumber.PhoneID);
                        Command.Parameters.AddWithValue("@PhoneNumber", PhoneNumber.PhoneNumber);
                        Command.Parameters.AddWithValue("@CountryCodeID", PhoneNumber.CountryCode.CountryCodeID);
                        Command.Parameters.AddWithValue("@IsPreferred", PhoneNumber.IsPreferred);
                        
                        await Connection.OpenAsync();
                        int RowsAffected = await Command.ExecuteNonQueryAsync();

                        if (RowsAffected > 0)
                        {
                            return true;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ParadiseFalls_Common.clsEventLogging.Log(ex.Message, System.Diagnostics.EventLogEntryType.Error);
            }
            return false;
        }
    }
}
