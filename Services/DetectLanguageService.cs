using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using TP2Remise.Models;

namespace TP2Remise.Services
{
    public class DetectLanguageService
    {
        private const string BaseUrl = "https://ws.detectlanguage.com/0.2";
        private readonly string _apiKey;

        public DetectLanguageService(string apiKey) { _apiKey = apiKey; }

        private ApiClient NewClient()
        {
            var c = new ApiClient(BaseUrl);
            c.SetHttpRequestHeader("Authorization", $"Bearer {_apiKey}");
            return c;
        }

        public async Task<List<Detection>> DetectAsync(string text)
        {
            using var client = NewClient();
            var req = new DetectRequest { q = text };
            string json = JsonConvert.SerializeObject(req);

            string raw = await client.RequetePostAsync("/detect", json);
            Debug.WriteLine($"[DETECT RAW]\n{raw}");

            var root = JToken.Parse(raw);

            if (root.Type == JTokenType.Object && root["error"] != null)
                throw new Exception((string?)root["error"]?["message"] ?? "API error (/detect)");

            var result = new List<Detection>();

            if (root.Type == JTokenType.Object)
            {
                var detectionsToken = root["data"]?["detections"] ?? root["detections"];
                if (detectionsToken == null) return result;

                if (detectionsToken.Type == JTokenType.Array &&
                    detectionsToken.First != null &&
                    detectionsToken.First.Type == JTokenType.Array)
                {
                    result = detectionsToken.First!.ToObject<List<Detection>>() ?? new();
                }
                else
                {
                    result = detectionsToken.ToObject<List<Detection>>() ?? new();
                }
            }
            else if (root.Type == JTokenType.Array)
            {
                result = root.ToObject<List<Detection>>() ?? new();
            }

            return result;
        }

        public async Task<Dictionary<string, string>> GetLanguagesMapAsync()
        {
            using var client = NewClient();
            string raw = await client.RequeteGetAsync("/languages");
            Debug.WriteLine($"[LANG RAW]\n{raw}");

            var root = JToken.Parse(raw);
            if (root.Type == JTokenType.Object && root["error"] != null)
                throw new Exception((string?)root["error"]?["message"] ?? "API error (/languages)");

            var items = new List<LanguageItem>();

            if (root.Type == JTokenType.Object)
            {
                var token = root["data"]?["languages"] ?? root["languages"] ?? root["data"];
                if (token != null && token.Type == JTokenType.Array)
                    items = token.ToObject<List<LanguageItem>>() ?? new();
            }
            else if (root.Type == JTokenType.Array)
            {
                items = root.ToObject<List<LanguageItem>>() ?? new();
            }

            var dict = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            foreach (var it in items)
                if (!string.IsNullOrWhiteSpace(it.code) && !dict.ContainsKey(it.code))
                    dict[it.code] = it.name;

            return dict;
        }

        public async Task<StatusData?> GetStatusAsync()
        {
            using var client = NewClient();
            string raw = await client.RequeteGetAsync("/user/status");
            Debug.WriteLine($"[STATUS RAW]\n{raw}");

            var root = JToken.Parse(raw);
            if (root.Type == JTokenType.Object && root["error"] != null)
                throw new Exception((string?)root["error"]?["message"] ?? "API error (/user/status)");

            if (root.Type == JTokenType.Object)
            {
                var dataToken = root["data"] ?? root;
                return dataToken.ToObject<StatusData>();
            }

            return null;
        }
    }
}
