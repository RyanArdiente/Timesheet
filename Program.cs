using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Configuration;
using Timesheet.Data;
using Timesheet.Data.Providers;

namespace Timesheet
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static async Task Main()
        {
            try
            {
            ApplicationConfiguration.Initialize();

            var services = new ServiceCollection();
                // 1. Load appsettings.json from the executable's directory
                IConfiguration config = new ConfigurationBuilder()
                    .SetBasePath(Directory.GetCurrentDirectory())
                    .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                    .Build();

                // 2. Resolve the OneDrive root path
                string oneDriveRoot = config["DatabaseSettings:OneDriveFolder"] ?? "";

                // 3. Read nested folder and filename (TrimStart prevents root-path bugs)
                string subFolder = (config["DatabaseSettings:OneDriveSubfolder"] ?? "").TrimStart('/', '\\');
                string fileName = config["DatabaseSettings:DatabaseFileName"] ?? "Timesheet.db";

                // 4. Create the nested directory tree and build the full file path
                string fullFolderPath = Path.Combine(oneDriveRoot, subFolder);
                Directory.CreateDirectory(fullFolderPath);


                var dbPath = Path.Combine(fullFolderPath, fileName);
                var connectionString = $"Data Source={dbPath};Foreign Keys=True;";
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.

            ConfigureServices(services, connectionString);
            using var serviceProvider = services.BuildServiceProvider();


                var dbInit = serviceProvider.GetRequiredService<DatabaseInit>();
                dbInit.InitializeDatabase(connectionString);

                var mainForm = serviceProvider.GetRequiredService<MainForm>();
                Application.Run(mainForm);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Failed to initialize database: {ex.Message}",
                    "Startup Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
        private static void ConfigureServices(IServiceCollection services, string connectionString)
        {
            // Data Layer
            services.AddSingleton<IDbConnectionFactory>(_ => new SqliteConnectionFactory(connectionString));
            services.AddTransient<IDapperProvider, DapperProvider>();
            services.AddTransient<DatabaseInit>();
            //services.AddTransient<ProductRepository>();

            // Forms
            services.AddTransient<MainForm>();
        }
    }
}