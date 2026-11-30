using System.Data;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace ParadiseFalls_DataAccess
{
    public static class clsUserDataAccess
    {
        public static async Task<clsUserDTO> FindAsync(string UserName)
        {
            clsUserDTO UserDTO = null;
            try
            {
                using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                {
                    using (SqlCommand Command = new SqlCommand("SP_FindUserByUserName", Connection))
                    {
                        Command.CommandType = System.Data.CommandType.StoredProcedure;
                        Command.Parameters.AddWithValue("@UserName", UserName);

                        await Connection.OpenAsync();

                        using (SqlDataReader Reader = await Command.ExecuteReaderAsync())
                        {
                            if (await Reader.ReadAsync())
                            {
                                UserDTO = clsUserMapper.ToDTO(Reader);
                            }
                            if (UserDTO != null && await Reader.NextResultAsync())
                            {
                                UserDTO.PhoneNumbers = await clsPhoneNumberMapper.ToDTO(Reader);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ParadiseFalls_Common.clsEventLogging.Log(ex.Message, System.Diagnostics.EventLogEntryType.Error);
            }
            return UserDTO;
        }

        public static async Task<clsUserDTO> FindAsync(int UserID)
        {
            clsUserDTO UserDTO = null;
            try
            {
                using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                {
                    using (SqlCommand Command = new SqlCommand("SP_FindUserByUserID", Connection))
                    {
                        Command.CommandType = System.Data.CommandType.StoredProcedure;
                        Command.Parameters.AddWithValue("@UserID", UserID);

                        await Connection.OpenAsync();

                        using (SqlDataReader Reader = await Command.ExecuteReaderAsync())
                        {
                            if (await Reader.ReadAsync())
                            {
                                UserDTO = clsUserMapper.ToDTO(Reader);
                            }
                            if (UserDTO != null && await Reader.NextResultAsync())
                            {
                                UserDTO.PhoneNumbers = await clsPhoneNumberMapper.ToDTO(Reader);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ParadiseFalls_Common.clsEventLogging.Log(ex.Message, System.Diagnostics.EventLogEntryType.Error);
            }
            return UserDTO;
        }

        public static async Task<bool> AddNewAsync(clsUserDTO UserDTO)
        {
            try
            {
                using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                {
                    using (SqlCommand Command = new SqlCommand("SP_AddNewUser", Connection))
                    {
                        Command.CommandType = System.Data.CommandType.StoredProcedure;
                        Command.Parameters.AddWithValue("@UserName", UserDTO.UserName);
                        Command.Parameters.AddWithValue("@Password", UserDTO.Password);
                        Command.Parameters.AddWithValue("@IsActive", UserDTO.IsActive);
                        Command.Parameters.AddWithValue("@Permission", UserDTO.Permission);
                        Command.Parameters.AddWithValue("@FirstName", UserDTO.FirstName);
                        Command.Parameters.AddWithValue("@LastName", UserDTO.LastName);
                        Command.Parameters.AddWithValue("@Email", UserDTO.Email);
                        Command.Parameters.AddWithValue("@Address", string.IsNullOrWhiteSpace(UserDTO.Address) ? DBNull.Value : UserDTO.Address);
                        Command.Parameters.AddWithValue("@CountryID", UserDTO.Country.CountryID);
                        Command.Parameters.AddWithValue("@CreatedByUserID", UserDTO.CreationModificationInfo.CreatedByUserID);
                        Command.Parameters.AddWithValue("@CreatedAt", UserDTO.CreationModificationInfo.CreatedAt);

                        SqlParameter OutputUserID = new SqlParameter("@UserID", SqlDbType.Int)
                        {
                            Direction = ParameterDirection.Output
                        };

                        SqlParameter OutputPersonID = new SqlParameter("@PersonID", SqlDbType.Int)
                        {
                            Direction = ParameterDirection.Output
                        };

                        Command.Parameters.Add(OutputUserID);
                        Command.Parameters.Add(OutputPersonID);

                        await Connection.OpenAsync();
                        int RowsAffected = await Command.ExecuteNonQueryAsync();

                        if (RowsAffected > 0)
                        {
                            UserDTO.PersonID = (int)OutputPersonID.Value;
                            UserDTO.UserID = (int)OutputUserID.Value;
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

        public static async Task<bool> UpdateAsync(clsUserDTO UserDTO)
        {
            try
            {
                using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                {
                    using (SqlCommand Command = new SqlCommand("SP_UpdateUser", Connection))
                    {
                        Command.CommandType = System.Data.CommandType.StoredProcedure;
                        Command.Parameters.AddWithValue("@UserID", UserDTO.UserID);
                        Command.Parameters.AddWithValue("@UserName", UserDTO.UserName);
                        Command.Parameters.AddWithValue("@Password", UserDTO.Password);
                        Command.Parameters.AddWithValue("@IsActive", UserDTO.IsActive);
                        Command.Parameters.AddWithValue("@Permission", UserDTO.Permission);
                        Command.Parameters.AddWithValue("@PersonID", UserDTO.PersonID);
                        Command.Parameters.AddWithValue("@FirstName", UserDTO.FirstName);
                        Command.Parameters.AddWithValue("@LastName", UserDTO.LastName);
                        Command.Parameters.AddWithValue("@Email", UserDTO.Email);
                        Command.Parameters.AddWithValue("@Address", string.IsNullOrWhiteSpace(UserDTO.Address) ? DBNull.Value : UserDTO.Address);
                        Command.Parameters.AddWithValue("@CountryID", UserDTO.Country.CountryID);
                        Command.Parameters.AddWithValue("@CreatedByUserID", UserDTO.CreationModificationInfo.CreatedByUserID);
                        Command.Parameters.AddWithValue("@UpdatedByUserID", UserDTO.CreationModificationInfo.UpdatedByUserID);
                        Command.Parameters.AddWithValue("@CreatedAt", UserDTO.CreationModificationInfo.CreatedAt);
                        Command.Parameters.AddWithValue("@UpdatedAt", UserDTO.CreationModificationInfo.UpdatedAt);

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

        public static async Task<bool> UpdatePasswordAsync(int userID, string password)
        {
            try
            {
                using (SqlConnection Connection =
                    new SqlConnection(clsDataAccessSettings.ConnectionString))
                {
                    using (SqlCommand Command =
                        new SqlCommand("SP_UpdatePasswordByUserID", Connection))
                    {
                        Command.CommandType = System.Data.CommandType.StoredProcedure;

                        Command.Parameters.AddWithValue("@UserID", userID);
                        Command.Parameters.AddWithValue("@Password", password);

                        await Connection.OpenAsync();
                        int RowsAffected = await Command.ExecuteNonQueryAsync();

                        return RowsAffected > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                ParadiseFalls_Common.clsEventLogging.Log(
                    ex.Message,
                    System.Diagnostics.EventLogEntryType.Error
                );
            }

            return false;
        }

        public static async Task<bool> IsUserNameExist(string UserName, int UserID)
        {
            try
            {
                using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                {
                    using (SqlCommand Command = new SqlCommand("SP_CheckUserNameExistForUserOrGenerally", Connection))
                    {
                        Command.CommandType = System.Data.CommandType.StoredProcedure;
                        Command.Parameters.AddWithValue("@UserName", UserName);
                        Command.Parameters.AddWithValue("@UserID", UserID);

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

        public static async Task<bool> DeleteAsync(int UserID)
        {
            try
            {
                using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                {
                    using (SqlCommand Command = new SqlCommand("SP_DeleteUserByUserID", Connection))
                    {
                        Command.CommandType = System.Data.CommandType.StoredProcedure;
                        Command.Parameters.AddWithValue("@UserID", UserID);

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

        public static async Task<bool> DeactivateUserAsync(int UserID)
        {
            try
            {
                using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                {
                    using (SqlCommand Command = new SqlCommand("SP_DeactivateUserByUserID", Connection))
                    {
                        Command.CommandType = System.Data.CommandType.StoredProcedure;
                        Command.Parameters.AddWithValue("@UserID", UserID);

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
    }
}
