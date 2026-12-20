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
            SuspendLayout();
            // 
            // rtbSohbet
            // 
            rtbSohbet.Location = new Point(12, 34);
            rtbSohbet.Name = "rtbSohbet";
            rtbSohbet.Size = new Size(459, 352);
            rtbSohbet.TabIndex = 0;
            rtbSohbet.Text = "";
            // 
            // txtMesaj
            // 
            txtMesaj.Location = new Point(12, 391);
            txtMesaj.Name = "txtMesaj";
            txtMesaj.Size = new Size(378, 23);
            txtMesaj.TabIndex = 1;
            // 
            // btnGonder
            // 
            btnGonder.Location = new Point(396, 391);
            btnGonder.Name = "btnGonder";
            btnGonder.Size = new Size(75, 23);
            btnGonder.TabIndex = 2;
            btnGonder.Text = "Gönder";
            btnGonder.UseVisualStyleBackColor = true;
            btnGonder.Click += btnGonder_Click;
            // 
            // lblDurum
            // 
            lblDurum.AutoSize = true;
            lblDurum.Location = new Point(359, 15);
            lblDurum.Name = "lblDurum";
            lblDurum.Size = new Size(34, 15);
            lblDurum.TabIndex = 3;
            lblDurum.Text = "Hazır";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(493, 439);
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
    }
}
