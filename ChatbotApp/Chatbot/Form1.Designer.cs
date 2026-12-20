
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
            flpSohbet = new FlowLayoutPanel();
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
            pnlBaslik.Controls.Add(lblBaslik);
            pnlBaslik.Controls.Add(lblAltBaslik);
            pnlBaslik.Controls.Add(lblDurum);
            pnlBaslik.Dock = DockStyle.Top;
            pnlBaslik.Location = new Point(0, 0);
            pnlBaslik.Name = "pnlBaslik";
            pnlBaslik.Size = new Size(984, 75);
            pnlBaslik.TabIndex = 0;
            // 
            // lblBaslik
            // 
            lblBaslik.AutoSize = true;
            lblBaslik.Font = new Font("Segoe UI", 17F, FontStyle.Bold);
            lblBaslik.ForeColor = Color.White;
            lblBaslik.Location = new Point(22, 8);
            lblBaslik.Name = "lblBaslik";
            lblBaslik.Size = new Size(129, 31);
            lblBaslik.TabIndex = 0;
            lblBaslik.Text = "Chatbot AI";
            // 
            // lblAltBaslik
            // 
            lblAltBaslik.AutoSize = true;
            lblAltBaslik.Font = new Font("Segoe UI", 9F);
            lblAltBaslik.ForeColor = Color.FromArgb(203, 213, 225);
            lblAltBaslik.Location = new Point(25, 43);
            lblAltBaslik.Name = "lblAltBaslik";
            lblAltBaslik.Size = new Size(195, 15);
            lblAltBaslik.TabIndex = 1;
            lblAltBaslik.Text = "Yerel yapay zekâ sohbet uygulaması";
            // 
            // lblDurum
            // 
            lblDurum.AutoSize = true;
            lblDurum.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblDurum.ForeColor = Color.FromArgb(74, 222, 128);
            lblDurum.Location = new Point(835, 29);
            lblDurum.Name = "lblDurum";
            lblDurum.Size = new Size(46, 15);
            lblDurum.TabIndex = 2;
            lblDurum.Text = "● Hazır";
            // 
            // pnlAyarlar
            // 
            pnlAyarlar.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlAyarlar.BackColor = Color.White;
            pnlAyarlar.BorderStyle = BorderStyle.FixedSingle;
            pnlAyarlar.Controls.Add(lblModel);
            pnlAyarlar.Controls.Add(cmbModel);
            pnlAyarlar.Controls.Add(lblSistem);
            pnlAyarlar.Controls.Add(txtSistemTalimat);
            pnlAyarlar.Location = new Point(20, 92);
            pnlAyarlar.Name = "pnlAyarlar";
            pnlAyarlar.Size = new Size(944, 120);
            pnlAyarlar.TabIndex = 1;
            // 
            // lblModel
            // 
            lblModel.AutoSize = true;
            lblModel.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblModel.ForeColor = Color.FromArgb(51, 65, 85);
            lblModel.Location = new Point(18, 16);
            lblModel.Name = "lblModel";
            lblModel.Size = new Size(98, 19);
            lblModel.TabIndex = 0;
            lblModel.Text = "Model seçimi";
            // 
            // cmbModel
            // 
            cmbModel.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbModel.Font = new Font("Segoe UI", 10F);
            cmbModel.FormattingEnabled = true;
            cmbModel.Location = new Point(18, 42);
            cmbModel.Name = "cmbModel";
            cmbModel.Size = new Size(250, 25);
            cmbModel.TabIndex = 1;
            cmbModel.SelectedIndexChanged += cmbModel_SelectedIndexChanged;
            // 
            // lblSistem
            // 
            lblSistem.AutoSize = true;
            lblSistem.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblSistem.ForeColor = Color.FromArgb(51, 65, 85);
            lblSistem.Location = new Point(300, 16);
            lblSistem.Name = "lblSistem";
            lblSistem.Size = new Size(108, 19);
            lblSistem.TabIndex = 2;
            lblSistem.Text = "Sistem talimatı";
            // 
            // txtSistemTalimat
            // 
            txtSistemTalimat.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtSistemTalimat.Font = new Font("Segoe UI", 10F);
            txtSistemTalimat.Location = new Point(300, 42);
            txtSistemTalimat.Multiline = true;
            txtSistemTalimat.Name = "txtSistemTalimat";
            txtSistemTalimat.ScrollBars = ScrollBars.Vertical;
            txtSistemTalimat.Size = new Size(620, 60);
            txtSistemTalimat.TabIndex = 3;
            // 
            // flpSohbet
            // 
            flpSohbet.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            flpSohbet.AutoScroll = true;
            flpSohbet.BackColor = Color.FromArgb(248, 250, 252);
            flpSohbet.FlowDirection = FlowDirection.TopDown;
            flpSohbet.Location = new Point(20, 230);
            flpSohbet.Name = "flpSohbet";
            flpSohbet.Padding = new Padding(10);
            flpSohbet.Size = new Size(944, 395);
            flpSohbet.TabIndex = 2;
            flpSohbet.WrapContents = false;
            // 
            // pnlMesaj
            // 
            pnlMesaj.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            pnlMesaj.BackColor = Color.White;
            pnlMesaj.BorderStyle = BorderStyle.FixedSingle;
            pnlMesaj.Controls.Add(txtMesaj);
            pnlMesaj.Controls.Add(btnGonder);
            pnlMesaj.Location = new Point(20, 640);
            pnlMesaj.Name = "pnlMesaj";
            pnlMesaj.Size = new Size(944, 55);
            pnlMesaj.TabIndex = 3;
            // 
            // txtMesaj
            // 
            txtMesaj.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtMesaj.BorderStyle = BorderStyle.FixedSingle;
            txtMesaj.Font = new Font("Segoe UI", 11F);
            txtMesaj.Location = new Point(12, 13);
            txtMesaj.Name = "txtMesaj";
            txtMesaj.Size = new Size(790, 27);
            txtMesaj.TabIndex = 0;
            // 
            // btnGonder
            // 
            btnGonder.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnGonder.BackColor = Color.FromArgb(37, 99, 235);
            btnGonder.FlatAppearance.BorderSize = 0;
            btnGonder.FlatStyle = FlatStyle.Flat;
            btnGonder.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnGonder.ForeColor = Color.White;
            btnGonder.Location = new Point(815, 9);
            btnGonder.Name = "btnGonder";
            btnGonder.Size = new Size(115, 35);
            btnGonder.TabIndex = 1;
            btnGonder.Text = "Gönder";
            btnGonder.UseVisualStyleBackColor = false;
            btnGonder.Click += btnGonder_Click;
            // 
            // btnKaydet
            // 
            btnKaydet.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnKaydet.BackColor = Color.FromArgb(37, 99, 235);
            btnKaydet.FlatAppearance.BorderSize = 0;
            btnKaydet.FlatStyle = FlatStyle.Flat;
            btnKaydet.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnKaydet.ForeColor = Color.White;
            btnKaydet.Location = new Point(20, 715);
            btnKaydet.Name = "btnKaydet";
            btnKaydet.Size = new Size(145, 32);
            btnKaydet.TabIndex = 4;
            btnKaydet.Text = "Geçmişi Kaydet";
            btnKaydet.UseVisualStyleBackColor = false;
            btnKaydet.Click += btnKaydet_Click;
            // 
            // btnYukle
            // 
            btnYukle.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnYukle.BackColor = Color.FromArgb(71, 85, 105);
            btnYukle.FlatAppearance.BorderSize = 0;
            btnYukle.FlatStyle = FlatStyle.Flat;
            btnYukle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnYukle.ForeColor = Color.White;
            btnYukle.Location = new Point(180, 715);
            btnYukle.Name = "btnYukle";
            btnYukle.Size = new Size(145, 32);
            btnYukle.TabIndex = 5;
            btnYukle.Text = "Geçmişi Yükle";
            btnYukle.UseVisualStyleBackColor = false;
            btnYukle.Click += btnYukle_Click;
            // 
            // btnTemizle
            // 
            btnTemizle.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnTemizle.BackColor = Color.FromArgb(220, 38, 38);
            btnTemizle.FlatAppearance.BorderSize = 0;
            btnTemizle.FlatStyle = FlatStyle.Flat;
            btnTemizle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnTemizle.ForeColor = Color.White;
            btnTemizle.Location = new Point(819, 715);
            btnTemizle.Name = "btnTemizle";
            btnTemizle.Size = new Size(145, 32);
            btnTemizle.TabIndex = 6;
            btnTemizle.Text = "Geçmişi Temizle";
            btnTemizle.UseVisualStyleBackColor = false;
            btnTemizle.Click += btnTemizle_Click;
            // 
            // Form1
            // 
            AcceptButton = btnGonder;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(241, 245, 249);
            ClientSize = new Size(984, 770);
            Controls.Add(pnlBaslik);
            Controls.Add(pnlAyarlar);
            Controls.Add(flpSohbet);
            Controls.Add(pnlMesaj);
            Controls.Add(btnKaydet);
            Controls.Add(btnYukle);
            Controls.Add(btnTemizle);
            Font = new Font("Segoe UI", 9F);
            MinimumSize = new Size(850, 650);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Yusuf HEX Chatbot";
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

        private FlowLayoutPanel flpSohbet;

        private Panel pnlMesaj;
        private TextBox txtMesaj;
        private Button btnGonder;

        private Button btnKaydet;
        private Button btnYukle;
        private Button btnTemizle;
    }
}
