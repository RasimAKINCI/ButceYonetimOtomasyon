using System;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json; // Kırmızı yanarsa ampulden "Install Newtonsoft.Json" de.

namespace ButceYonetimOtomasyon // BURAYI KENDİ PROJE ADINLA DEĞİŞTİR
{
    public class GeminiServis
    {
        // API Anahtarını buraya yapıştır
        private readonly string _apiKey = "BURAYA_API_KEY_GELECEK";
        private readonly string _endpointUrl = "https://generativelanguage.googleapis.com/v1beta/models/gemini-1.5-flash:generateContent";

        public async Task<string> CevapGetir(string kullaniciMesaji)
        {
            using (var httpClient = new HttpClient())
            {
                // Gemini'ye gidecek veri paketi
                var payload = new
                {
                    contents = new[]
                    {
                        new
                        {
                            parts = new[]
                            {
                                new { text = kullaniciMesaji }
                            }
                        }
                    }
                };

                var jsonPayload = JsonConvert.SerializeObject(payload);
                var content = new StringContent(jsonPayload, Encoding.UTF8, "application/json");

                try
                {
                    // İsteği gönderiyoruz
                    var response = await httpClient.PostAsync($"{_endpointUrl}?key={_apiKey}", content);

                    if (response.IsSuccessStatusCode)
                    {
                        // Gelen cevabı okuyoruz
                        var resultJson = await response.Content.ReadAsStringAsync();

                        // JSON içinden sadece metni ayıklamak için basit bir işlem (dynamic kullanarak)
                        dynamic veri = JsonConvert.DeserializeObject(resultJson);
                        string cevap = veri.candidates[0].content.parts[0].text;

                        return cevap;
                    }
                    else
                    {
                        return "Hata oluştu: " + response.ReasonPhrase;
                    }
                }
                catch (Exception ex)
                {
                    return "Bir sorun var: " + ex.Message;
                }
            }
        }
    }
}