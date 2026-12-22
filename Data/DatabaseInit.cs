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
        private SqliteConnection CreateConnection(string ConnectionString) => new SqliteConnection(ConnectionString);

        public void InitializeDatabase(string ConnectionString)
        {
            using var connection = CreateConnection(ConnectionString);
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
            try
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
                    FOREIGN KEY (SchoolId) REFERENCES School(SchoolId) ON DELETE NO ACTION            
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
                    FOREIGN KEY (SchoolId) REFERENCES School(SchoolId) ON DELETE NO ACTION
                );

            """, transaction: tx);
            }
            catch (Exception e) 
            {
                var message = e.Message;
            }
        }

        private static void SeedSchoolData(SqliteConnection conn, SqliteTransaction tx)
        {
            try
            {          
                var schools = new List<School>()
                {
                    new School { SchoolId = 1, SchoolType = "Elementary", Name = "Buena Vista", IsActive = true }
                };

                conn.Execute(
                    "INSERT OR IGNORE INTO School " +
                    "(SchoolId, SchoolType, Name, IsActive) VALUES (@SchoolId, @SchoolType, @Name, @IsActive);",
                    schools,
                    transaction: tx);
            }
            catch (Exception e)
            {
                var message = e.Message;
            }
        }
        private static void SeedSubstituteCodeData(SqliteConnection conn, SqliteTransaction tx)
        {
            try
            {
                var substituteCodes = new List<SubstituteCode>()
                {
                    new SubstituteCode{SubstituteCodeId = 1, Name = "Vacancy", SchoolId = 1, IsActive=true },
                    new SubstituteCode{SubstituteCodeId = 2, Name = "Melissa Gomez", SchoolId = 1, IsActive=true },
                    new SubstituteCode{SubstituteCodeId = 3, Name = "Monica Harnden", SchoolId = 1, IsActive=true },
                    new SubstituteCode{SubstituteCodeId = 4, Name = "Belinda Machado", SchoolId = 1, IsActive=true },
                    new SubstituteCode{SubstituteCodeId = 5, Name = "Vividiana Myuzka", SchoolId = 1, IsActive=true },
                    new SubstituteCode{SubstituteCodeId = 6, Name = "Brandon Gregory", SchoolId = 1, IsActive=true },
                    new SubstituteCode{SubstituteCodeId = 7, Name = "Brittany Signorelli", SchoolId = 1, IsActive=true },
                    new SubstituteCode{SubstituteCodeId = 8, Name = "Isabel X", SchoolId = 1, IsActive=true },
                    new SubstituteCode{SubstituteCodeId = 9, Name = "Dama Aleman", SchoolId = 1, IsActive=true },
                    new SubstituteCode{SubstituteCodeId = 10, Name = "Stephanie Greene", SchoolId = 1, IsActive=true },
                    new SubstituteCode{SubstituteCodeId = 11, Name = "Sara Lee", SchoolId = 1, IsActive=true },
                    new SubstituteCode{SubstituteCodeId = 12, Name = "Ruth Kane", SchoolId = 1, IsActive=true },
                    new SubstituteCode{SubstituteCodeId = 13, Name = "Jenny Parr", SchoolId = 1, IsActive=true },
                    new SubstituteCode{SubstituteCodeId = 14, Name = "Fernando X", SchoolId = 1, IsActive=true }
                };

                conn.Execute(
                    "INSERT OR IGNORE INTO SubstituteCode" +
                    " (SubstituteCodeId, Name, SchoolId, IsActive) VALUES (@SubstituteCodeId, @Name, @SchoolId, @IsActive);",
                    substituteCodes,
                    transaction: tx);
            }
            catch (Exception e)
            {
                var message = e.Message;
            }
        }
        private static void SeedPositionRateData(SqliteConnection conn, SqliteTransaction tx)
        {
            try 
            { 
                var positionRates = new List<PositionRate>()
                {
                    new PositionRate { PositionRateId = 1, HourlyRate = 19.48, IsActive = true }, //Administrative
                    new PositionRate { PositionRateId = 2,  HourlyRate = 17.11, IsActive = true  }, //SSA
                    new PositionRate { PositionRateId = 3, HourlyRate = 17.54, IsActive = true  }, //Para
                    new PositionRate { PositionRateId = 4, HourlyRate = 18.89, IsActive = true  } //Parasped
                };

                conn.Execute(
                    "INSERT OR IGNORE INTO PositionRate" +
                    " (PositionRateId, HourlyRate, IsActive) VALUES (@PositionRateId, @HourlyRate, @IsActive);",
                    positionRates,
                    transaction: tx);
                }
            catch (Exception e)
            {
                var message = e.Message;
            }
        }
        private static void SeedPositionData(SqliteConnection conn, SqliteTransaction tx)
        {
            try 
            { 
                var positionData = new List<Position>()
                {
                    new Position { PositionId = 1, Name = "Administrative Assistant 1", PositionRateId = 1, IsActive = true},
                    new Position { PositionId = 2, Name = "Student Supervison Aide", PositionRateId = 2, IsActive = true},
                    new Position { PositionId = 3, Name = "Paraeducator", PositionRateId = 3, IsActive = true},
                    new Position { PositionId = 4, Name = "Paraeducator-Special Education", PositionRateId = 4, IsActive = true},

                };
                conn.Execute(
                    "INSERT OR IGNORE INTO Position" +
                    " (PositionId, Name, PositionRateId, IsActive) VALUES (@PositionId, @Name, @PositionRateId, @IsActive);",
                    positionData,
                    transaction: tx);
            }
            catch (Exception e)
            {
                var message = e.Message;
            }
        }
        #endregion
    }
}
