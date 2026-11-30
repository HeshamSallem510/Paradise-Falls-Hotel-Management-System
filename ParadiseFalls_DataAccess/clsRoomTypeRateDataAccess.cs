using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace ParadiseFalls_DataAccess
{
    public class clsRoomTypeRateDataAccess
    {
        public static async Task<Dictionary<byte, clsRoomTypeRateDTO>> GetRoomsRates(DateTime CheckInDate, DateTime CheckOutDate)
        {
            Dictionary<byte, clsRoomTypeRateDTO> RoomsRatesDTOs = new Dictionary<byte, clsRoomTypeRateDTO>();
            
            try
            {
                using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                {
                    using (SqlCommand Command = new SqlCommand("SP_GetNightlyRates", Connection))
                    {
                        Command.CommandType = System.Data.CommandType.StoredProcedure;
                        Command.Parameters.AddWithValue("@CheckInDate", CheckInDate);
                        Command.Parameters.AddWithValue("@CheckOutDate", CheckOutDate);

                        await Connection.OpenAsync();

                        using (SqlDataReader Reader = await Command.ExecuteReaderAsync())
                        {
                            if (Reader.HasRows)
                            {
                                RoomsRatesDTOs = await clsRoomTypeRateMapper.ToDTO(Reader);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ParadiseFalls_Common.clsEventLogging.Log(ex.Message, System.Diagnostics.EventLogEntryType.Error);
            }
            return RoomsRatesDTOs;
        }
    }
}
