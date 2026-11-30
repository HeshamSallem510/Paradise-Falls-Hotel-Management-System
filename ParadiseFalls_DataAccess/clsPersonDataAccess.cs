using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace ParadiseFalls_DataAccess
{
    public static class clsPersonDataAccess
    {
        public static async Task<bool> IsEmailExist(string EmailAddress, int PersonID)
        {
            try
            {
                using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                {
                    using (SqlCommand Command = new SqlCommand("SP_CheckEmailExistForPersonOrGenerally", Connection))
                    {
                        Command.CommandType = System.Data.CommandType.StoredProcedure;
                        Command.Parameters.AddWithValue("@EmailAddress", EmailAddress);
                        Command.Parameters.AddWithValue("@PersonID", PersonID);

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
