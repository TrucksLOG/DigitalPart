using System.Data;
using System.Data.SQLite;
using System.IO;
using System.Windows.Shapes;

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
                        Kategorie TEXT,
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
            }
        }




    }
}
