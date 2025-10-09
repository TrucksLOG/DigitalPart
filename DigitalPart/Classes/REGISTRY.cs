using Microsoft.Win32;
using Serilog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace DigitalPart.Classes
{
    public class REGISTRY
    {
        private RegistryKey baseRegistryKey = Registry.CurrentUser;
        public RegistryKey BaseRegistryKey
        {
            get { return baseRegistryKey; }
            set { baseRegistryKey = value; }
        }

        [SecurityCritical]
        public static void WRITE_REG(string SECTION, string VALUE, string WERT)
        {
            try
            {
                RegistryKey SoftwareKey = Registry.CurrentUser.OpenSubKey("Software", true);

                if (SoftwareKey != null)
                {
                    RegistryKey AppNameKey = SoftwareKey.CreateSubKey("DigitalPart");
                    var AppVersionKey = AppNameKey.CreateSubKey(SECTION);
                    if (WERT != null) AppVersionKey.SetValue(VALUE, WERT);
                }

            }
            catch (Exception ex)
            {
                Log.Error("Error in @WRITE_REG: " + ex.Message + ex.StackTrace);
            }
        }


        [SecurityCritical]
        public static string READ_DATA(string SECTION, string VALUE)
        {
            try
            {
                string keyPath = @"HKEY_CURRENT_USER\Software\DigitalPart\" + SECTION;
                object testValue = Registry.GetValue(keyPath, VALUE, null);

                return testValue?.ToString();
            }
            catch (Exception ex)
            {
                Log.Error("Error in REGISTRY.READ_DATA(): " + ex.Message + ex.StackTrace);
                return null;
            }
        }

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
