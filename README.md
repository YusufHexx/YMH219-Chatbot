# YMH219 - Chatbot

## Proje Hakkında

Bu proje, Nesne Tabanlı Programlama dersi kapsamında C# ve Windows Forms kullanılarak geliştirdiğim, Ollama üzerinden yerel büyük dil modelleriyle (LLM) iletişim kuran bir sohbet uygulamasıdır.

Uygulama sayesinde kullanıcı, yerel olarak çalışan bir yapay zekâ modeliyle sohbet edebilir. Konuşma geçmişi korunur ve dosyadan geri yüklenrek modelin önceki mesajları dikkate alması sağlanabilir.

## Kullanılan Teknolojiler

- **Programlama Dili:** C#
- **Platform:** .NET 10.0
- **Arayüz:** Windows Forms
- **Yapay Zekâ:** Ollama
- **HTTP İletişimi:** HttpClient
- **JSON İşlemleri:** System.Text.Json
- **Asenkron Programlama:** async / await

### Kullanılabilecek Modeller

- Qwen2.5:3b
- Gemma3:4b
- Llama3.2:3b

## Proje Yapısı

```text
ChatbotApp
│
└── Chatbot
    ├── Models
    │   └── ChatMesaji.cs
    │
    ├── Services
    │   └── ChatServisi.cs
    │
    ├── Form1.cs
    ├── Form1.Designer.cs
    └── Program.cs
```

## Özellikler

### Temel Özellikler

- Kullanıcıdan mesaj alma ve yapay zekâdan yanıt gösterme.
- Konuşma geçmişini bellekte tutma.
- Önceki mesajları modele göndererek bağlamı koruma.
- Ollama REST API üzerinden iletişim kurma.
- Asenkron mesaj gönderme.
- Bağlantı ve işlem hatalarını kullanıcıya bildirme.

### Ek Özellikler

- Farklı yapay zekâ modelleri arasında seçim yapabilme.
- Yapay zekâya sistem talimatı ve rol verebilme.
- Sohbet geçmişini JSON dosyasına kaydetme.
- Kaydedilmiş sohbet geçmişini yükleme.
- Sohbet geçmişini temizleme.
- Kullanıcı ve bot mesajlarını farklı renklerde balonlar içerisinde gösterme.
- Yeni mesajlarda otomatik aşağı kaydırma.

## Kurulum ve Çalıştırma

### 1. Ollama Kurulumu

Ollama'nın resmî internet sitesinden Windows sürümünü indirin:

https://ollama.com/download

Kurulum tamamlandıktan sonra PowerShell üzerinden aşağıdaki komutla kontrol edin:

```powershell
ollama --version
```

### 2. Yapay Zekâ Modelini İndirme

Örnek olarak Qwen2.5:3b modelini indirmek için:

```powershell
ollama pull qwen2.5:3b
```

Diğer modelleri kullanmak için:

```powershell
ollama pull gemma3:4b
ollama pull llama3.2:3b
```

### 3. Projeyi Açma

1. Projeyi GitHub üzerinden indirin veya klonlayın.
2. `ChatbotApp.sln` çözüm dosyasını Visual Studio ile açın.
3. .NET 10.0 SDK'nın yüklü olduğundan emin olun.
4. Ollama'nın çalıştığını kontrol edin.
5. Projeyi derleyin ve F5 ile çalıştırın.

## API Bağlantısı

Uygulama, Ollama'nın yerel API adresini kullanmaktadır:

```text
http://localhost:11434/
```

Sohbet istekleri `api/chat` uç noktasına HTTP POST yöntemiyle gönderilir.

Konuşma geçmişi JSON formatında API'ye iletilir.

## Ekran Görüntüleri

### Ana Ekran

![Chatbot Ana Ekran](screenshots/ana-ekran.png)

### Sohbet Ekranı

![Chatbot Sohbet](screenshots/model-yazi.png)

### Model Seçimi

![Chatbot Modeller](screenshots/modeller.png)

### Geçmiş Kaydetme

![Chatbot Dosyaya Kaydet](screenshots/gecmis-kaydet.png)

### Geçmiş Yükleme

![Chatbot Geçmiş Yükleme](screenshots/gecmis-yukle.png)



## Bilinen Sınırlamalar ve Geliştirme Notları

- Uygulamanın çalışması için Ollama servisinin açık olması gerekir.
- Seçilen yapay zekâ modelinin bilgisayarda önceden indirilmiş olması gerekir.
- Yanıt süresi kullanılan modele ve bilgisayar donanımına bağlıdır.
- Konuşma geçmişi uygulama açıkken bellekte tutulur. Kalıcı saklama için JSON dosyasına kaydedilmesi gerekir.
- Çok uzun konuşmalarda modele gönderilen mesaj sayısı arttıkça kaynak kullanımı artabilir.

## Öğrenci Bilgileri

- **Öğrenci Adı Soyadı:** Yusuf Tilli
- **Öğrenci Numarası:** 260541301
- **Ders:** Nesne Tabanlı Programlama (YMH219)