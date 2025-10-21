using System.IO;
using Newtonsoft.Json;
using System;

namespace TP2Remise.AppConfig
{
    public class AppSettings
    {
        public string ApiKey { get; set; } = "";
        public string UiLanguage { get; set; } = "FRANÇAIS";
    }

    public static class ConfigService
    {
        private static readonly string Folder =
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "TP2Remise");
        private static readonly string FilePath = Path.Combine(Folder, "config.json");

        public static AppSettings Load()
        {
            if (!Directory.Exists(Folder)) Directory.CreateDirectory(Folder);
            if (!File.Exists(FilePath)) return new AppSettings();
            var json = File.ReadAllText(FilePath);
            return JsonConvert.DeserializeObject<AppSettings>(json) ?? new AppSettings();
        }

        public static void Save(AppSettings settings)
        {
            if (!Directory.Exists(Folder)) Directory.CreateDirectory(Folder);
            File.WriteAllText(FilePath, JsonConvert.SerializeObject(settings, Formatting.Indented));
        }
    }
}
