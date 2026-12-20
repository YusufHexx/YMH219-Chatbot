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
            lblDurum.Text = "Hazır";

        }

        private async void btnGonder_Click(object? sender, EventArgs e)
        {
            string mesaj = txtMesaj.Text.Trim();

            if(string.IsNullOrWhiteSpace(mesaj))
            {
                MessageBox.Show("Lütfen bir mesaj yazın.");
                return;
            }

            btnGonder.Enabled = false;
            txtMesaj.Enabled = false;

            lblDurum.Text = "Bot yanıt hazırlıyor...";

            rtbSohbet.AppendText("Sen: " + mesaj + Environment.NewLine + Environment.NewLine);

            txtMesaj.Clear();

            try
            {
                string botYaniti = await _chatServisi.MesajGonderAsync(mesaj);

                rtbSohbet.AppendText("Bot: " + botYaniti + Environment.NewLine + Environment.NewLine);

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
    }
}
