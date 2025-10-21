namespace TP2Remise.Models
{
    public class StatusData
    {
        public string plan { get; set; } = "";
        public string status { get; set; } = "";
        public int daily_requests_limit { get; set; }
        public int daily_bytes_limit { get; set; }
        public int requests_today { get; set; }
        public int bytes_today { get; set; }
        public string date { get; set; } = "";
        public string plan_expires { get; set; } = "";
    }

    public class StatusResponse
    {
        public StatusData data { get; set; } = new();
    }
}
