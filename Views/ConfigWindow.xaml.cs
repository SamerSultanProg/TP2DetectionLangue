using System.Windows;
using TP2Remise.AppConfig;

namespace TP2Remise.Views
{
    public partial class ConfigWindow : Window
    {
        private readonly AppSettings _model;

        public ConfigWindow(AppSettings existing)
        {
            InitializeComponent();
            _model = new AppSettings
            {
                ApiKey = existing.ApiKey,
                UiLanguage = string.IsNullOrWhiteSpace(existing.UiLanguage) ? "FRANÇAIS" : existing.UiLanguage
            };
            DataContext = _model;
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            ConfigService.Save(_model);
            DialogResult = true;
            Close();
        }
    }
}
