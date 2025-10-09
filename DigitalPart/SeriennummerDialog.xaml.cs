using DigitalPart.Classes;
using System;
using System.Net.Http;
using System.Threading.Tasks;
using System.Windows;

namespace DigitalPart
{
    /// <summary>
    /// Interaktionslogik für SeriennummerDialog.xaml
    /// </summary>
    public partial class SeriennummerDialog : Window
    {
        public string Seriennummer { get; private set; }

        public SeriennummerDialog()
        {
            InitializeComponent();
        }

        private async void OK_Click(object sender, RoutedEventArgs e)
        {
            Seriennummer = txtSeriennummer.Text.Trim();

            if (string.IsNullOrWhiteSpace(Seriennummer))
            {
                MessageBox.Show("Bitte geben Sie eine Seriennummer ein.", "Hinweis", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            string validierung = await IstSeriennummerOnlineGueltig(Seriennummer);

            if (validierung == "Ohne Lizenz")
            {
                MessageBox.Show("Die Seriennummer ist ungültig.", "Hinweis", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            } else
            {
                REGISTRY.WRITE_SN(validierung);

                // Sicherer Zugriff auf das ViewModel
                if (DataContext is MainViewModel vm)
                {
                    vm.SERIENNUMMER = validierung;
                }


            }

            DialogResult = true;
            Close();
        }

        private void Abbrechen_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }

        public async Task<string> IstSeriennummerOnlineGueltig(string seriennummer)
        {
            using (var client = new HttpClient())
            {
                string url = $"https://zwpc.de/_API/Check_SN.php?sn={Uri.EscapeDataString(seriennummer)}";

                try
                {
                    var response = await client.GetAsync(url);
                    response.EnsureSuccessStatusCode(); // wirft Ausnahme bei HTTP-Fehlern
                    string result = await response.Content.ReadAsStringAsync();
                    return result.Trim();
                }
                catch (Exception ex)
                {
                    // Optional: Logging oder detaillierte Fehlermeldung
                    MessageBox.Show($"Fehler bei der Onlineprüfung: {ex.Message}", "Fehler", MessageBoxButton.OK, MessageBoxImage.Error);
                    return "Ohne Lizenz";
                }
            }
        }


    }
}
