using Chatbot.Services;

namespace Chatbot
{
    public partial class Form1 : Form
    {
        private readonly ChatServisi _chatServisi;
        public Form1()
        {
            InitializeComponent();

            _chatServisi = new ChatServisi();

            cmbModel.Items.AddRange(new object[]
            {
                "qwen2.5:3b", "gemma3:4b", "llama3.2:3b"
            });
            cmbModel.SelectedIndex = 0;

            _chatServisi.ModelSec(cmbModel.SelectedItem.ToString()!);

            txtSistemTalimat.Text = "Sen yardımcı, anlaşılır ve Türkçe konuşan bir yapay zeka asistanısın.";

            lblDurum.Text = "Hazır";

        }

        private async void btnGonder_Click(object? sender, EventArgs e)
        {
            string mesaj = txtMesaj.Text.Trim();

            if (string.IsNullOrWhiteSpace(mesaj))
            {
                MessageBox.Show("Lütfen bir mesaj yazın.");
                return;
            }

            btnGonder.Enabled = false;
            txtMesaj.Enabled = false;

            lblDurum.Text = "Yanıt hazırlıyor...";

            SohbeteYaz("Sen: " + mesaj + Environment.NewLine + Environment.NewLine);

            txtMesaj.Clear();

            try
            {
                _chatServisi.SistemTalimatiniAyarla(txtSistemTalimat.Text);

                string yanit = await _chatServisi.MesajGonderAsync(mesaj);

                SohbeteYaz("Sen: " + yanit + Environment.NewLine + Environment.NewLine);

                lblDurum.Text = "Yanıt alındı.";
            }
            catch (HttpRequestException)
            {
                lblDurum.Text = "Bağlantı hatası.";

                MessageBox.Show("Qwen servisine bağlanılamadı.\n" + "Qwen'in çalıştığını kontrol edin.", "Bağlantı Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                lblDurum.Text = "Hata oluştı.";

                MessageBox.Show(ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnGonder.Enabled = true;
                txtMesaj.Enabled = true;
                txtMesaj.Focus();
            }
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            _chatServisi.Dispose();
            base.OnFormClosed(e);
        }

        private void btnKaydet_Click(object? sender, EventArgs e)
        {
            using (SaveFileDialog kaydetPenceresi = new SaveFileDialog())
            {
                kaydetPenceresi.Filter = "JSON Dosyası (*.json)|*.json";

                kaydetPenceresi.FileName = "sohbet.json";
                
                if(kaydetPenceresi.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        _chatServisi.GecmisiKaydet(kaydetPenceresi.FileName);
                        MessageBox.Show("Sohbet geçmişi kaydedildi.");
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Kayıt hatası: " + ex.Message);
                    }
                }
            }
        }

        private void btnYukle_Click(object? sender, EventArgs e)
        {
            using (OpenFileDialog acPenceresi = new OpenFileDialog())
            {
                acPenceresi.Filter = "JSON Dosyası (*.json)|*.json";

                if(acPenceresi.ShowDialog()== DialogResult.OK)
                {
                    try
                    {
                        _chatServisi.GecmisiYukle(acPenceresi.FileName);

                        SohbetiEkranaYaz();

                        MessageBox.Show("Sohbet geçmişi yüklendi.");
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Yükleme hatası: " + ex.Message);
                    }
                }
            }
        }

        private void btnTemizle_Click(object? sender, EventArgs e)
        {
            DialogResult sonuc = MessageBox.Show("Sohbet geçmişini temizlemek istiyor musunuz?", "Geçmişi temizle", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if(sonuc == DialogResult.Yes)
            {
                _chatServisi.GecmisiTemizle();

                rtbSohbet.Clear();

                lblDurum.Text = "Sohbet geçmişi temizlendi.";
            }
        }

        private void cmbModel_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (cmbModel.SelectedItem == null) return;

            string model = cmbModel.SelectedItem.ToString();

            _chatServisi.ModelSec(model);

            lblDurum.Text = "Model seçildi: " + model;
        }

        private void SohbetiEkranaYaz()
        {
            rtbSohbet.Clear();

            foreach (var mesaj in _chatServisi.KonusmaGecmisi)
            {
                string gonderen = mesaj.Rol == "user" ? "Sen" : "Bot";

                SohbeteYaz(gonderen + ": " + mesaj.Icerik + Environment.NewLine + Environment.NewLine);
            }
        }

        private void SohbeteYaz(string mesaj)
        {
            rtbSohbet.AppendText(mesaj);

            // İmleci metnin sonuna taşı
            rtbSohbet.SelectionStart = rtbSohbet.TextLength;

            // Otomatik aşağı kaydır
            rtbSohbet.ScrollToCaret();
        }
    }
}
