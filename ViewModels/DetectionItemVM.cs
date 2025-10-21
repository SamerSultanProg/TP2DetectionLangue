namespace TP2Remise.ViewModels
{
    public class DetectionItemVM
    {
        public string Code { get; set; } = "";
        public string LanguageName { get; set; } = "";
        public double Confidence { get; set; }
        public bool IsReliable { get; set; }
    }
}
