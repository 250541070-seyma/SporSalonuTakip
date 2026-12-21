using SporSalonuTakip.Core;
using System;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace SporSalonuTakip.Services
{
    public class GeminiAiAsistanServisi : IAiAsistanServisi
    {
        private static readonly HttpClient VarsayilanHttpClient = new()
        {
            Timeout = TimeSpan.FromSeconds(30)
        };

        private readonly HttpClient _httpClient;
        private readonly string? _apiKey;
        private readonly string _model;

        public GeminiAiAsistanServisi(
            string? apiKey = null,
            string? model = null,
            HttpClient? httpClient = null)
        {
            _httpClient = httpClient ?? VarsayilanHttpClient;
            _apiKey = string.IsNullOrWhiteSpace(apiKey)
                ? Environment.GetEnvironmentVariable("GEMINI_API_KEY")
                : apiKey;
            _model = string.IsNullOrWhiteSpace(model)
                ? Environment.GetEnvironmentVariable("GEMINI_MODEL") ?? "gemini-3.5-flash-lite"
                : model;
        }

        public bool YapilandirildiMi => !string.IsNullOrWhiteSpace(_apiKey);

        public Task<string> AntrenmanPlaniOnerAsync(Uye uye, string? ekNot = null)
        {
            ArgumentNullException.ThrowIfNull(uye);

            var prompt = new StringBuilder();
            prompt.AppendLine("Sen bir spor salonu asistanısın. Aşağıdaki üye bilgilerine göre Türkçe, net ve uygulanabilir 1 haftalık başlangıç/gelişim antrenman planı öner.");
            prompt.AppendLine($"Üye: {uye.AdSoyad}");
            prompt.AppendLine($"Boy: {uye.BoyCm} cm | Kilo: {uye.KiloKg} kg | VKİ: {uye.VucutKitleIndeksi}");
            prompt.AppendLine($"Hedef: {(string.IsNullOrWhiteSpace(uye.Hedef) ? "Genel fitness" : uye.Hedef)}");
            if (!string.IsNullOrWhiteSpace(ekNot))
                prompt.AppendLine($"Ek not: {ekNot}");
            prompt.AppendLine("Tıbbi teşhis koyma; gerekli durumlarda uzman görüşü hatırlatması ekle.");

            return PromptGonderAsync(prompt.ToString());
        }

        public Task<string> BeslenmeOnerisiGetirAsync(Uye uye, string? ekNot = null)
        {
            ArgumentNullException.ThrowIfNull(uye);

            var prompt = new StringBuilder();
            prompt.AppendLine("Sen bir spor salonu asistanısın. Aşağıdaki üye bilgilerine göre Türkçe, genel ve dengeli bir günlük örnek beslenme önerisi sun.");
            prompt.AppendLine($"Üye: {uye.AdSoyad}");
            prompt.AppendLine($"Boy: {uye.BoyCm} cm | Kilo: {uye.KiloKg} kg | VKİ: {uye.VucutKitleIndeksi}");
            prompt.AppendLine($"Hedef: {(string.IsNullOrWhiteSpace(uye.Hedef) ? "Genel fitness" : uye.Hedef)}");
            if (!string.IsNullOrWhiteSpace(ekNot))
                prompt.AppendLine($"Ek not: {ekNot}");
            prompt.AppendLine("Tıbbi/diyetetik tedavi iddiası olmadan genel bilgilendirme olarak yanıtla.");

            return PromptGonderAsync(prompt.ToString());
        }

        public Task<string> SerbestSoruSorAsync(string soru, string? uyeOzeti = null)
        {
            if (string.IsNullOrWhiteSpace(soru))
                return Task.FromResult("Lütfen bir soru yazın.");

            var prompt = new StringBuilder();
            prompt.AppendLine("Sen bir spor salonu yönetim ve fitness asistanısın. Kısa, düzenli ve Türkçe yanıt ver.");
            if (!string.IsNullOrWhiteSpace(uyeOzeti))
                prompt.AppendLine($"Seçili üye bağlamı: {uyeOzeti}");
            prompt.AppendLine($"Soru: {soru}");

            return PromptGonderAsync(prompt.ToString());
        }

        private async Task<string> PromptGonderAsync(string prompt)
        {
            if (!YapilandirildiMi)
            {
                return "Gemini API anahtarı tanımlı değil. Windows ortam değişkenlerine GEMINI_API_KEY ekleyip uygulamayı yeniden başlatın.";
            }

            try
            {
                var url = $"https://generativelanguage.googleapis.com/v1beta/models/{_model}:generateContent";
                var payload = new
                {
                    contents = new[]
                    {
                        new
                        {
                            parts = new[] { new { text = prompt } }
                        }
                    }
                };

                using var request = new HttpRequestMessage(HttpMethod.Post, url)
                {
                    Content = new StringContent(
                        JsonSerializer.Serialize(payload),
                        Encoding.UTF8,
                        "application/json")
                };
                request.Headers.Add("x-goog-api-key", _apiKey);

                using var response = await _httpClient.SendAsync(request).ConfigureAwait(false);
                var json = await response.Content.ReadAsStringAsync().ConfigureAwait(false);

                if (!response.IsSuccessStatusCode)
                {
                    return $"API hatası ({(int)response.StatusCode}): {json}";
                }

                using var doc = JsonDocument.Parse(json);
                var candidates = doc.RootElement.GetProperty("candidates");
                if (candidates.GetArrayLength() == 0)
                    return "Modelden yanıt metni dönmedi.";

                var text = candidates[0]
                    .GetProperty("content")
                    .GetProperty("parts")[0]
                    .GetProperty("text")
                    .GetString();

                return string.IsNullOrWhiteSpace(text) ? "Boş yanıt döndü." : text.Trim();
            }
            catch (TaskCanceledException)
            {
                return "İstek zaman aşımına uğradı. İnternet bağlantınızı kontrol edip tekrar deneyin.";
            }
            catch (HttpRequestException ex)
            {
                return $"Bağlantı hatası: {ex.Message}";
            }
            catch (Exception ex)
            {
                return $"Beklenmeyen hata: {ex.Message}";
            }
        }
    }
}
