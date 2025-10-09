using DigitalPart.Classes;
using System;
using System.Data;
using System.Data.SQLite;
using System.Diagnostics;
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


        private void TabControl_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (ProdukteTab.IsSelected && !produkteGeladen)
            {
                LoadProdukte();
                produkteGeladen = true;
            }
        }


        private void LoadProdukte()
        {
            if (!System.IO.File.Exists(dbFile)) return;

            using (var connection = new SQLiteConnection($"Data Source={dbFile};Version=3;"))
            {
                connection.Open();
                string query = "SELECT * FROM Produkte";

                using (var command = new SQLiteCommand(query, connection))
                using (var adapter = new SQLiteDataAdapter(command))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    ProdukteGrid.ItemsSource = dt.DefaultView;
                }
            }
        }

        private void BtnSpeichern_Click(object sender, RoutedEventArgs e)
        {
            string dbPath = "Produkte.db";
            string bauform = ((ComboBoxItem)cmbBauform.SelectedItem).Content.ToString();


            using (var connection = new SQLiteConnection($"Data Source={dbPath};Version=3;"))
            {
                connection.Open();

                string insertQuery = @"
            INSERT INTO Produkte 
            (Bezeichnung, Bauform, Bauart, Kategorie, EK_Preis, VK_Preis, Lieferant, Lieferzeit, Lagerort, Notizen)
            VALUES 
            (@Bezeichnung, @Bauform, @Bauart, @Kategorie, @EK_Preis, @VK_Preis, @Lieferant, @Lieferzeit, @Lagerort, @Notizen);";

                using (var command = new SQLiteCommand(insertQuery, connection))
                {
                    command.Parameters.AddWithValue("@Bezeichnung", txtBezeichnung.Text);
                    command.Parameters.AddWithValue("@Bauform", bauform);
                    command.Parameters.AddWithValue("@Bauart", txtBauart.Text);
                    command.Parameters.AddWithValue("@Kategorie", txtKategorie.Text);
                    command.Parameters.AddWithValue("@EK_Preis", Convert.ToDouble(txtEKPreis.Text));
                    command.Parameters.AddWithValue("@VK_Preis", Convert.ToDouble(txtVKPreis.Text));
                    command.Parameters.AddWithValue("@Lieferant", txtLieferant.Text);
                    command.Parameters.AddWithValue("@Lieferzeit", txtLieferzeit.Text);
                    command.Parameters.AddWithValue("@Lagerort", txtLagerort.Text);
                    command.Parameters.AddWithValue("@Notizen", txtNotizen.Text);
                    command.ExecuteNonQuery();
                }
            }

            MessageBox.Show("Produkt erfolgreich gespeichert.");
            ClearForm();
        }

        private void ClearForm()
        {
            txtBezeichnung.Text = "";
            cmbBauform.SelectedIndex = -1;
            txtBauart.Text = "";
            txtKategorie.Text = "";
            txtEKPreis.Text = "";
            txtVKPreis.Text = "";
            txtLieferant.Text = "";
            txtLieferzeit.Text = "";
            txtLagerort.Text = "";
            txtNotizen.Text = "";
        }

        private void ProdukteGrid_MouseRightButtonDown(object sender, MouseButtonEventArgs e)
        {
            var row = ItemsControl.ContainerFromElement(ProdukteGrid, e.OriginalSource as DependencyObject) as DataGridRow;
            if (row != null)
            {
                row.IsSelected = true;
            }
        }


        private void MenuItem_Loeschen_Click(object sender, RoutedEventArgs e)
        {
            if (ProdukteGrid.SelectedItem is DataRowView row)
            {
                string bezeichnung = row["ID"].ToString(); // oder ID, falls vorhanden

                var result = MessageBox.Show($"Möchtest du '{bezeichnung}' wirklich löschen?", "Löschen bestätigen", MessageBoxButton.YesNo);
                if (result == MessageBoxResult.Yes)
                {
                    using (var connection = new SQLiteConnection($"Data Source=Produkte.db;Version=3;"))
                    {
                        connection.Open();
                        string deleteQuery = "DELETE FROM Produkte WHERE ID = @Id";

                        using (var command = new SQLiteCommand(deleteQuery, connection))
                        {
                            command.Parameters.AddWithValue("@Id", bezeichnung);
                            command.ExecuteNonQuery();
                        }
                    }

                    LoadProdukte(); // Tabelle neu laden
                }
            }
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
    }
}
