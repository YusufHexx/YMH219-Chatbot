using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace Chatbot.Models
{
    public class ChatMesaji
    {
        [JsonPropertyName("role")]
        public string Rol {  get; set; }

        [JsonPropertyName("content")]
        public string Icerik { get; set; }

        public ChatMesaji()
        {

        }

        public ChatMesaji(string rol, string icerik)
        {
            Rol = rol;
            Icerik = icerik;
        }
    }
}
