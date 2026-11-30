using Microsoft.Win32;
namespace ParadiseFalls.Global
{
    static internal class clsCredentialManager
    {
        private static readonly RegistryKey Key = Registry.CurrentUser.CreateSubKey(@"SOFTWARE\ParadiseFalls");
        //This function will fill the login and password textboxes from the windowsregistry, if user previosuly checked "Remember Me"
        public static bool ReadCredentials(ref string UserName, ref string Password)
        {
            try
            {
                UserName = (string)Key.GetValue("UserName", null);
                Password = (string)Key.GetValue("Password", null);
                if (UserName != null && Password != null) return true;
            }
            catch (Exception ex)
            {
                ParadiseFalls_Common.clsEventLogging.Log(ex.Message, System.Diagnostics.EventLogEntryType.Error);
            }
            return false;
        }
        //This function will save the credintials in the registry. 
        public static void SaveCredentials(string UserName, string Password)
        {
            try
            {
                Key.SetValue("UserName", UserName);
                Key.SetValue("Password", Password);
            }
            catch (Exception ex)
            {
                ParadiseFalls_Common.clsEventLogging.Log(ex.Message, System.Diagnostics.EventLogEntryType.Error);
            }
        }
        //This function will delete the data in the registry.
        public static void DeleteCredentials()
        {
            try
            {
                if (Key.GetValue("UserName") != null)
                    Key.DeleteValue("UserName");
                if (Key.GetValue("Password") != null)
                    Key.DeleteValue("Password");
            }
            catch (Exception ex)
            {
                ParadiseFalls_Common.clsEventLogging.Log(ex.Message, System.Diagnostics.EventLogEntryType.Error);
            }
        }
    }
}
