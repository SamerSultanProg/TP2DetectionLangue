using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using System.Windows;
using TP2Remise.AppConfig;
using TP2Remise.Helpers;
using TP2Remise.Services;

namespace TP2Remise.ViewModels
{
    public class MainViewModel : BaseViewModel
    {
        private string _inputText = "";
        public string InputText
        {
            get => _inputText;
            set { _inputText = value; OnPropertyChanged(); DetectCommand.RaiseCanExecuteChanged(); }
        }

        public ObservableCollection<DetectionItemVM> Detections { get; } = new();
        private DetectionItemVM? _selectedDetection;
        public DetectionItemVM? SelectedDetection
        {
            get => _selectedDetection;
            set { _selectedDetection = value; OnPropertyChanged(); }
        }

        public RelayCommand DetectCommand { get; }
        public RelayCommand OpenConfigCommand { get; }
        public RelayCommand OpenStatusCommand { get; }

        private Dictionary<string, string> _langMap = new();
        private AppSettings _settings;

        public MainViewModel()
        {
            _settings = ConfigService.Load();

            DetectCommand = new RelayCommand(async _ => await DetectAsync(), _ => !string.IsNullOrWhiteSpace(InputText));
            OpenConfigCommand = new RelayCommand(_ => OpenConfig());
            OpenStatusCommand = new RelayCommand(_ => OpenStatus());

            _ = EnsureLangMapAsync();
        }

        private async Task EnsureLangMapAsync()
        {
            if (string.IsNullOrWhiteSpace(_settings.ApiKey)) return;
            try
            {
                var svc = new DetectLanguageService(_settings.ApiKey);
                _langMap = await svc.GetLanguagesMapAsync();
            }
            catch
            {
            }
        }

        private async Task DetectAsync()
        {
            if (string.IsNullOrWhiteSpace(_settings.ApiKey))
            {
                MessageBox.Show("Veuillez configurer le jeton de l'API dans la configuration avant de faire une requête.",
                                "Erreur", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            try
            {
                var svc = new DetectLanguageService(_settings.ApiKey);
                var res = await svc.DetectAsync(InputText);

                if (_langMap.Count == 0) _langMap = await svc.GetLanguagesMapAsync();

                Detections.Clear();
                foreach (var d in res)
                {
                    _langMap.TryGetValue(d.language, out var longName);
                    Detections.Add(new DetectionItemVM
                    {
                        Code = d.language,
                        LanguageName = string.IsNullOrWhiteSpace(longName) ? d.language.ToUpper() : longName.ToUpper(),
                        Confidence = d.confidence,
                        IsReliable = d.isReliable
                    });
                }
                if (Detections.Count > 0) SelectedDetection = Detections[0];
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Erreur", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void OpenConfig()
        {
            var wnd = new Views.ConfigWindow(_settings);
            if (wnd.ShowDialog() == true)
            {
                _settings = ConfigService.Load();
                _ = EnsureLangMapAsync();
            }
        }

        private void OpenStatus()
        {
            if (string.IsNullOrWhiteSpace(_settings.ApiKey))
            {
                MessageBox.Show("Jeton non valide", "Erreur", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            var wnd = new Views.TokenStatusWindow(_settings.ApiKey);
            wnd.ShowDialog();
        }
    }
}
