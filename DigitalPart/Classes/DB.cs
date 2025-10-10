using System.Data.SQLite;
using System.IO;
using System.Windows;

namespace DigitalPart.Classes
{
    public class DB
    {
        private static string dbFile = "Produkte.db";

        public static void CreateDatabase()
        {
            if (!File.Exists(dbFile))
            {
                SQLiteConnection.CreateFile(dbFile);
            }

            using (var connection = new SQLiteConnection($"Data Source={dbFile};Version=3;"))
            {
                connection.Open();

                string createTableQuery = @"
                    CREATE TABLE IF NOT EXISTS Produkte (
                        ID INTEGER PRIMARY KEY AUTOINCREMENT,
                        Bezeichnung TEXT NOT NULL,
                        Bauform TEXT,
                        Bauart TEXT,
                        EK_Preis REAL,
                        VK_Preis REAL,
                        Lieferant TEXT,
                        Lieferzeit TEXT,
                        Lagerort TEXT,
                        Notizen TEXT
                    );";

                using (var command = new SQLiteCommand(createTableQuery, connection))
                {
                    command.ExecuteNonQuery();
                }

                string createTableQuery2 = @"
                    CREATE TABLE IF NOT EXISTS Lieferanten (
                        ID INTEGER PRIMARY KEY AUTOINCREMENT,
                        Name  TEXT NOT NULL,
                        Kontakt  TEXT,
                        Telefon  TEXT,
                        Email  TEXT,
                        Webseite  TEXT
                    );";

                using (var command2 = new SQLiteCommand(createTableQuery2, connection))
                {
                    command2.ExecuteNonQuery();
                }
            }


        }

        public static void ResetDatabase()
        {
            // Falls Datei existiert → löschen
            if (File.Exists(dbFile))
            {
                File.Delete(dbFile);
            }

            // Neue Datei erstellen
            SQLiteConnection.CreateFile(dbFile);

            using (var connection = new SQLiteConnection($"Data Source={dbFile};Version=3;"))
            {
                connection.Open();

                string createTableQuery = @"
            CREATE TABLE Produkte (
                ID INTEGER PRIMARY KEY AUTOINCREMENT,
                Bezeichnung TEXT NOT NULL,
                Bauform TEXT,
                Bauart TEXT,
                EK_Preis REAL,
                VK_Preis REAL,
                Lieferant TEXT,
                Lieferzeit TEXT,
                Lagerort TEXT,
                Notizen TEXT
            );";

                using (var command = new SQLiteCommand(createTableQuery, connection))
                {
                    command.ExecuteNonQuery();
                }

                string createTableQuery2 = @"
                    CREATE TABLE IF NOT EXISTS Lieferanten (
                        ID INTEGER PRIMARY KEY AUTOINCREMENT,
                        Name  TEXT NOT NULL,
                        Kontakt  TEXT,
                        Telefon  TEXT,
                        Email  TEXT,
                        Webseite  TEXT
                    );";

                using (var command2 = new SQLiteCommand(createTableQuery2, connection))
                {
                    command2.ExecuteNonQuery();
                }
            }
            MessageBox.Show("Die Datenbank wurde zurückgesetzt.", "Info", MessageBoxButton.OK, MessageBoxImage.Information);
        }



    }
}
