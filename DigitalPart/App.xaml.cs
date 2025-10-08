using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using System.Windows;

namespace DigitalPart
{
    /// <summary>
    /// Interaktionslogik für "App.xaml"
    /// </summary>
    public partial class App : Application
    {
        private async void Window_Loaded(object sender, RoutedEventArgs e)
        {
            string seriennummer = File.ReadAllText("seriennummer.txt").Trim();

            bool gueltig = await IstSeriennummerOnlineGueltig(seriennummer);
            if (!gueltig)
            {
                MessageBox.Show("Ungültige Seriennummer. Das Programm wird beendet.", "Lizenzfehler", MessageBoxButton.OK, MessageBoxImage.Error);
                Application.Current.Shutdown();
            }
        }

        private async Task<bool> IstSeriennummerOnlineGueltig(string seriennummer)
        {
            var eingabeFenster = new SeriennummerDialog();
            bool akzeptiert = eingabeFenster.ShowDialog() == true;

            if (!akzeptiert)
            {
                Application.Current.Shutdown();
            }


            using (var client = new HttpClient())
            {
                string url = $"https://zwpc.de/_API/Check_SN?sn={seriennummer}";
                try
                {
                    var response = await client.GetAsync(url);
                    string result = await response.Content.ReadAsStringAsync();
                    return result.Trim().ToLower() == "valid";
                }
                catch
                {
                    return false;
                }
            }
        }



    }
}
