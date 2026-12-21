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
            SeedSchoolData(connection, transaction);
            SeedSubstituteCodeData(connection, transaction);
            SeedPositionRateData(connection, transaction);
            SeedPositionData(connection, transaction);
            
            //3. Commit and save everything
            transaction.Commit();
        }
        #region Data Setup
        private static void CreateTables(SqliteConnection conn, SqliteTransaction tx)
        {
            conn.Execute("""

                CREATE TABLE IF NOT EXISTS School (
                    SchoolId INTEGER PRIMARY KEY AUTOINCREMENT,
                    SchoolType TEXT NOT NULL,
                    Name TEXT NOT NULL,
                    IsActive INTEGER NOT NULL DEFAULT 1 CHECK (IsActive IN (0,1))
                );

                CREATE TABLE IF NOT EXISTS SubstituteCode (
                    SubstituteCodeId INTEGER PRIMARY KEY AUTOINCREMENT,
                    Name TEXT NOT NULL,
                    SchoolId INTEGER NOT NULL,
                    IsActive INTEGER NOT NULL DEFAULT 1 CHECK (IsActive IN (0,1)),
                    FOREIGN KEY (SchoolId) REFERENCES School(SchoolId)
                        ON DELETE NO ACTION            
                );

                CREATE TABLE IF NOT EXISTS PositionRate (
                    PositionRateId INTEGER PRIMARY KEY AUTOINCREMENT,
                    HourlyRate REAL NOT NULL,
                    IsActive INTEGER NOT NULL DEFAULT 1 CHECK (IsActive IN (0,1))
                );         

                CREATE TABLE IF NOT EXISTS Position (
                    PositionId INTEGER PRIMARY KEY AUTOINCREMENT,
                    Name TEXT NOT NULL,
                    PositionRateId INTEGER NOT NULL,
                    IsActive INTEGER NOT NULL DEFAULT 1 CHECK (IsActive IN (0,1)),
                    FOREIGN KEY (PositionRateId) REFERENCES PositionRate(PositionRateId)
                        ON DELETE NO ACTION
                );

                CREATE TABLE IF NOT EXISTS Hours (
                    HoursId INTEGER PRIMARY KEY AUTOINCREMENT,
                    Date TEXT NOT NULL,
                    SchoolId INTEGER NOT NULL,
                    HoursWorked INTEGER NOT NULL,
                    TimesheetFormattedHours REAL NOT NULL,
                    PositionId INTEGER NOT NULL,
                    FOREIGN KEY (PositionId) REFERENCES Position(PositionId) ON DELETE NO ACTION,
                    FOREIGN KEY (SchoolId) REFERENCES School(SchoolId) ON DELETE NO ACTION,
                );

            """, transaction: tx);
        }

        private static void SeedSchoolData(SqliteConnection conn, SqliteTransaction tx)
        {
            var schools = new List<School>()
            {
                new School { SchoolType = "Elementary", Name = "Buena Vista", IsActive = true }
            };

            conn.Execute(
                "INSERT OR IGNORE INTO School " +
                "(SchoolType, Name, IsActive) VALUES (@SchoolType, @Name, @IsActive);",
                schools,
                transaction: tx);
        }
        private static void SeedSubstituteCodeData(SqliteConnection conn, SqliteTransaction tx)
        {
            var substituteCodes = new List<SubstituteCode>()
            {
                new SubstituteCode{ Name = "Vacancy", SchoolId = 0, IsActive=true },
                new SubstituteCode{ Name = "Melissa Gomez", SchoolId = 0, IsActive=true },
                new SubstituteCode{ Name = "Monica Harnden", SchoolId = 0, IsActive=true },
                new SubstituteCode{ Name = "Belinda Machado", SchoolId = 0, IsActive=true },
                new SubstituteCode{ Name = "Vividiana Myuzka", SchoolId = 0, IsActive=true },
                new SubstituteCode{ Name = "Brandon Gregory", SchoolId = 0, IsActive=true },
                new SubstituteCode{ Name = "Brittany Signorelli", SchoolId = 0, IsActive=true },
                new SubstituteCode{ Name = "Isabel X", SchoolId = 0, IsActive=true },
                new SubstituteCode{ Name = "Dama Aleman", SchoolId = 0, IsActive=true },
                new SubstituteCode{ Name = "Stephanie Greene", SchoolId = 0, IsActive=true },
                new SubstituteCode{ Name = "Sara Lee", SchoolId = 0, IsActive=true },
                new SubstituteCode{ Name = "Ruth Kane", SchoolId = 0, IsActive=true },
                new SubstituteCode{ Name = "Jenny Parr", SchoolId = 0, IsActive=true },
                new SubstituteCode{ Name = "Fernando X", SchoolId = 0, IsActive=true }
            };

            conn.Execute(
                "INSERT OR IGNORE INTO SubstituteCode" +
                " (Name, SchoolId, IsActive) VALUES (@Name, SchoolId, @IsActive);",
                substituteCodes,
                transaction: tx);
        }
        private static void SeedPositionRateData(SqliteConnection conn, SqliteTransaction tx)
        {
            var positionRates = new List<PositionRate>()
            {
                new PositionRate { HourlyRate = 19.48, IsActive = true }, //Administrative
                new PositionRate { HourlyRate = 17.11, IsActive = true  }, //SSA
                new PositionRate { HourlyRate = 17.54, IsActive = true  }, //Para
                new PositionRate { HourlyRate = 18.89, IsActive = true  } //Parasped
            };

            conn.Execute(
                "INSERT OR IGNORE INTO PositionRate" +
                " (HourlyRate, IsActive) VALUES (@HourlyRate, @IsActive);",
                positionRates,
                transaction: tx);
        }
        private static void SeedPositionData(SqliteConnection conn, SqliteTransaction tx)
        {
            var positionData = new List<Position>()
            {
                new Position { Name = "Administrative Assistant 1", PositionRateId = 0, IsActive = true},
                new Position { Name = "Student Supervison Aide", PositionRateId = 1, IsActive = true},
                new Position { Name = "Paraeducator", PositionRateId = 2, IsActive = true},
                new Position { Name = "Paraeducator-Special Education", PositionRateId = 3, IsActive = true},

            };
            conn.Execute(
                "INSERT OR IGNORE INTO Position" +
                " (Name, PositionRateId, IsActive) VALUES (@Name, @PositionRateId, @IsActive);",
                positionData,
                transaction: tx);
        }
        #endregion
    }
}
