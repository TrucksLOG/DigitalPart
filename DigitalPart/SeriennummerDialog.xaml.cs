using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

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

        private void OK_Click(object sender, RoutedEventArgs e)
        {
            Seriennummer = txtSeriennummer.Text.Trim();
            if (!IstSeriennummerOnlineGueltig(Seriennummer).Result == false)
            {
                MessageBox.Show("Bitte geben Sie eine Seriennummer ein.", "Hinweis", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            DialogResult = true;
            Close();
        }

        private void Abbrechen_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }


        public async Task<bool> IstSeriennummerOnlineGueltig(string seriennummer)
        {
            using (var client = new HttpClient())
            {
                string url = $"https://zwpc.de/api/check?sn={seriennummer}";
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
