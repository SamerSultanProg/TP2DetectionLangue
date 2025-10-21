// Services/ApiClient.cs
using System;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace TP2Remise.Services
{
    public class ApiClient : IDisposable
    {
        private string _urlBaseApi;
        private HttpClient _httpClient;

        public ApiClient(string urlBaseApi)
        {
            if (urlBaseApi.EndsWith('/'))
                urlBaseApi = urlBaseApi.Substring(0, urlBaseApi.Length - 1);
            _urlBaseApi = urlBaseApi;

            _httpClient = new HttpClient();
            _httpClient.DefaultRequestHeaders.Accept.Clear();
            _httpClient.DefaultRequestHeaders.Accept.Add(
                new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue("application/json"));
        }

        public void SetHttpRequestHeader(string header, string val)
        {
            _httpClient.DefaultRequestHeaders.Remove(header);
            _httpClient.DefaultRequestHeaders.Add(header, val);
        }

        public async Task<string> RequeteGetAsync(string endpoint)
        {
            var resp = await _httpClient.GetAsync(_urlBaseApi + endpoint);
            var body = await resp.Content.ReadAsStringAsync();
            if (!resp.IsSuccessStatusCode)
                throw new HttpRequestException($"HTTP {(int)resp.StatusCode} {resp.ReasonPhrase}\n{body}");
            return body;
        }

        public async Task<string> RequetePostAsync(string endpoint, string json)
        {
            var donnees = new StringContent(json, Encoding.UTF8, "application/json");
            var resp = await _httpClient.PostAsync(_urlBaseApi + endpoint, donnees);
            var body = await resp.Content.ReadAsStringAsync();
            if (!resp.IsSuccessStatusCode)
                throw new HttpRequestException($"HTTP {(int)resp.StatusCode} {resp.ReasonPhrase}\n{body}");
            return body;
        }

        public void Dispose() => _httpClient.Dispose();
    }
}
