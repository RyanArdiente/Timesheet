using Dapper;
using Microsoft.Data.Sqlite;
using Timesheet.Data.Models;

namespace Timesheet.Data
{
    public class DatabaseInit
    {
        private readonly IDbConnectionFactory _connectionFactory;

        private readonly string _connectionString;
        public DatabaseInit(IDbConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }
        public DatabaseInit()
        {
            string folder = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "Timesheet");

            Directory.CreateDirectory(folder);
            string dbPath = Path.Combine(folder, "app.db");

            _connectionString = $"Data Source={dbPath};Foreign Keys=True;";
        }

        private SqliteConnection CreateConnection() => new SqliteConnection(_connectionString);

        public async Task InitializeDatabase()
        {
            using var connection = CreateConnection();
            connection.Open();
            // WAL mode improves read/write concurrency in desktop apps
            connection.Execute("PRAGMA journal_mode = WAL;");

            using var transaction = connection.BeginTransaction();
            var command = connection.CreateCommand();

            //1. Create Tables 
            CreateTables(connection, transaction);

            //2. Create Seed Data
            SeedPositionRateData(connection, transaction);
            SeedPositionTypeData(connection, transaction);
            SeedPositionData(connection, transaction);
            SeedSchoolTypeData(connection, transaction);
            SeedSchoolData(connection, transaction);
            
            //3. Commit and save everything
            transaction.Commit();
        }
        #region Data Setup
        private static void CreateTables(SqliteConnection conn, SqliteTransaction tx)
        {
            conn.Execute("""
                CREATE TABLE IF NOT EXISTS SchoolType (
                    SchoolTypeId INTEGER PRIMARY KEY AUTOINCREMENT,
                    Name TEXT NOT NULL,
                    IsActive INTEGER NOT NULL DEFAULT 1 CHECK (IsActive IN (0,1))
                );

                CREATE TABLE IF NOT EXISTS School (
                    SchoolId INTEGER PRIMARY KEY AUTOINCREMENT,
                    SchoolTypeId INTEGER NOT NULL,
                    Name TEXT NOT NULL,
                    IsActive INTEGER NOT NULL DEFAULT 1 CHECK (IsActive IN (0,1))
                    FOREIGN KEY (SchoolTypeId) REFERENCES SchoolType(SchoolTypeId)
                        ON DELETE CASCADE
                );

                CREATE TABLE IF NOT EXISTS SubstituteCode (
                    SubstituteId INTEGER PRIMARY KEY AUTOINCREMENT,
                    Name TEXT NOT NULL,
                    IsActive INTEGER NOT NULL DEFAULT 1 CHECK (IsActive IN (0,1))
                );

                CREATE TABLE IF NOT EXISTS PositionRate (
                    PositionRateId INTEGER PRIMARY KEY AUTOINCREMENT,
                    HourlyRate REAL NOT NULL,
                    IsActive INTEGER NOT NULL DEFAULT 1 CHECK (IsActive IN (0,1))
                );

                CREATE TABLE IF NOT EXISTS PositionType (
                    PositionTypeId INTEGER PRIMARY KEY AUTOINCREMENT,
                    Name Text NOT NULL,
                    IsActive INTEGER NOT NULL DEFAULT 1 CHECK (IsActive IN (0,1))
                );

                CREATE TABLE IF NOT EXISTS SubstituteCode (
                    SubstituteCodeId INTEGER PRIMARY KEY AUTOINCREMENT,
                    Name Text NOT NULL,
                    IsActive INTEGER NOT NULL DEFAULT 1 CHECK (IsActive IN (0,1))
                );

                CREATE TABLE IF NOT EXISTS Position (
                    PositionId INTEGER PRIMARY KEY AUTOINCREMENT,
                    Name TEXT NOT NULL,
                    PostionType INTEGER NOT NULL,
                    PositionRateId INTEGER NOT NULL,
                    IsActive INTEGER NOT NULL DEFAULT 1 CHECK (IsActive IN (0,1)),
                    FOREIGN KEY (PositionRateId) REFERENCES PositionRate(PositionRateId)
                        ON DELETE CASCADE
                );

                CREATE TABLE IF NOT EXISTS Hours (
                    HoursId INTEGER PRIMARY KEY AUTOINCREMENT,
                    Date TEXT NOT NULL,
                    SchoolId INTEGER NOT NULL,
                    HoursWorked INTEGER NOT NULL,
                    TimesheetFormattedHours REAL NOT NULL,
                    PositionId INTEGER NOT NULL,
                    FOREIGN KEY (PositionId) REFERENCES Position(PositionId)
                        ON DELETE CASCADE
                );

            """, transaction: tx);
        }
        private static void SeedSchoolData(SqliteConnection conn, SqliteTransaction tx)
        {
            var categories = new[]
            {
                new { Name = "General" },
                new { Name = "Work" },
                new { Name = "Personal" }
            };

            conn.Execute(
                "INSERT OR IGNORE INTO Categories (Name) VALUES (@Name);",
                categories,
                transaction: tx);
        }

        private static void SeedSchoolTypeData(SqliteConnection conn, SqliteTransaction tx)
        {
            var schoolTypes = new List<SchoolType>() 
            {

                new SchoolType { Name = "Elementary", IsActive = true },
                new SchoolType { Name = "Middle School", IsActive = true  },
                new SchoolType { Name = "High School", IsActive = true  }
            };

            conn.Execute(
                "INSERT OR IGNORE INTO SchoolType" +
                " (Name, IsActive) VALUES (@Name, @IsActive) ;",
                schoolTypes,
                transaction: tx);
        }
        private static void SeedPositionData(SqliteConnection conn, SqliteTransaction tx)
        {

        }
        private static void SeedPositionRateData(SqliteConnection conn, SqliteTransaction tx)
        {
            var schoolTypes = new List<PositionType>()
            {

                new PositionType { Name = "Clerical", IsActive = true },
                new PositionType { Name = "Student Supervison Aide", IsActive = true  },
                new PositionType { Name = "Paraeducator", IsActive = true  },
                new PositionType { Name = "Paraeducator-Special Education", IsActive = true  }
            };

            conn.Execute(
                "INSERT OR IGNORE INTO PositionType" +
                " (Name, IsActive) VALUES (@Name, @IsActive) ;",
                schoolTypes,
                transaction: tx);
        }
        private static void SeedPositionTypeData(SqliteConnection conn, SqliteTransaction tx)
        {
            var schoolTypes = new List<PositionType>()
            {

                new PositionType { Name = "Clerical", IsActive = true },
                new PositionType { Name = "Student Supervison Aide", IsActive = true  },
                new PositionType { Name = "Paraeducator", IsActive = true  },
                new PositionType { Name = "Paraeducator-Special Education", IsActive = true  }
            };

            conn.Execute(
                "INSERT OR IGNORE INTO PositionType" +
                " (Name, IsActive) VALUES (@Name, @IsActive) ;",
                schoolTypes,
                transaction: tx);
        }
        #endregion

        public async Task<IEnumerable<Note>> GetNotesAsync()
        {
            using var connection = CreateConnection();
            return await connection.QueryAsync<Note>("SELECT Id, Title FROM Notes;");
        }

        public async Task AddNoteAsync(string title)
        {
            using var connection = CreateConnection();
            await connection.ExecuteAsync(
                "INSERT INTO Notes (Title) VALUES (@Title);",
                new { Title = title });
        }
    }
}
