namespace Chatbot
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            rtbSohbet = new RichTextBox();
            txtMesaj = new TextBox();
            btnGonder = new Button();
            lblDurum = new Label();
            cmbModel = new ComboBox();
            lblModel = new Label();
            txtSistemTalimat = new TextBox();
            lblSistem = new Label();
            btnKaydet = new Button();
            btnYukle = new Button();
            btnTemizle = new Button();
            SuspendLayout();
            // 
            // rtbSohbet
            // 
            rtbSohbet.Location = new Point(23, 79);
            rtbSohbet.Name = "rtbSohbet";
            rtbSohbet.Size = new Size(540, 352);
            rtbSohbet.TabIndex = 0;
            rtbSohbet.Text = "";
            // 
            // txtMesaj
            // 
            txtMesaj.Location = new Point(26, 457);
            txtMesaj.Name = "txtMesaj";
            txtMesaj.Size = new Size(378, 23);
            txtMesaj.TabIndex = 1;
            // 
            // btnGonder
            // 
            btnGonder.Location = new Point(434, 457);
            btnGonder.Name = "btnGonder";
            btnGonder.Size = new Size(129, 23);
            btnGonder.TabIndex = 2;
            btnGonder.Text = "Gönder";
            btnGonder.UseVisualStyleBackColor = true;
            btnGonder.Click += btnGonder_Click;
            // 
            // lblDurum
            // 
            lblDurum.AutoSize = true;
            lblDurum.Location = new Point(462, 61);
            lblDurum.Name = "lblDurum";
            lblDurum.Size = new Size(34, 15);
            lblDurum.TabIndex = 3;
            lblDurum.Text = "Hazır";
            // 
            // cmbModel
            // 
            cmbModel.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbModel.FormattingEnabled = true;
            cmbModel.Location = new Point(94, 502);
            cmbModel.Name = "cmbModel";
            cmbModel.Size = new Size(121, 23);
            cmbModel.TabIndex = 4;
            cmbModel.SelectedIndexChanged += cmbModel_SelectedIndexChanged;
            // 
            // lblModel
            // 
            lblModel.AutoSize = true;
            lblModel.Location = new Point(21, 502);
            lblModel.Name = "lblModel";
            lblModel.Size = new Size(44, 15);
            lblModel.TabIndex = 5;
            lblModel.Text = "Model:";
            // 
            // txtSistemTalimat
            // 
            txtSistemTalimat.Location = new Point(26, 39);
            txtSistemTalimat.Multiline = true;
            txtSistemTalimat.Name = "txtSistemTalimat";
            txtSistemTalimat.ScrollBars = ScrollBars.Vertical;
            txtSistemTalimat.Size = new Size(352, 23);
            txtSistemTalimat.TabIndex = 6;
            txtSistemTalimat.Text = "Varsayılan talimat";
            // 
            // lblSistem
            // 
            lblSistem.AutoSize = true;
            lblSistem.Location = new Point(26, 21);
            lblSistem.Name = "lblSistem";
            lblSistem.Size = new Size(89, 15);
            lblSistem.TabIndex = 7;
            lblSistem.Text = "Sistem Talimatı:";
            // 
            // btnKaydet
            // 
            btnKaydet.Location = new Point(26, 564);
            btnKaydet.Name = "btnKaydet";
            btnKaydet.Size = new Size(100, 23);
            btnKaydet.TabIndex = 8;
            btnKaydet.Text = "Geçmişi Kaydet";
            btnKaydet.UseVisualStyleBackColor = true;
            btnKaydet.Click += btnKaydet_Click;
            // 
            // btnYukle
            // 
            btnYukle.Location = new Point(276, 564);
            btnYukle.Name = "btnYukle";
            btnYukle.Size = new Size(102, 25);
            btnYukle.TabIndex = 9;
            btnYukle.Text = "Geçmişi Yükle";
            btnYukle.UseVisualStyleBackColor = true;
            btnYukle.Click += btnYukle_Click;
            // 
            // btnTemizle
            // 
            btnTemizle.Location = new Point(461, 564);
            btnTemizle.Name = "btnTemizle";
            btnTemizle.Size = new Size(102, 26);
            btnTemizle.TabIndex = 10;
            btnTemizle.Text = "Geçmişi Temizle";
            btnTemizle.UseVisualStyleBackColor = true;
            btnTemizle.Click += btnTemizle_Click;
            // 
            // Form1
            // 
            AcceptButton = btnGonder;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(568, 633);
            Controls.Add(btnTemizle);
            Controls.Add(btnYukle);
            Controls.Add(btnKaydet);
            Controls.Add(lblSistem);
            Controls.Add(txtSistemTalimat);
            Controls.Add(lblModel);
            Controls.Add(cmbModel);
            Controls.Add(lblDurum);
            Controls.Add(btnGonder);
            Controls.Add(txtMesaj);
            Controls.Add(rtbSohbet);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private RichTextBox rtbSohbet;
        private TextBox txtMesaj;
        private Button btnGonder;
        private Label lblDurum;
        private ComboBox cmbModel;
        private Label lblModel;
        private TextBox txtSistemTalimat;
        private Label lblSistem;
        private Button btnKaydet;
        private Button btnYukle;
        private Button btnTemizle;
    }
}
