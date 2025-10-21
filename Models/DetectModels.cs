namespace TP2Remise.Models
{
    public class Detection
    {
        public string language { get; set; } = "";
        public bool isReliable { get; set; }
        public double confidence { get; set; }
    }

    public class DetectData
    {
        public List<Detection> detections { get; set; } = new();
    }

    public class DetectResponse
    {
        public DetectData data { get; set; } = new();
    }

    public class DetectRequest
    {
        public string q { get; set; } = "";
    }
}
