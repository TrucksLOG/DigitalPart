using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace DigitalPart.Classes
{
    public class REGISTRY
    {
        public static string READ_SN()
        {
            string valueName = "SN";
            string defaultValue = "Ohne Lizenz";
            string subKeyPath = @"Software\DigitalPart";

            try
            {
                // Öffnet oder erstellt den Schlüssel unter HKEY_CURRENT_USER
                RegistryKey key = Registry.CurrentUser.CreateSubKey(subKeyPath);

                if (key != null)
                {
                    object regValue = key.GetValue(valueName);

                    if (regValue == null)
                    {
                        // Wert existiert nicht – lege ihn mit Standardwert an
                        key.SetValue(valueName, defaultValue);
                        regValue = defaultValue;
                    }

                    key.Close();
                    return regValue.ToString();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Fehler beim Zugriff auf die Registry: {ex.Message}");
            }

            return string.Empty;

        }

        public static void WRITE_SN(string validierung)
        {
            try
            {
                // Pfad unter HKEY_CURRENT_USER
                string registryPath = @"Software\DigitalPart";

                // Öffnet oder erstellt den Schlüssel
                RegistryKey key = Registry.CurrentUser.CreateSubKey(registryPath);

                if (key != null)
                {
                    // Speichert die Seriennummer als Schlüsselname und den Validierungswert als Wert
                    key.SetValue("SN", validierung);
                    key.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Fehler beim Schreiben in die Registry: {ex.Message}", "Fehler", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

    }
}
