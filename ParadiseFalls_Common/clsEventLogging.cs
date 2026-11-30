using System;
using System.Diagnostics;

namespace ParadiseFalls_Common
{
    public static class clsEventLogging
    {
        public static void Log(string Message, EventLogEntryType EntryType)
        {
            string SourceName = "ParadiseFalls";
            try
            {
                if (!EventLog.SourceExists(SourceName))
                {
                    EventLog.CreateEventSource(SourceName, "Application");
                }
                EventLog.WriteEntry(SourceName, Message, EntryType);
            }
            catch (Exception InnerEx)
            {
                try
                {
                    EventLog.WriteEntry(SourceName, InnerEx.Message, EventLogEntryType.Error);
                }
                catch
                {

                }
            }
        }
    }
}
