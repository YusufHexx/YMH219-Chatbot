using Chatbot.Models;
using System;
using System.Collections.Generic;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json.Serialization;

namespace Chatbot.Services
{
    public class ChatServisi : IDisposable
    {
        private readonly HttpClient _httpIstemcisi;
        private readonly List<ChatMesaji> _konusmaGecmisi;
        private readonly string _modelAdi = "qwen2.5:3b";

        public ChatServisi()
        {
            _httpIstemcisi = new HttpClient
            {
                BaseAddress = new Uri("http://localhost:11434/"),
                Timeout = TimeSpan.FromMinutes(5)
            };

            _konusmaGecmisi = new List<ChatMesaji>();
        }

        public async Task<string> MesajGonderAsync(string mesaj)
        {
            if (string.IsNullOrWhiteSpace(mesaj)) throw new ArgumentException("Mesaj boş olamaz.");

            var kullaniciMesaji = new ChatMesaji("user", mesaj);

            _konusmaGecmisi.Add(kullaniciMesaji);

            try
            {
                var istekGovdesi = new { model = _modelAdi, messages = _konusmaGecmisi, stream = false };

                var yanit = await _httpIstemcisi.PostAsJsonAsync("api/chat", istekGovdesi);

                yanit.EnsureSuccessStatusCode();

                var sonuc = await yanit.Content.ReadFromJsonAsync<OllamaYaniti>();

                string botMesaji = sonuc?.Mesaj?.Icerik ?? "";

                if (string.IsNullOrWhiteSpace(botMesaji)) throw new Exception("Bot boş yanıt döndürdü.");

                _konusmaGecmisi.Add(new ChatMesaji("assistant", botMesaji));

                return botMesaji;
            }
            catch
            {
                _konusmaGecmisi.Remove(kullaniciMesaji);
                throw;
            }
        }

        private class OllamaYaniti
        {
            [JsonPropertyName("message")]
            public ChatMesaji? Mesaj { get; set; }
        }

        public void Dispose()
        {
            _httpIstemcisi.Dispose();
        }
    }
}
