using System.Data;

namespace ParadiseFalls_DataAccess
{
    public static class clsGuestDataAccess
    {
        public static async Task<clsGuestDTO> FindByLoyaltyNumberAsync(string LoyaltyNumber)
        {
            clsGuestDTO GuestDTO = null;
            try
            {
                using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                {
                    using (SqlCommand Command = new SqlCommand("SP_FindGuestByLoyaltyNumber", Connection))
                    {
                        Command.CommandType = System.Data.CommandType.StoredProcedure;
                        Command.Parameters.AddWithValue("@LoyaltyNumber", LoyaltyNumber);

                        await Connection.OpenAsync();

                        using (SqlDataReader Reader = await Command.ExecuteReaderAsync())
                        {
                            if (await Reader.ReadAsync())
                            {
                                GuestDTO = clsGuestMapper.ToDTO(Reader);
                            }
                            if (GuestDTO != null && await Reader.NextResultAsync())
                            {
                                GuestDTO.PhoneNumbers = await clsPhoneNumberMapper.ToDTO(Reader);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ParadiseFalls_Common.clsEventLogging.Log(ex.Message, System.Diagnostics.EventLogEntryType.Error);
            }
            return GuestDTO;
        }

        public static async Task<clsGuestDTO> FindByEmailAsync(string Email)
        {
            clsGuestDTO GuestDTO = null;
            try
            {
                using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                {
                    using (SqlCommand Command = new SqlCommand("SP_FindGuestByEmail", Connection))
                    {
                        Command.CommandType = System.Data.CommandType.StoredProcedure;
                        Command.Parameters.AddWithValue("@Email", Email);

                        await Connection.OpenAsync();

                        using (SqlDataReader Reader = await Command.ExecuteReaderAsync())
                        {
                            if (await Reader.ReadAsync())
                            {
                                GuestDTO = clsGuestMapper.ToDTO(Reader);
                            }
                            if (GuestDTO != null && await Reader.NextResultAsync())
                            {
                                GuestDTO.PhoneNumbers = await clsPhoneNumberMapper.ToDTO(Reader);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ParadiseFalls_Common.clsEventLogging.Log(ex.Message, System.Diagnostics.EventLogEntryType.Error);
            }
            return GuestDTO;
        }

        public static async Task<clsGuestDTO> FindByGuestIDAsync(int GuestID)
        {
            clsGuestDTO GuestDTO = null;
            try
            {
                using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                {
                    using (SqlCommand Command = new SqlCommand("SP_FindGuestByGuestID", Connection))
                    {
                        Command.CommandType = System.Data.CommandType.StoredProcedure;
                        Command.Parameters.AddWithValue("@GuestID", GuestID);

                        await Connection.OpenAsync();

                        using (SqlDataReader Reader = await Command.ExecuteReaderAsync())
                        {
                            if (await Reader.ReadAsync())
                            {
                                GuestDTO = clsGuestMapper.ToDTO(Reader);
                            }
                            if (GuestDTO != null && await Reader.NextResultAsync())
                            {
                                GuestDTO.PhoneNumbers = await clsPhoneNumberMapper.ToDTO(Reader);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ParadiseFalls_Common.clsEventLogging.Log(ex.Message, System.Diagnostics.EventLogEntryType.Error);
            }
            return GuestDTO;
        }

        public static async Task<bool> AddNewAsync(clsGuestDTO GuestDTO)
        {
            try
            {
                using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                {
                    using (SqlCommand Command = new SqlCommand("SP_AddNewGuest", Connection))
                    {
                        Command.CommandType = System.Data.CommandType.StoredProcedure;
                        Command.Parameters.AddWithValue("@LoyaltyNumber", GuestDTO.LoyaltyNumber);
                        Command.Parameters.AddWithValue("@EnrollmentDate", GuestDTO.EnrollmentDate);
                        Command.Parameters.AddWithValue("@TotalPoints", GuestDTO.TotalPoints);
                        Command.Parameters.AddWithValue("@Year", GuestDTO.Membership.Year);
                        Command.Parameters.AddWithValue("@NumberOfNights", GuestDTO.Membership.NumberOfNights);
                        Command.Parameters.AddWithValue("@TierID", GuestDTO.Membership.Tier.TierID);
                        Command.Parameters.AddWithValue("@FirstName", GuestDTO.FirstName);
                        Command.Parameters.AddWithValue("@LastName", GuestDTO.LastName);
                        Command.Parameters.AddWithValue("@Email", GuestDTO.Email);
                        Command.Parameters.AddWithValue("@Address", string.IsNullOrWhiteSpace(GuestDTO.Address) ? DBNull.Value : GuestDTO.Address);
                        Command.Parameters.AddWithValue("@CountryID", GuestDTO.Country.CountryID);
                        Command.Parameters.AddWithValue("@CreatedByUserID", GuestDTO.CreationModificationInfo.CreatedByUserID);
                        Command.Parameters.AddWithValue("@CreatedAt", GuestDTO.CreationModificationInfo.CreatedAt);

                        SqlParameter OutputGuestID = new SqlParameter("@GuestID", SqlDbType.Int)
                        {
                            Direction = ParameterDirection.Output
                        };

                        SqlParameter OutputPersonID = new SqlParameter("@PersonID", SqlDbType.Int)
                        {
                            Direction = ParameterDirection.Output
                        };

                        SqlParameter OutputMembershipID = new SqlParameter("@MembershipID", SqlDbType.Int)
                        {
                            Direction = ParameterDirection.Output
                        };

                        Command.Parameters.Add(OutputGuestID);
                        Command.Parameters.Add(OutputPersonID);
                        Command.Parameters.Add(OutputMembershipID);

                        await Connection.OpenAsync();
                        int RowsAffected = await Command.ExecuteNonQueryAsync();

                        if (RowsAffected > 0)
                        {
                            GuestDTO.PersonID = (int)OutputPersonID.Value;
                            GuestDTO.GuestID = (int)OutputGuestID.Value;
                            GuestDTO.Membership.MembershipID = (int)OutputMembershipID.Value;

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

        public static async Task<bool> UpdateAsync(clsGuestDTO GuestDTO)
        {
            try
            {
                using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                {
                    using (SqlCommand Command = new SqlCommand("SP_UpdateGuest", Connection))
                    {
                        Command.CommandType = System.Data.CommandType.StoredProcedure;
                        Command.Parameters.AddWithValue("@GuestID", GuestDTO.GuestID);
                        Command.Parameters.AddWithValue("@LoyaltyNumber", GuestDTO.LoyaltyNumber);
                        Command.Parameters.AddWithValue("@EnrollmentDate", GuestDTO.EnrollmentDate);
                        Command.Parameters.AddWithValue("@TotalPoints", GuestDTO.TotalPoints);
                        Command.Parameters.AddWithValue("@PersonID", GuestDTO.PersonID);
                        Command.Parameters.AddWithValue("@FirstName", GuestDTO.FirstName);
                        Command.Parameters.AddWithValue("@LastName", GuestDTO.LastName);
                        Command.Parameters.AddWithValue("@Email", GuestDTO.Email);
                        Command.Parameters.AddWithValue("@Address", string.IsNullOrWhiteSpace(GuestDTO.Address) ? DBNull.Value : GuestDTO.Address);
                        Command.Parameters.AddWithValue("@CountryID", GuestDTO.Country.CountryID);
                        Command.Parameters.AddWithValue("@CreatedByUserID", GuestDTO.CreationModificationInfo.CreatedByUserID);
                        Command.Parameters.AddWithValue("@UpdatedByUserID", GuestDTO.CreationModificationInfo.UpdatedByUserID);
                        Command.Parameters.AddWithValue("@CreatedAt", GuestDTO.CreationModificationInfo.CreatedAt);
                        Command.Parameters.AddWithValue("@UpdatedAt", GuestDTO.CreationModificationInfo.UpdatedAt);

                        await Connection.OpenAsync();
                        int RowsAffected = await Command.ExecuteNonQueryAsync();

                        if (RowsAffected > 0)
                            return true;
                    }
                }
            }
            catch (Exception ex)
            {
                ParadiseFalls_Common.clsEventLogging.Log(ex.Message, System.Diagnostics.EventLogEntryType.Error);
            }
            return false;
        }

        public static async Task<bool> DeleteAsync(int GuestID)
        {
            try
            {
                using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                {
                    using (SqlCommand Command = new SqlCommand("SP_DeleteGuestByGuestID", Connection))
                    {
                        Command.CommandType = System.Data.CommandType.StoredProcedure;
                        Command.Parameters.AddWithValue("@GuestID", GuestID);

                        SqlParameter output = new SqlParameter("@IsDeleted", SqlDbType.Bit)
                        {
                            Direction = ParameterDirection.Output
                        };
                        Command.Parameters.Add(output);


                        await Connection.OpenAsync();
                        await Command.ExecuteNonQueryAsync();

                        return (bool)output.Value;
                    }
                }
            }
            catch (Exception ex)
            {
                ParadiseFalls_Common.clsEventLogging.Log(ex.Message, System.Diagnostics.EventLogEntryType.Error);
            }
            return false;
        }

        public static async Task<bool> IsLoyaltyNumberExist(string LoyaltyNumber)
        {
            try
            {
                using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                {
                    using (SqlCommand Command = new SqlCommand("SP_CheckLoyaltyNumberExistInGuests", Connection))
                    {
                        Command.CommandType = System.Data.CommandType.StoredProcedure;
                        Command.Parameters.AddWithValue("@LoyaltyNumber", LoyaltyNumber);

                        await Connection.OpenAsync();

                        object Result = await Command.ExecuteScalarAsync();

                        return Result != null;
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
