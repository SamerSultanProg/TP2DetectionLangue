namespace TP2Remise.Models
{
    public class LanguageItem
    {
        public string code { get; set; } = "";
        public string name { get; set; } = "";
    }

    public class LanguagesData
    {
        public List<LanguageItem> languages { get; set; } = new();
    }

    public class LanguagesResponse
    {
        public LanguagesData data { get; set; } = new();
    }
}
