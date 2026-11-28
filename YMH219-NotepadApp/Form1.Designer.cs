namespace YMH219_NotepadApp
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

        private void InitializeComponent()
        {
            this.lblAra = new System.Windows.Forms.Label();
            this.txtAra = new System.Windows.Forms.TextBox();
            this.lstNotlar = new System.Windows.Forms.ListBox();
            this.lblTarihBilgi = new System.Windows.Forms.Label();
            this.lblBaslik = new System.Windows.Forms.Label();
            this.txtBaslik = new System.Windows.Forms.TextBox();
            this.lblIcerik = new System.Windows.Forms.Label();
            this.rtbIcerik = new System.Windows.Forms.RichTextBox();
            this.btnYeni = new System.Windows.Forms.Button();
            this.btnKaydet = new System.Windows.Forms.Button();
            this.btnSil = new System.Windows.Forms.Button();
            this.btnDisaAktar = new System.Windows.Forms.Button();
            this.SuspendLayout();

            // lblAra
            this.lblAra.AutoSize = true;
            this.lblAra.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblAra.Location = new System.Drawing.Point(20, 15);
            this.lblAra.Name = "lblAra";
            this.lblAra.Size = new System.Drawing.Size(92, 17);
            this.lblAra.Text = "Notlarda Ara:";

            // txtAra
            this.txtAra.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtAra.Location = new System.Drawing.Point(20, 38);
            this.txtAra.Name = "txtAra";
            this.txtAra.Size = new System.Drawing.Size(270, 25);
            this.txtAra.TextChanged += new System.EventHandler(this.txtAra_TextChanged);

            // lstNotlar
            this.lstNotlar.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lstNotlar.FormattingEnabled = true;
            this.lstNotlar.ItemHeight = 17;
            this.lstNotlar.Location = new System.Drawing.Point(20, 75);
            this.lstNotlar.Name = "lstNotlar";
            this.lstNotlar.Size = new System.Drawing.Size(270, 395);
            this.lstNotlar.SelectedIndexChanged += new System.EventHandler(this.lstNotlar_SelectedIndexChanged);

            // lblTarihBilgi
            this.lblTarihBilgi.AutoSize = true;
            this.lblTarihBilgi.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Italic);
            this.lblTarihBilgi.Location = new System.Drawing.Point(20, 485);
            this.lblTarihBilgi.Name = "lblTarihBilgi";
            this.lblTarihBilgi.Size = new System.Drawing.Size(95, 15);
            this.lblTarihBilgi.Text = "Durum: Yeni Not";

            // lblBaslik
            this.lblBaslik.AutoSize = true;
            this.lblBaslik.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblBaslik.Location = new System.Drawing.Point(320, 15);
            this.lblBaslik.Name = "lblBaslik";
            this.lblBaslik.Size = new System.Drawing.Size(80, 17);
            this.lblBaslik.Text = "Not Başlığı:";

            // txtBaslik
            this.txtBaslik.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.txtBaslik.Location = new System.Drawing.Point(320, 38);
            this.txtBaslik.Name = "txtBaslik";
            this.txtBaslik.Size = new System.Drawing.Size(590, 26);

            // lblIcerik
            this.lblIcerik.AutoSize = true;
            this.lblIcerik.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblIcerik.Location = new System.Drawing.Point(320, 75);
            this.lblIcerik.Name = "lblIcerik";
            this.lblIcerik.Size = new System.Drawing.Size(76, 17);
            this.lblIcerik.Text = "Not İçeriği:";

            // rtbIcerik
            this.rtbIcerik.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.rtbIcerik.Location = new System.Drawing.Point(320, 98);
            this.rtbIcerik.Name = "rtbIcerik";
            this.rtbIcerik.Size = new System.Drawing.Size(590, 372);
            this.rtbIcerik.Text = "";

            // btnYeni
            this.btnYeni.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnYeni.Location = new System.Drawing.Point(320, 485);
            this.btnYeni.Name = "btnYeni";
            this.btnYeni.Size = new System.Drawing.Size(120, 38);
            this.btnYeni.Text = "Yeni Not";
            this.btnYeni.UseVisualStyleBackColor = true;
            this.btnYeni.Click += new System.EventHandler(this.btnYeni_Click);

            // btnKaydet
            this.btnKaydet.BackColor = System.Drawing.Color.FromArgb(46, 125, 50);
            this.btnKaydet.ForeColor = System.Drawing.Color.White;
            this.btnKaydet.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnKaydet.Location = new System.Drawing.Point(455, 485);
            this.btnKaydet.Name = "btnKaydet";
            this.btnKaydet.Size = new System.Drawing.Size(155, 38);
            this.btnKaydet.Text = "Kaydet / Güncelle";
            this.btnKaydet.UseVisualStyleBackColor = false;
            this.btnKaydet.Click += new System.EventHandler(this.btnKaydet_Click);

            // btnSil
            this.btnSil.BackColor = System.Drawing.Color.FromArgb(198, 40, 40);
            this.btnSil.ForeColor = System.Drawing.Color.White;
            this.btnSil.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnSil.Location = new System.Drawing.Point(625, 485);
            this.btnSil.Name = "btnSil";
            this.btnSil.Size = new System.Drawing.Size(105, 38);
            this.btnSil.Text = "Sil";
            this.btnSil.UseVisualStyleBackColor = false;
            this.btnSil.Click += new System.EventHandler(this.btnSil_Click);

            // btnDisaAktar
            this.btnDisaAktar.BackColor = System.Drawing.Color.FromArgb(21, 101, 192);
            this.btnDisaAktar.ForeColor = System.Drawing.Color.White;
            this.btnDisaAktar.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnDisaAktar.Location = new System.Drawing.Point(745, 485);
            this.btnDisaAktar.Name = "btnDisaAktar";
            this.btnDisaAktar.Size = new System.Drawing.Size(165, 38);
            this.btnDisaAktar.Text = ".TXT Dışa Aktar";
            this.btnDisaAktar.UseVisualStyleBackColor = false;
            this.btnDisaAktar.Click += new System.EventHandler(this.btnDisaAktar_Click);

            // Form1
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(934, 550);
            this.Controls.Add(this.btnDisaAktar);
            this.Controls.Add(this.btnSil);
            this.Controls.Add(this.btnKaydet);
            this.Controls.Add(this.btnYeni);
            this.Controls.Add(this.rtbIcerik);
            this.Controls.Add(this.lblIcerik);
            this.Controls.Add(this.txtBaslik);
            this.Controls.Add(this.lblBaslik);
            this.Controls.Add(this.lblTarihBilgi);
            this.Controls.Add(this.lstNotlar);
            this.Controls.Add(this.txtAra);
            this.Controls.Add(this.lblAra);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "YMH 219 - Not Defteri Uygulaması";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Label lblAra;
        private System.Windows.Forms.TextBox txtAra;
        private System.Windows.Forms.ListBox lstNotlar;
        private System.Windows.Forms.Label lblTarihBilgi;
        private System.Windows.Forms.Label lblBaslik;
        private System.Windows.Forms.TextBox txtBaslik;
        private System.Windows.Forms.Label lblIcerik;
        private System.Windows.Forms.RichTextBox rtbIcerik;
        private System.Windows.Forms.Button btnYeni;
        private System.Windows.Forms.Button btnKaydet;
        private System.Windows.Forms.Button btnSil;
        private System.Windows.Forms.Button btnDisaAktar;
    }
}