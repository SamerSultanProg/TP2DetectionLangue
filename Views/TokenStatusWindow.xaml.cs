using System.Windows;
using TP2Remise.Services;

namespace TP2Remise.Views
{
    public partial class TokenStatusWindow : Window
    {
        private readonly string _apiKey;
        public TokenStatusWindow(string apiKey)
        {
            InitializeComponent();
            _apiKey = apiKey;
        }

        private async void Window_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                var svc = new DetectLanguageService(_apiKey);
                var data = await svc.GetStatusAsync();
                if (data == null)
                    throw new System.Exception("invalid");

                DataContext = new
                {
                    Date = $"Date : {data.date}",
                    RequetesAuj = $"Requêtes aujourd'hui : {data.requests_today}",
                    OctetsAuj = $"Octets aujourd'hui : {data.bytes_today}",
                    Plan = $"Plan : {data.plan}",
                    Expiration = $"Expiration du plan : {data.plan_expires}",
                    LimiteReq = $"Limite requêtes quotidienne : {data.daily_requests_limit}",
                    LimiteOctets = $"Limite octets quotidienne : {data.daily_bytes_limit}",
                    Statut = $"Statut : {data.status?.ToUpper()}"
                };
            }
            catch
            {
                MessageBox.Show("Jeton non valide", "Erreur", MessageBoxButton.OK, MessageBoxImage.Error);
                Close();
            }
        }
    }
}
