using DigitalPart.Classes;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SQLite;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Security.Policy;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;


namespace DigitalPart
{
    /// <summary>
    /// Interaktionslogik für MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private static string dbFile = "Produkte.db";

        private bool produkteGeladen = false;
        public static string Seriennummer { get; set; }

        public MainWindow()
        {
            InitializeComponent();
            DB.CreateDatabase();

            // Seriennummer aus Registry lesen
            string seriennummer = REGISTRY.READ_SN();

            // ViewModel erstellen und setzen
            var viewModel = new MainViewModel
            {
                SERIENNUMMER = seriennummer
            };
      
            this.DataContext = viewModel;

            // Sichtbarkeit des Buttons anpassen
            if (seriennummer != "Ohne Lizenz")
            {
                EnterLicense.Content = "Lizenz aktualisieren";
            } else
            {
                EnterLicense.Content = "Seriennummer eingeben";
            }

          

        }

        public class Produkt
        {
            public int ID { get; set; }
            public string Bezeichnung { get; set; }
            public string Bauform { get; set; }
            public string Bauart { get; set; }
            public decimal EK_Preis { get; set; }
            public decimal VK_Preis { get; set; }
            public string Lieferant { get; set; }
            public string Lieferzeit { get; set; }
            public string Lagerort { get; set; }
            public string Notizen { get; set; }
        }


        private List<Produkt> LoadProdukte(string suchtext = null, string bauart = null)
        {
            var result = new List<Produkt>();

            if (!System.IO.File.Exists(dbFile)) return result;

            using (var connection = new SQLiteConnection($"Data Source={dbFile};Version=3;"))
            {
                connection.Open();

                string query = "SELECT * FROM Produkte WHERE 1=1";
                if (!string.IsNullOrWhiteSpace(suchtext))
                    query += " AND LOWER(Bezeichnung) LIKE @suchtext";
                if (!string.IsNullOrWhiteSpace(bauart) && bauart != "Alle")
                    query += " AND LOWER(Bauart) = @bauart";

                using (var command = new SQLiteCommand(query, connection))
                {
                    if (!string.IsNullOrWhiteSpace(suchtext))
                        command.Parameters.AddWithValue("@suchtext", $"%{suchtext.ToLower()}%");
                    if (!string.IsNullOrWhiteSpace(bauart) && bauart != "Alle")
                        command.Parameters.AddWithValue("@bauart", bauart.ToLower());

       
                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            result.Add(new Produkt
                            {
                                ID = Convert.ToInt32(reader["ID"]),
                                Bezeichnung = reader["Bezeichnung"].ToString(),
                                Bauform = reader["Bauform"].ToString(),
                                Bauart = reader["Bauart"].ToString(),
                                EK_Preis = Convert.ToDecimal(reader["EK_Preis"]),
                                VK_Preis = Convert.ToDecimal(reader["VK_Preis"]),
                                Lieferant = reader["Lieferant"].ToString(),
                                Lieferzeit = reader["Lieferzeit"].ToString(),
                                Lagerort = reader["Lagerort"].ToString(),
                                Notizen = reader["Notizen"].ToString()
                            });
                        }
                    }
                }
            }

            return result;
        }


        private void BtnSpeichern_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string dbPath = "Produkte.db";
                string bauform = ((ComboBoxItem)cmbBauform.SelectedItem).Content.ToString();
                string bauart = ((ComboBoxItem)cmbBauart.SelectedItem).Content.ToString();
                string lieferzeit = ((ComboBoxItem)cmbLieferzeit.SelectedItem).Content.ToString();

                int lieferantenId = (int)LieferantenBox.SelectedValue;


                using (var connection = new SQLiteConnection($"Data Source={dbPath};Version=3;"))
                {
                    connection.Open();

                    string insertQuery = @"
                    INSERT INTO Produkte 
                    (Bezeichnung, Bauform, Bauart, EK_Preis, VK_Preis, Lieferant, Lieferzeit, Lagerort, Notizen)
                    VALUES 
                    (@Bezeichnung, @Bauform, @Bauart, @EK_Preis, @VK_Preis, @Lieferant, @Lieferzeit, @Lagerort, @Notizen);";

                    using (var command = new SQLiteCommand(insertQuery, connection))
                    {
                        command.Parameters.AddWithValue("@Bezeichnung", txtBezeichnung.Text);
                        command.Parameters.AddWithValue("@Bauform", bauform);
                        command.Parameters.AddWithValue("@Bauart", bauart);
                        command.Parameters.AddWithValue("@EK_Preis", Convert.ToDouble(txtEKPreis.Text));
                        command.Parameters.AddWithValue("@VK_Preis", Convert.ToDouble(txtVKPreis.Text));
                        command.Parameters.AddWithValue("@Lieferant", lieferantenId);
                        command.Parameters.AddWithValue("@Lieferzeit", lieferzeit);
                        command.Parameters.AddWithValue("@Lagerort", txtLagerort.Text);
                        command.Parameters.AddWithValue("@Notizen", txtNotizen.Text);
                        command.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Produkt erfolgreich gespeichert.");
                ClearForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Fehler beim Speichern: {ex.Message}");
            }
        }

        private void ClearForm()
        {
            txtBezeichnung.Text = "";
            cmbBauform.SelectedIndex = -1;
            cmbBauart.SelectedIndex = -1;
            txtEKPreis.Text = "";
            txtVKPreis.Text = "";
            LieferantenBox.SelectedIndex = -1;
            cmbLieferzeit.SelectedIndex = -1;
            txtLagerort.Text = "";
            txtNotizen.Text = "";
        }


        public async Task<string> IstSeriennummerOnlineGueltig(string seriennummer)
        {
            using (var client = new HttpClient())
            {
                string url = $"https://zwpc.de/_API/Check_SN.php?sn={seriennummer}";
                try
                {
                    var response = await client.GetAsync(url);
                    string result = await response.Content.ReadAsStringAsync();
                    return result.Trim();
                }
                catch
                {
                    return "Ohne Lizenz";
                }
            }
        }

        private void EnterLicense_Click(object sender, RoutedEventArgs e)
        {
            SeriennummerDialog sn = new SeriennummerDialog();
            sn.ShowDialog();
        }

        private void GetLicense_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string url = "https://buymeacoffee.com/reparaturq";

                Process.Start(new ProcessStartInfo
                {
                    FileName = url,
                    UseShellExecute = true // wichtig für Standardbrowser
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Fehler beim Öffnen der Webseite: {ex.Message}", "Fehler", MessageBoxButton.OK, MessageBoxImage.Error);
            }

        }
        private void TopMostCheckBox_Checked(object sender, RoutedEventArgs e)
        {
            this.Topmost = true;
        }

        private void TopMostCheckBox_Unchecked(object sender, RoutedEventArgs e)
        {
            this.Topmost = false;
        }

        private void AddKondensatorVorlage(object sender, RoutedEventArgs e)
        {
            txtBezeichnung.Text = "10.000µF 63V Elektrolytkondensator";
            cmbBauform.SelectedIndex = 0; // Zylindrisch
            cmbBauart.SelectedIndex = 0; // Elektrolytkondensator
            txtEKPreis.Text = "0.50";
            txtVKPreis.Text = "1.50";
            LieferantenBox.SelectedIndex = 1;
            cmbLieferzeit.SelectedIndex = 1; // 3-5 Tage
            txtLagerort.Text = "Regal A1";
            txtNotizen.Text = "Standardkondensator für Netzteile";
        }

        private void AddWiderstandVorlage(object sender, RoutedEventArgs e)
        {
           txtBezeichnung.Text = "1kΩ 0.25W Widerstand";
            cmbBauform.SelectedIndex = 1; // Axial
            cmbBauart.SelectedIndex = 1; // Widerstand
            txtEKPreis.Text = "0.02";
            txtVKPreis.Text = "0.10";
            LieferantenBox.SelectedIndex = 1;
            cmbLieferzeit.SelectedIndex = 2; // Sofort lieferbar
            txtLagerort.Text = "Regal B2";
            txtNotizen.Text = "Standardwiderstand für Prototypen";
        }

        private void AddSMDWiderstandVorlage(object sender, RoutedEventArgs e)
        {
            txtBezeichnung.Text = "10kΩ 0.1W SMD Widerstand 0805";
            cmbBauform.SelectedIndex = 46; // SMD
            cmbBauart.SelectedIndex = 1; // Widerstand
            txtEKPreis.Text = "0.03";
            txtVKPreis.Text = "0.12";
            LieferantenBox.SelectedIndex = 1;
            cmbLieferzeit.SelectedIndex = 2; // Sofort lieferbar
            txtLagerort.Text = "Regal C3";
            txtNotizen.Text = "SMD Widerstand für Platinen";
        }

        private void AddSMDKondensatorVorlage(object sender, RoutedEventArgs e)
        {
            txtBezeichnung.Text = "100nF 50V SMD Keramikkondensator 0603";
            cmbBauform.SelectedIndex = 45; // SMD 0603
            cmbBauart.SelectedIndex = 2; // Keramikkondensator
            txtEKPreis.Text = "0.01";
            txtVKPreis.Text = "0.05";
            LieferantenBox.SelectedIndex = 1;
            cmbLieferzeit.SelectedIndex = 2; // Sofort lieferbar
            txtLagerort.Text = "Regal D4";
            txtNotizen.Text = "SMD Kondensator für Hochfrequenzanwendungen";
        }

        private void ResetDatabase(object sender, RoutedEventArgs e)
        {
            DB.ResetDatabase();
        }

        private void TabControl_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (ProdukteTab.IsSelected)
            {
                ProdukteGrid.ItemsSource = LoadProdukte();
            }

            if(NewBauteilTab.IsSelected)
            {
                LieferantenBox.ItemsSource = LoadLieferanten();
            }

        }

        private void LoeschenButton_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && int.TryParse(btn.Tag?.ToString(), out int id))
            {
                var result = MessageBox.Show($"Möchtest du das Produkt mit ID {id} wirklich löschen?", "Löschen bestätigen", MessageBoxButton.YesNo);
                if (result == MessageBoxResult.Yes)
                {
                    using var connection = new SQLiteConnection("Data Source=Produkte.db;Version=3;");
                    connection.Open();

                    string deleteQuery = "DELETE FROM Produkte WHERE ID = @Id";
                    using var command = new SQLiteCommand(deleteQuery, connection);
                    command.Parameters.AddWithValue("@Id", id);
                    int rowsAffected = command.ExecuteNonQuery();

                    if (rowsAffected > 0)
                    {
                        LoadProdukte(); // Aktualisiert die Anzeige
                    }
                    else
                    {
                        MessageBox.Show("Löschen fehlgeschlagen. Prüfe die ID.");
                    }
                }
            } else
            {
                MessageBox.Show("Fehler: Konnte die Produkt-ID nicht ermitteln.", "Fehler", MessageBoxButton.OK, MessageBoxImage.Error);
            }

        }

        private void SuchTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            string suchbegriff = SuchTextBox.Text.ToLower();
            ProdukteGrid.ItemsSource = LoadProdukte(suchbegriff);
        }

        public class Lieferant
        {
            public int ID { get; set; }
            public string Name { get; set; }
            public string Kontakt { get; set; }
            public string Telefon { get; set; }
            public string Email { get; set; }
            public string Webseite { get; set; }
        }


        private List<Lieferant> LoadLieferanten()
        {
            var result = new List<Lieferant>();

            string dbPath = "Produkte.db";

            if (!File.Exists(dbPath)) return result;

            using (var connection = new SQLiteConnection($"Data Source={dbPath};Version=3;"))
            {
                connection.Open();
                string query = "SELECT * FROM Lieferanten";

                using (var command = new SQLiteCommand(query, connection))
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        result.Add(new Lieferant
                        {
                            ID = Convert.ToInt32(reader["ID"]),
                            Name = reader["Name"].ToString(),
                            Kontakt = reader["Kontakt"].ToString(),
                            Telefon = reader["Telefon"].ToString(),
                            Email = reader["Email"].ToString(),
                            Webseite = reader["Webseite"].ToString()
                        });
                    }
                }
            }

            return result;
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            LieferantenGrid.ItemsSource = LoadLieferanten();

            ProdukteGrid.ItemsSource = LoadProdukte();
        }

        private void SpeichernButton_Click(object sender, RoutedEventArgs e)
        {
            string name = NameBox.Text.Trim();
            string kontakt = KontaktBox.Text.Trim();
            string telefon = TelefonBox.Text.Trim();
            string email = EmailBox.Text.Trim();
            string webseite = WebseiteBox.Text.Trim();

            if (string.IsNullOrWhiteSpace(name))
            {
                MessageBox.Show("Name ist erforderlich.");
                return;
            }

            using (var connection = new SQLiteConnection($"Data Source={dbFile};Version=3;"))
            {
                connection.Open();

                string query = @"INSERT INTO Lieferanten (Name, Kontakt, Telefon, Email, Webseite)
                         VALUES (@name, @kontakt, @telefon, @email, @webseite)";

                using (var command = new SQLiteCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@name", name);
                    command.Parameters.AddWithValue("@kontakt", kontakt);
                    command.Parameters.AddWithValue("@telefon", telefon);
                    command.Parameters.AddWithValue("@email", email);
                    command.Parameters.AddWithValue("@webseite", webseite);

                    command.ExecuteNonQuery();
                }
            }

            MessageBox.Show("Lieferant erfolgreich gespeichert.");
            ClearFormLieferanten();
            LieferantenGrid.ItemsSource = LoadLieferanten(); // Tabelle aktualisieren
        }

        private void ClearFormLieferanten()
        {
            NameBox.Text = "";
            KontaktBox.Text = "";
            TelefonBox.Text = "";
            EmailBox.Text = "";
            WebseiteBox.Text = "";
        }

        public class Lieferanten
        {
            public int ID { get; set; }
            public string Name { get; set; }
        }


        private List<Lieferant> LoadLieferantenCMB()
        {
            var result = new List<Lieferant>();

            if (!File.Exists(dbFile)) return result;

            using (var connection = new SQLiteConnection($"Data Source={dbFile};Version=3;"))
            {
                connection.Open();
                string query = "SELECT ID, Name FROM Lieferanten";

                using (var command = new SQLiteCommand(query, connection))
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        result.Add(new Lieferant
                        {
                            ID = Convert.ToInt32(reader["ID"]),
                            Name = reader["Name"].ToString()
                        });
                    }
                }
            }

            return result;
        }

    }
}
