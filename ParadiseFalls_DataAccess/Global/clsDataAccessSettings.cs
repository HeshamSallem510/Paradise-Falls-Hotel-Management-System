namespace ParadiseFalls_DataAccess.Global
{
    internal static class clsDataAccessSettings
    {
        public static string ConnectionString { get; }

        static clsDataAccessSettings()
        {
            var config = new ConfigurationBuilder().SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true).Build();

            ConnectionString = config.GetConnectionString("ParadiseFallsDB");
        }
    }
}
