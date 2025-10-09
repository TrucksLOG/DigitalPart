using System.ComponentModel;

namespace DigitalPart
{
    public class MainViewModel : INotifyPropertyChanged
    {
        private string _seriennummer;
        public string SERIENNUMMER
        {
            get => _seriennummer;
            set
            {
                _seriennummer = value;
                OnPropertyChanged(nameof(SERIENNUMMER));
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged(string name) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));


    }
}
