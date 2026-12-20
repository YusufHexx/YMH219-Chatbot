
namespace Chatbot
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            pnlBaslik = new Panel();
            lblBaslik = new Label();
            lblAltBaslik = new Label();
            lblDurum = new Label();

            pnlAyarlar = new Panel();
            lblModel = new Label();
            cmbModel = new ComboBox();
            lblSistem = new Label();
            txtSistemTalimat = new TextBox();

            rtbSohbet = new RichTextBox();

            pnlMesaj = new Panel();
            txtMesaj = new TextBox();
            btnGonder = new Button();

            btnKaydet = new Button();
            btnYukle = new Button();
            btnTemizle = new Button();

            pnlBaslik.SuspendLayout();
            pnlAyarlar.SuspendLayout();
            pnlMesaj.SuspendLayout();
            SuspendLayout();

            // 
            // pnlBaslik
            // 
            pnlBaslik.BackColor = Color.FromArgb(30, 41, 59);
            pnlBaslik.Dock = DockStyle.Top;
            pnlBaslik.Size = new Size(984, 75);
            pnlBaslik.Controls.Add(lblBaslik);
            pnlBaslik.Controls.Add(lblAltBaslik);
            pnlBaslik.Controls.Add(lblDurum);

            // 
            // lblBaslik
            // 
            lblBaslik.AutoSize = true;
            lblBaslik.Font = new Font("Segoe UI", 17F, FontStyle.Bold);
            lblBaslik.ForeColor = Color.White;
            lblBaslik.Location = new Point(22, 8);
            lblBaslik.Text = "Chatbot AI";

            // 
            // lblAltBaslik
            // 
            lblAltBaslik.AutoSize = true;
            lblAltBaslik.Font = new Font("Segoe UI", 9F);
            lblAltBaslik.ForeColor = Color.FromArgb(203, 213, 225);
            lblAltBaslik.Location = new Point(25, 43);
            lblAltBaslik.Text = "Yerel yapay zekâ sohbet uygulaması";

            // 
            // lblDurum
            // 
            lblDurum.AutoSize = true;
            lblDurum.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblDurum.ForeColor = Color.FromArgb(74, 222, 128);
            lblDurum.Location = new Point(835, 29);
            lblDurum.Text = "● Hazır";

            // 
            // pnlAyarlar
            // 
            pnlAyarlar.BackColor = Color.White;
            pnlAyarlar.BorderStyle = BorderStyle.FixedSingle;
            pnlAyarlar.Location = new Point(20, 92);
            pnlAyarlar.Size = new Size(944, 120);
            pnlAyarlar.Anchor =
                AnchorStyles.Top |
                AnchorStyles.Left |
                AnchorStyles.Right;

            pnlAyarlar.Controls.Add(lblModel);
            pnlAyarlar.Controls.Add(cmbModel);
            pnlAyarlar.Controls.Add(lblSistem);
            pnlAyarlar.Controls.Add(txtSistemTalimat);

            // 
            // lblModel
            // 
            lblModel.AutoSize = true;
            lblModel.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblModel.ForeColor = Color.FromArgb(51, 65, 85);
            lblModel.Location = new Point(18, 16);
            lblModel.Text = "Model seçimi";

            // 
            // cmbModel
            // 
            cmbModel.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbModel.Font = new Font("Segoe UI", 10F);
            cmbModel.FormattingEnabled = true;
            cmbModel.Location = new Point(18, 42);
            cmbModel.Size = new Size(250, 25);
            cmbModel.SelectedIndexChanged += cmbModel_SelectedIndexChanged;

            // 
            // lblSistem
            // 
            lblSistem.AutoSize = true;
            lblSistem.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblSistem.ForeColor = Color.FromArgb(51, 65, 85);
            lblSistem.Location = new Point(300, 16);
            lblSistem.Text = "Sistem talimatı";

            // 
            // txtSistemTalimat
            // 
            txtSistemTalimat.Font = new Font("Segoe UI", 10F);
            txtSistemTalimat.Multiline = true;
            txtSistemTalimat.ScrollBars = ScrollBars.Vertical;
            txtSistemTalimat.Location = new Point(300, 42);
            txtSistemTalimat.Size = new Size(620, 60);
            txtSistemTalimat.Anchor =
                AnchorStyles.Top |
                AnchorStyles.Left |
                AnchorStyles.Right;

            // 
            // rtbSohbet
            // 
            rtbSohbet.BackColor = Color.FromArgb(248, 250, 252);
            rtbSohbet.BorderStyle = BorderStyle.FixedSingle;
            rtbSohbet.Font = new Font("Segoe UI", 11F);
            rtbSohbet.ForeColor = Color.FromArgb(30, 41, 59);
            rtbSohbet.Location = new Point(20, 230);
            rtbSohbet.Size = new Size(944, 395);
            rtbSohbet.Anchor =
                AnchorStyles.Top |
                AnchorStyles.Bottom |
                AnchorStyles.Left |
                AnchorStyles.Right;

            rtbSohbet.ReadOnly = true;
            rtbSohbet.DetectUrls = false;
            rtbSohbet.HideSelection = false;
            rtbSohbet.TabStop = false;

            // 
            // pnlMesaj
            // 
            pnlMesaj.BackColor = Color.White;
            pnlMesaj.BorderStyle = BorderStyle.FixedSingle;
            pnlMesaj.Location = new Point(20, 640);
            pnlMesaj.Size = new Size(944, 55);
            pnlMesaj.Anchor =
                AnchorStyles.Bottom |
                AnchorStyles.Left |
                AnchorStyles.Right;

            pnlMesaj.Controls.Add(txtMesaj);
            pnlMesaj.Controls.Add(btnGonder);

            // 
            // txtMesaj
            // 
            txtMesaj.Font = new Font("Segoe UI", 11F);
            txtMesaj.BorderStyle = BorderStyle.FixedSingle;
            txtMesaj.Location = new Point(12, 13);
            txtMesaj.Size = new Size(790, 27);
            txtMesaj.Anchor =
                AnchorStyles.Top |
                AnchorStyles.Left |
                AnchorStyles.Right;

            // 
            // btnGonder
            // 
            btnGonder.BackColor = Color.FromArgb(37, 99, 235);
            btnGonder.FlatStyle = FlatStyle.Flat;
            btnGonder.FlatAppearance.BorderSize = 0;
            btnGonder.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnGonder.ForeColor = Color.White;
            btnGonder.Location = new Point(815, 9);
            btnGonder.Size = new Size(115, 35);
            btnGonder.Text = "Gönder";
            btnGonder.UseVisualStyleBackColor = false;
            btnGonder.Anchor =
                AnchorStyles.Top |
                AnchorStyles.Right;
            btnGonder.Click += btnGonder_Click;

            // 
            // btnKaydet
            // 
            btnKaydet.BackColor = Color.FromArgb(37, 99, 235);
            btnKaydet.FlatStyle = FlatStyle.Flat;
            btnKaydet.FlatAppearance.BorderSize = 0;
            btnKaydet.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnKaydet.ForeColor = Color.White;
            btnKaydet.Location = new Point(20, 715);
            btnKaydet.Size = new Size(145, 32);
            btnKaydet.Text = "Geçmişi Kaydet";
            btnKaydet.UseVisualStyleBackColor = false;
            btnKaydet.Anchor =
                AnchorStyles.Bottom |
                AnchorStyles.Left;
            btnKaydet.Click += btnKaydet_Click;

            // 
            // btnYukle
            // 
            btnYukle.BackColor = Color.FromArgb(71, 85, 105);
            btnYukle.FlatStyle = FlatStyle.Flat;
            btnYukle.FlatAppearance.BorderSize = 0;
            btnYukle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnYukle.ForeColor = Color.White;
            btnYukle.Location = new Point(180, 715);
            btnYukle.Size = new Size(145, 32);
            btnYukle.Text = "Geçmişi Yükle";
            btnYukle.UseVisualStyleBackColor = false;
            btnYukle.Anchor =
                AnchorStyles.Bottom |
                AnchorStyles.Left;
            btnYukle.Click += btnYukle_Click;

            // 
            // btnTemizle
            // 
            btnTemizle.BackColor = Color.FromArgb(220, 38, 38);
            btnTemizle.FlatStyle = FlatStyle.Flat;
            btnTemizle.FlatAppearance.BorderSize = 0;
            btnTemizle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnTemizle.ForeColor = Color.White;
            btnTemizle.Location = new Point(819, 715);
            btnTemizle.Size = new Size(145, 32);
            btnTemizle.Text = "Geçmişi Temizle";
            btnTemizle.UseVisualStyleBackColor = false;
            btnTemizle.Anchor =
                AnchorStyles.Bottom |
                AnchorStyles.Right;
            btnTemizle.Click += btnTemizle_Click;

            // 
            // Form1
            // 
            AcceptButton = btnGonder;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(241, 245, 249);
            ClientSize = new Size(984, 770);
            MinimumSize = new Size(850, 650);
            Font = new Font("Segoe UI", 9F);
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Chatbot AI";

            Controls.Add(pnlBaslik);
            Controls.Add(pnlAyarlar);
            Controls.Add(rtbSohbet);
            Controls.Add(pnlMesaj);
            Controls.Add(btnKaydet);
            Controls.Add(btnYukle);
            Controls.Add(btnTemizle);

            pnlBaslik.ResumeLayout(false);
            pnlBaslik.PerformLayout();
            pnlAyarlar.ResumeLayout(false);
            pnlAyarlar.PerformLayout();
            pnlMesaj.ResumeLayout(false);
            pnlMesaj.PerformLayout();

            ResumeLayout(false);
        }

        #endregion

        private Panel pnlBaslik;
        private Label lblBaslik;
        private Label lblAltBaslik;
        private Label lblDurum;

        private Panel pnlAyarlar;
        private Label lblModel;
        private ComboBox cmbModel;
        private Label lblSistem;
        private TextBox txtSistemTalimat;

        private RichTextBox rtbSohbet;

        private Panel pnlMesaj;
        private TextBox txtMesaj;
        private Button btnGonder;

        private Button btnKaydet;
        private Button btnYukle;
        private Button btnTemizle;
    }
}
