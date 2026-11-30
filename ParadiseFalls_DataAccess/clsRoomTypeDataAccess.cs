using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace ParadiseFalls_DataAccess
{
    public static class clsRoomTypeDataAccess
    {
        //public static async Task<List<clsRoomTypeDTO>> GetRoomTypesAvailability(DateTime RequestedCheckIn, DateTime RequestedCheckOut)
        //{
        //    List<clsRoomTypeDTO> RoomTypesDTO = null;
        //    try
        //    {
        //        using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
        //        {
        //            using (SqlCommand Command = new SqlCommand("SP_GetRoomTypesAvailability", Connection))
        //            {
        //                Command.CommandType = System.Data.CommandType.StoredProcedure;
        //                Command.Parameters.AddWithValue("@RequestedCheckIn", RequestedCheckIn);
        //                Command.Parameters.AddWithValue("@RequestedCheckOut", RequestedCheckOut);

        //                await Connection.OpenAsync();

        //                using (SqlDataReader Reader = await Command.ExecuteReaderAsync())
        //                {
        //                    if (Reader.HasRows)
        //                    {
        //                        RoomTypesDTO = await clsRoomTypeMapper.ToDTO(Reader);
        //                    }
        //                }
        //            }
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        ParadiseFalls_Common.clsEventLogging.Log(ex.Message, System.Diagnostics.EventLogEntryType.Error);
        //    }
        //    return RoomTypesDTO;
        //}

        public static async Task<List<clsRoomTypeDTO>> GetRoomTypes(DateTime RequestedCheckIn, DateTime RequestedCheckOut)
        {
            List<clsRoomTypeDTO> RoomTypesDTO = new List<clsRoomTypeDTO>();
            try
            {
                using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                {
                    using (SqlCommand Command = new SqlCommand("SP_GetRoomTypes", Connection))
                    {
                        Command.CommandType = System.Data.CommandType.StoredProcedure;
                        Command.Parameters.AddWithValue("@RequestedCheckIn", RequestedCheckIn);
                        Command.Parameters.AddWithValue("@RequestedCheckOut", RequestedCheckOut);

                        await Connection.OpenAsync();

                        using (SqlDataReader Reader = await Command.ExecuteReaderAsync())
                        {
                            if (Reader.HasRows)
                            {
                                RoomTypesDTO = await clsRoomTypeMapper.ToDTO(Reader);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ParadiseFalls_Common.clsEventLogging.Log(ex.Message, System.Diagnostics.EventLogEntryType.Error);
            }
            return RoomTypesDTO;
        }
    }
}
