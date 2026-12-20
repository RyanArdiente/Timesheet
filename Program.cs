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
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();

            // 1. Load appsettings.json from the executable's directory
            IConfiguration config = new ConfigurationBuilder()
                .SetBasePath(AppContext.BaseDirectory)
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                .Build();

            // 2. Resolve the OneDrive root path
            string oneDriveRoot = Environment.GetEnvironmentVariable("Environment")
                                  ?? Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "OneDrive");

            // 3. Read nested folder and filename (TrimStart prevents root-path bugs)
            string subFolder = (config["DatabaseSettings:OneDriveSubfolder"] ?? "").TrimStart('/', '\\');
            string fileName = config["DatabaseSettings:DatabaseFileName"] ?? "appdata.db";

            // 4. Create the nested directory tree and build the full file path
            string fullFolderPath = Path.Combine(oneDriveRoot, subFolder);
            Directory.CreateDirectory(fullFolderPath);


            // 5. Pass the resolved database path into your main form
            Application.Run(new MainForm());


            var service = new ServiceCollection();
            ConfigureServices(services, fullDbPath);

            using var serviceProvider = services.BuildServiceProvider();

            try
            {
                var dbInit = serviceProvider.GetRequiredService<DatabaseInit>();
                await dbInit.InitializeAsync();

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
        private static void ConfigureServices(IServiceCollection services,)
        {
            // Store SQLite DB in %LocalAppData%\YourAppName\app.db
            var appDataFolder = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "Timesheet");
            Directory.CreateDirectory(appDataFolder);

            var dbPath = Path.Combine(appDataFolder, "Timesheet.db");
            var connectionString = $"Data Source={dbPath};Foreign Keys=True;";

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