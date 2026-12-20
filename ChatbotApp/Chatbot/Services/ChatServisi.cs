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
        private string _modelAdi = "qwen2.5:3b";
        private string _sistemTalimat = "Sen yardımcı, anlaşılır ve Türkçe konuşan bir yapay zeka asistanısın.";
        public IReadOnlyList<ChatMesaji> KonusmaGecmisi => _konusmaGecmisi.AsReadOnly();
        public string ModelAdi => _modelAdi;

        public ChatServisi()
        {
            _httpIstemcisi = new HttpClient
            {
                BaseAddress = new Uri("http://localhost:11434/"),
                Timeout = TimeSpan.FromMinutes(5)
            };

            _konusmaGecmisi = new List<ChatMesaji>();
        }

        public void ModelSec(string modelAdi)
        {
            if (string.IsNullOrWhiteSpace(modelAdi)) throw new ArgumentException("Model adı boş olamaz.");

            _modelAdi = modelAdi;
        }

        public void SistemTalimatiniAyarla(string talimat)
        {
            _sistemTalimat = talimat;
        }

        public async Task<string> MesajGonderAsync(string mesaj)
        {
            if (string.IsNullOrWhiteSpace(mesaj)) throw new ArgumentException("Mesaj boş olamaz.");

            var kullaniciMesaji = new ChatMesaji("user", mesaj);

            _konusmaGecmisi.Add(kullaniciMesaji);

            try
            {
                var gonderilecekMesajlar  = new List <ChatMesaji>();

                if (string.IsNullOrWhiteSpace(_sistemTalimat)) gonderilecekMesajlar.Add(new ChatMesaji("system", _sistemTalimat));

                gonderilecekMesajlar.AddRange(_konusmaGecmisi);

                var istekGovdesi = new { model = _modelAdi, messages = gonderilecekMesajlar, stream = false };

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

        public void GecmisiTemizle()
        {
            _konusmaGecmisi.Clear();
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
