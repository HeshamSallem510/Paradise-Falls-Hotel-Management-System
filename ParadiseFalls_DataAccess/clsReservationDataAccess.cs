using System.Data;

namespace ParadiseFalls_DataAccess
{
    public class clsReservationDataAccess
    {
        public static async Task<clsReservationDTO> FindAsync(string ReservationNumber)
        {
            clsReservationDTO ReservationDTO = null;
            try
            {
                using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                {
                    using (SqlCommand Command = new SqlCommand("SP_FindReservationByReservationNumber", Connection))
                    {
                        Command.CommandType = System.Data.CommandType.StoredProcedure;
                        Command.Parameters.AddWithValue("@ReservationNumber", ReservationNumber);

                        await Connection.OpenAsync();

                        using (SqlDataReader Reader = await Command.ExecuteReaderAsync())
                        {
                            if (await Reader.ReadAsync())
                            {
                                ReservationDTO = clsReservationMapper.ToDTO(Reader);
                            }
                            if (ReservationDTO != null && await Reader.NextResultAsync())
                            {
                                ReservationDTO.ReservationRooms = await clsReservationRoomsMapper.ToDTO(Reader);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ParadiseFalls_Common.clsEventLogging.Log(ex.Message, System.Diagnostics.EventLogEntryType.Error);
            }
            return ReservationDTO;
        }

        public static async Task<bool> IsReservationNumberExist(string ReservationNumber)
        {
            try
            {
                using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                {
                    using (SqlCommand Command = new SqlCommand("SP_CheckReservationExistInReservations", Connection))
                    {
                        Command.CommandType = System.Data.CommandType.StoredProcedure;
                        Command.Parameters.AddWithValue("@ReservationNumber", ReservationNumber);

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

        public static async Task<bool> CancelReservationAsync(int ReservationID, int UserID)
        {
            try
            {
                using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                {
                    using (SqlCommand Command = new SqlCommand("SP_CancelReservationByReservationID", Connection))
                    {
                        Command.CommandType = System.Data.CommandType.StoredProcedure;
                        Command.Parameters.AddWithValue("@ReservationID", ReservationID);
                        Command.Parameters.AddWithValue("@UserID", UserID);

                        SqlParameter output = new SqlParameter("@IsCancelled", SqlDbType.Bit)
                        {
                            Direction = ParameterDirection.Output
                        };
                        Command.Parameters.Add(output);


                        await Connection.OpenAsync();
                        await Command.ExecuteNonQueryAsync();

                        return output.Value != DBNull.Value && (bool)output.Value;
                    }
                }
            }
            catch (Exception ex)
            {
                ParadiseFalls_Common.clsEventLogging.Log(ex.Message, System.Diagnostics.EventLogEntryType.Error);
            }
            return false;
        }

        public static async Task<bool> AddNewAsync(clsReservationDTO ReservationDTO)
        {
            try
            {
                using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                {
                    var ReservationItemType = new DataTable();
                    ReservationItemType.Columns.Add("ItemKey", typeof(int));
                    ReservationItemType.Columns.Add("RoomTypeID", typeof(byte));
                    ReservationItemType.Columns.Add("IsActive", typeof(bool));
                    ReservationItemType.Columns.Add("Adults", typeof(byte));
                    ReservationItemType.Columns.Add("Children", typeof(byte));


                    var ReservationItemRateType = new DataTable();
                    ReservationItemRateType.Columns.Add("ItemKey", typeof(int));
                    ReservationItemRateType.Columns.Add("Night", typeof(DateTime));
                    ReservationItemRateType.Columns.Add("NightlyRate", typeof(decimal));
                    ReservationItemRateType.Columns.Add("RateType", typeof(byte));

                    int ItemKey = 1; //Temp key for mapping in DB

                    foreach (var item in ReservationDTO.ReservationRooms)
                    {
                        ReservationItemType.Rows.Add(
                            ItemKey,
                            item.RoomTypeID,
                            item.IsActive,
                            item.Adults,
                            item.Children
                        );

                        foreach (var rate in item.RoomRates)
                        {
                            ReservationItemRateType.Rows.Add(
                                ItemKey,
                                rate.Night,
                                rate.NightlyRate,
                                rate.RateType
                            );
                        }

                        ItemKey++;
                    }

                    using (SqlCommand Command = new SqlCommand("SP_AddNewReservation", Connection))
                    {
                        Command.CommandType = System.Data.CommandType.StoredProcedure;
                        Command.Parameters.AddWithValue("@ReservationNumber", ReservationDTO.ReservationNumber);
                        Command.Parameters.AddWithValue("@CheckInDate", ReservationDTO.CheckInDate);
                        Command.Parameters.AddWithValue("@CheckOutDate", ReservationDTO.CheckOutDate);
                        Command.Parameters.AddWithValue("@StatusID", ReservationDTO.ReservationStatus.StatusID);
                        Command.Parameters.AddWithValue("@SpecialRequests", ReservationDTO.SpecialRequests);
                        Command.Parameters.AddWithValue("@CreatedAt", ReservationDTO.CreationModificationInfo.CreatedAt);
                        Command.Parameters.AddWithValue("@CreatedByUserID", ReservationDTO.CreationModificationInfo.CreatedByUserID);
                        Command.Parameters.AddWithValue("@GuestID", 
                            ReservationDTO.GuestMembershipID == -1 ? DBNull.Value : ReservationDTO.GuestMembershipID);
                        Command.Parameters.AddWithValue("@FirstName", ReservationDTO.ReservationGuestDetails.FirstName);
                        Command.Parameters.AddWithValue("@LastName", ReservationDTO.ReservationGuestDetails.LastName);
                        Command.Parameters.AddWithValue("@Email", ReservationDTO.ReservationGuestDetails.Email);
                        Command.Parameters.AddWithValue("@Address", string.IsNullOrWhiteSpace(ReservationDTO.ReservationGuestDetails.Address)
                            ? DBNull.Value : ReservationDTO.ReservationGuestDetails.Address);
                        Command.Parameters.AddWithValue("@CountryID", ReservationDTO.ReservationGuestDetails.Country.CountryID);

                        SqlParameter p1 = Command.Parameters.AddWithValue("@ReservationItemType", ReservationItemType);
                        p1.SqlDbType = SqlDbType.Structured;
                        p1.TypeName = "ReservationItemType";

                        SqlParameter p2 = Command.Parameters.AddWithValue("@ReservationItemRateType", ReservationItemRateType);
                        p2.SqlDbType = SqlDbType.Structured;
                        p2.TypeName = "ReservationItemRateType";



                        SqlParameter OutputGuestIDNoMembership = new SqlParameter("@GuestIDNoMembership", SqlDbType.Int)
                        {
                            Direction = ParameterDirection.Output
                        };

                        SqlParameter OutputReservationID = new SqlParameter("@ReservationID", SqlDbType.Int)
                        {
                            Direction = ParameterDirection.Output
                        };

                        Command.Parameters.Add(OutputGuestIDNoMembership);
                        Command.Parameters.Add(OutputReservationID);

                        await Connection.OpenAsync();
                        int RowsAffected = await Command.ExecuteNonQueryAsync();

                        if (RowsAffected > 0)
                        {
                            ReservationDTO.ReservationGuestDetails.GuestIDNoMembership = (int)OutputGuestIDNoMembership.Value;
                            ReservationDTO.ReservationID = (int)OutputReservationID.Value;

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
