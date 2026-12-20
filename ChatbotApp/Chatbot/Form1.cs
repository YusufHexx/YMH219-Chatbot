using Chatbot.Services;
using System.Drawing;
using System.Windows.Forms;
using System.Linq;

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

            flpSohbet.SizeChanged += (s, e) =>
            {
                SohbetBalonlariniYenidenHizala();
            };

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

            lblDurum.Text = "● Yanıt hazırlanıyor...";

            MesajBalonuEkle("Sen", mesaj);

            txtMesaj.Clear();

            try
            {
                _chatServisi.SistemTalimatiniAyarla(txtSistemTalimat.Text);

                string yanit = await _chatServisi.MesajGonderAsync(mesaj);

                MesajBalonuEkle("Bot", yanit);

                lblDurum.Text = "● Hazır";
            }
            catch (HttpRequestException)
            {
                lblDurum.Text = "Bağlantı hatası.";

                MessageBox.Show("Ollama servisine bağlanılamadı.\n" + "Ollama'nın çalıştığını kontrol edin.", "Bağlantı Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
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

                if (kaydetPenceresi.ShowDialog() == DialogResult.OK)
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

                if (acPenceresi.ShowDialog() == DialogResult.OK)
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

            if (sonuc == DialogResult.Yes)
            {
                _chatServisi.GecmisiTemizle();

                flpSohbet.Controls.Clear();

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
            flpSohbet.Controls.Clear();

            foreach (var mesaj in _chatServisi.KonusmaGecmisi)
            {
                string gonderen = mesaj.Rol == "user" ? "Sen" : "Bot";

                MesajBalonuEkle(gonderen,mesaj.Icerik);
            }
            if (flpSohbet.Controls.Count > 0)
                flpSohbet.ScrollControlIntoView(flpSohbet.Controls[flpSohbet.Controls.Count - 1]);
            
        }

        private void MesajBalonuEkle(string gonderen, string mesaj)
        {
            bool kullaniciMesaji = gonderen == "Sen";

            Panel satirPaneli = new Panel();

            satirPaneli.Width = flpSohbet.ClientSize.Width - 25;
            satirPaneli.Height = 100;
            satirPaneli.Margin = new Padding(0, 5, 0, 5);
            satirPaneli.BackColor = Color.Transparent;

            Panel balonPaneli = new Panel();

            balonPaneli.BackColor = kullaniciMesaji ? Color.FromArgb(219, 234, 254) : Color.FromArgb(226, 232, 240);
            balonPaneli.Padding = new Padding(12, 8, 12, 8);

            Label lblGonderen = new Label();

            lblGonderen.AutoSize = true;
            lblGonderen.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);

            lblGonderen.ForeColor = kullaniciMesaji ? Color.FromArgb(37, 99, 235) : Color.FromArgb(71, 85, 105);

            lblGonderen.Text = gonderen;

            Label lblMesaj = new Label();

            lblMesaj.AutoSize = false;
            lblMesaj.Font = new Font("Segoe UI", 10F);

            lblMesaj.ForeColor = Color.FromArgb(30, 41, 59);

            int maksimumGenislik = Math.Max(150, (int)(satirPaneli.Width * 0.72));

            int metinGenisligi = maksimumGenislik - 24;

            Size metinBoyutu = TextRenderer.MeasureText(mesaj, lblMesaj.Font, new Size(metinGenisligi, int.MaxValue), TextFormatFlags.WordBreak | TextFormatFlags.TextBoxControl);

            lblMesaj.Text = mesaj;
            lblMesaj.Location = new Point(12, 30);
            lblMesaj.Size = new Size(metinGenisligi, metinBoyutu.Height + 5);

            balonPaneli.Width = maksimumGenislik;
            balonPaneli.Height = lblMesaj.Height + 42;

            lblGonderen.Location = new Point(12, 8);

            balonPaneli.Controls.Add(lblGonderen);
            balonPaneli.Controls.Add(lblMesaj);

            if (kullaniciMesaji)
            {
                balonPaneli.Location = new Point(satirPaneli.Width - balonPaneli.Width - 5, 0);
            }
            else
            {
                balonPaneli.Location = new Point(5, 0);
            }

            satirPaneli.Height = balonPaneli.Height + 5;

            satirPaneli.Controls.Add(balonPaneli);

            flpSohbet.Controls.Add(satirPaneli);

            flpSohbet.ScrollControlIntoView(satirPaneli);
        }

        private void SohbetBalonlariniYenidenHizala()
        {
            foreach (Control kontrol in flpSohbet.Controls)
            {
                if (kontrol is not Panel satirPaneli) continue;

                satirPaneli.Width = flpSohbet.ClientSize.Width - 25;

                if (satirPaneli.Controls.Count == 0) continue;

                Panel balon = (Panel)satirPaneli.Controls[0];

                Label gonderen = balon.Controls.OfType<Label>().First();

                if (gonderen.Text == "Sen")
                {
                    balon.Left = satirPaneli.Width - balon.Width - 5;
                }
                else
                {
                    balon.Left = 5;
                }
            }

        }
    }
}
