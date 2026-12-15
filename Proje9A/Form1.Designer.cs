namespace Proje9A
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
            pnlHeader = new Panel();
            lblBaslik = new Label();
            grpPozisyon = new GroupBox();
            btnPozisyonEkle = new Button();
            txtAranan = new TextBox();
            txtPozisyon = new TextBox();
            txtDepartman = new TextBox();
            lblAranan = new Label();
            lblPozisyon = new Label();
            lblDepartman = new Label();
            grpAday = new GroupBox();
            btnAdayEkle = new Button();
            cmbPozisyon = new ComboBox();
            chkDeneyimli = new CheckBox();
            txtAdayYetenek = new TextBox();
            txtAdayAd = new TextBox();
            lblBasvurulan = new Label();
            lblYetenek = new Label();
            lblAdayAd = new Label();
            grpYonetim = new GroupBox();
            btnGuncelle = new Button();
            txtMaas = new TextBox();
            cmbAsama = new ComboBox();
            lblMaas = new Label();
            lblAsama = new Label();
            lstAdaylar = new ListBox();
            pnlHeader.SuspendLayout();
            grpPozisyon.SuspendLayout();
            grpAday.SuspendLayout();
            grpYonetim.SuspendLayout();
            SuspendLayout();
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.FromArgb(30, 41, 59);
            pnlHeader.Controls.Add(lblBaslik);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(960, 66);
            pnlHeader.TabIndex = 3;
            // 
            // lblBaslik
            // 
            lblBaslik.AutoSize = true;
            lblBaslik.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblBaslik.ForeColor = Color.White;
            lblBaslik.Location = new Point(20, 10);
            lblBaslik.Name = "lblBaslik";
            lblBaslik.Size = new Size(562, 30);
            lblBaslik.TabIndex = 0;
            lblBaslik.Text = "ATS | İşe Alım, Pozisyon & Aday Değerlendirme Sistemi";
            // 
            // grpPozisyon
            // 
            grpPozisyon.BackColor = Color.White;
            grpPozisyon.Controls.Add(btnPozisyonEkle);
            grpPozisyon.Controls.Add(txtAranan);
            grpPozisyon.Controls.Add(txtPozisyon);
            grpPozisyon.Controls.Add(txtDepartman);
            grpPozisyon.Controls.Add(lblAranan);
            grpPozisyon.Controls.Add(lblPozisyon);
            grpPozisyon.Controls.Add(lblDepartman);
            grpPozisyon.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            grpPozisyon.ForeColor = Color.FromArgb(30, 41, 59);
            grpPozisyon.Location = new Point(20, 82);
            grpPozisyon.Name = "grpPozisyon";
            grpPozisyon.Size = new Size(380, 210);
            grpPozisyon.TabIndex = 2;
            grpPozisyon.TabStop = false;
            grpPozisyon.Text = "  1. Pozisyon Tanımlama  ";
            // 
            // btnPozisyonEkle
            // 
            btnPozisyonEkle.BackColor = Color.FromArgb(37, 99, 235);
            btnPozisyonEkle.Cursor = Cursors.Hand;
            btnPozisyonEkle.FlatAppearance.BorderSize = 0;
            btnPozisyonEkle.FlatStyle = FlatStyle.Flat;
            btnPozisyonEkle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnPozisyonEkle.ForeColor = Color.White;
            btnPozisyonEkle.Location = new Point(16, 152);
            btnPozisyonEkle.Name = "btnPozisyonEkle";
            btnPozisyonEkle.Size = new Size(344, 38);
            btnPozisyonEkle.TabIndex = 0;
            btnPozisyonEkle.Text = "+ Pozisyon Ekle";
            btnPozisyonEkle.UseVisualStyleBackColor = false;
            btnPozisyonEkle.Click += btnPozisyonEkle_Click;
            // 
            // txtAranan
            // 
            txtAranan.BackColor = Color.FromArgb(248, 250, 252);
            txtAranan.BorderStyle = BorderStyle.FixedSingle;
            txtAranan.Font = new Font("Segoe UI", 9.5F);
            txtAranan.Location = new Point(150, 108);
            txtAranan.Name = "txtAranan";
            txtAranan.Size = new Size(210, 29);
            txtAranan.TabIndex = 1;
            // 
            // txtPozisyon
            // 
            txtPozisyon.BackColor = Color.FromArgb(248, 250, 252);
            txtPozisyon.BorderStyle = BorderStyle.FixedSingle;
            txtPozisyon.Font = new Font("Segoe UI", 9.5F);
            txtPozisyon.Location = new Point(150, 70);
            txtPozisyon.Name = "txtPozisyon";
            txtPozisyon.Size = new Size(210, 29);
            txtPozisyon.TabIndex = 2;
            // 
            // txtDepartman
            // 
            txtDepartman.BackColor = Color.FromArgb(248, 250, 252);
            txtDepartman.BorderStyle = BorderStyle.FixedSingle;
            txtDepartman.Font = new Font("Segoe UI", 9.5F);
            txtDepartman.Location = new Point(150, 32);
            txtDepartman.Name = "txtDepartman";
            txtDepartman.Size = new Size(210, 29);
            txtDepartman.TabIndex = 3;
            // 
            // lblAranan
            // 
            lblAranan.AutoSize = true;
            lblAranan.Font = new Font("Segoe UI", 9.5F);
            lblAranan.ForeColor = Color.FromArgb(71, 85, 105);
            lblAranan.Location = new Point(16, 111);
            lblAranan.Name = "lblAranan";
            lblAranan.Size = new Size(139, 21);
            lblAranan.TabIndex = 4;
            lblAranan.Text = "Aranan Yetenekler:";
            // 
            // lblPozisyon
            // 
            lblPozisyon.AutoSize = true;
            lblPozisyon.Font = new Font("Segoe UI", 9.5F);
            lblPozisyon.ForeColor = Color.FromArgb(71, 85, 105);
            lblPozisyon.Location = new Point(16, 73);
            lblPozisyon.Name = "lblPozisyon";
            lblPozisyon.Size = new Size(101, 21);
            lblPozisyon.TabIndex = 5;
            lblPozisyon.Text = "Pozisyon Adı:";
            // 
            // lblDepartman
            // 
            lblDepartman.AutoSize = true;
            lblDepartman.Font = new Font("Segoe UI", 9.5F);
            lblDepartman.ForeColor = Color.FromArgb(71, 85, 105);
            lblDepartman.Location = new Point(16, 35);
            lblDepartman.Name = "lblDepartman";
            lblDepartman.Size = new Size(91, 21);
            lblDepartman.TabIndex = 6;
            lblDepartman.Text = "Departman:";
            // 
            // grpAday
            // 
            grpAday.BackColor = Color.White;
            grpAday.Controls.Add(btnAdayEkle);
            grpAday.Controls.Add(cmbPozisyon);
            grpAday.Controls.Add(chkDeneyimli);
            grpAday.Controls.Add(txtAdayYetenek);
            grpAday.Controls.Add(txtAdayAd);
            grpAday.Controls.Add(lblBasvurulan);
            grpAday.Controls.Add(lblYetenek);
            grpAday.Controls.Add(lblAdayAd);
            grpAday.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            grpAday.ForeColor = Color.FromArgb(30, 41, 59);
            grpAday.Location = new Point(20, 306);
            grpAday.Name = "grpAday";
            grpAday.Size = new Size(380, 236);
            grpAday.TabIndex = 1;
            grpAday.TabStop = false;
            grpAday.Text = "  2. Aday Ekleme & Yetkinlik Eşleştirme  ";
            // 
            // btnAdayEkle
            // 
            btnAdayEkle.BackColor = Color.FromArgb(13, 148, 136);
            btnAdayEkle.Cursor = Cursors.Hand;
            btnAdayEkle.FlatAppearance.BorderSize = 0;
            btnAdayEkle.FlatStyle = FlatStyle.Flat;
            btnAdayEkle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnAdayEkle.ForeColor = Color.White;
            btnAdayEkle.Location = new Point(16, 182);
            btnAdayEkle.Name = "btnAdayEkle";
            btnAdayEkle.Size = new Size(344, 38);
            btnAdayEkle.TabIndex = 0;
            btnAdayEkle.Text = "+ Adayı Ekle ve Eşleştir";
            btnAdayEkle.UseVisualStyleBackColor = false;
            btnAdayEkle.Click += btnAdayEkle_Click;
            // 
            // cmbPozisyon
            // 
            cmbPozisyon.BackColor = Color.FromArgb(248, 250, 252);
            cmbPozisyon.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbPozisyon.FlatStyle = FlatStyle.Flat;
            cmbPozisyon.Font = new Font("Segoe UI", 9.5F);
            cmbPozisyon.Location = new Point(155, 140);
            cmbPozisyon.Name = "cmbPozisyon";
            cmbPozisyon.Size = new Size(205, 29);
            cmbPozisyon.TabIndex = 1;
            // 
            // chkDeneyimli
            // 
            chkDeneyimli.AutoSize = true;
            chkDeneyimli.Cursor = Cursors.Hand;
            chkDeneyimli.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            chkDeneyimli.ForeColor = Color.FromArgb(13, 148, 136);
            chkDeneyimli.Location = new Point(16, 108);
            chkDeneyimli.Name = "chkDeneyimli";
            chkDeneyimli.Size = new Size(293, 25);
            chkDeneyimli.TabIndex = 2;
            chkDeneyimli.Text = "Deneyimli Aday (+15 Bonus Puan)";
            chkDeneyimli.UseVisualStyleBackColor = true;
            // 
            // txtAdayYetenek
            // 
            txtAdayYetenek.BackColor = Color.FromArgb(248, 250, 252);
            txtAdayYetenek.BorderStyle = BorderStyle.FixedSingle;
            txtAdayYetenek.Font = new Font("Segoe UI", 9.5F);
            txtAdayYetenek.Location = new Point(155, 70);
            txtAdayYetenek.Name = "txtAdayYetenek";
            txtAdayYetenek.Size = new Size(205, 29);
            txtAdayYetenek.TabIndex = 3;
            // 
            // txtAdayAd
            // 
            txtAdayAd.BackColor = Color.FromArgb(248, 250, 252);
            txtAdayAd.BorderStyle = BorderStyle.FixedSingle;
            txtAdayAd.Font = new Font("Segoe UI", 9.5F);
            txtAdayAd.Location = new Point(155, 32);
            txtAdayAd.Name = "txtAdayAd";
            txtAdayAd.Size = new Size(205, 29);
            txtAdayAd.TabIndex = 4;
            // 
            // lblBasvurulan
            // 
            lblBasvurulan.AutoSize = true;
            lblBasvurulan.Font = new Font("Segoe UI", 9.5F);
            lblBasvurulan.ForeColor = Color.FromArgb(71, 85, 105);
            lblBasvurulan.Location = new Point(16, 143);
            lblBasvurulan.Name = "lblBasvurulan";
            lblBasvurulan.Size = new Size(155, 21);
            lblBasvurulan.TabIndex = 5;
            lblBasvurulan.Text = "Başvurulan Pozisyon:";
            // 
            // lblYetenek
            // 
            lblYetenek.AutoSize = true;
            lblYetenek.Font = new Font("Segoe UI", 9.5F);
            lblYetenek.ForeColor = Color.FromArgb(71, 85, 105);
            lblYetenek.Location = new Point(16, 73);
            lblYetenek.Name = "lblYetenek";
            lblYetenek.Size = new Size(85, 21);
            lblYetenek.TabIndex = 6;
            lblYetenek.Text = "Yetenekler:";
            // 
            // lblAdayAd
            // 
            lblAdayAd.AutoSize = true;
            lblAdayAd.Font = new Font("Segoe UI", 9.5F);
            lblAdayAd.ForeColor = Color.FromArgb(71, 85, 105);
            lblAdayAd.Location = new Point(16, 35);
            lblAdayAd.Name = "lblAdayAd";
            lblAdayAd.Size = new Size(126, 21);
            lblAdayAd.TabIndex = 7;
            lblAdayAd.Text = "Aday Adı Soyadı:";
            // 
            // grpYonetim
            // 
            grpYonetim.BackColor = Color.White;
            grpYonetim.Controls.Add(btnGuncelle);
            grpYonetim.Controls.Add(txtMaas);
            grpYonetim.Controls.Add(cmbAsama);
            grpYonetim.Controls.Add(lblMaas);
            grpYonetim.Controls.Add(lblAsama);
            grpYonetim.Controls.Add(lstAdaylar);
            grpYonetim.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            grpYonetim.ForeColor = Color.FromArgb(30, 41, 59);
            grpYonetim.Location = new Point(418, 82);
            grpYonetim.Name = "grpYonetim";
            grpYonetim.Size = new Size(522, 460);
            grpYonetim.TabIndex = 0;
            grpYonetim.TabStop = false;
            grpYonetim.Text = "  3. Aday Listesi, Mülakat ve Teklif Yönetimi  ";
            // 
            // btnGuncelle
            // 
            btnGuncelle.BackColor = Color.FromArgb(30, 41, 59);
            btnGuncelle.Cursor = Cursors.Hand;
            btnGuncelle.FlatAppearance.BorderSize = 0;
            btnGuncelle.FlatStyle = FlatStyle.Flat;
            btnGuncelle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnGuncelle.ForeColor = Color.White;
            btnGuncelle.Location = new Point(18, 398);
            btnGuncelle.Name = "btnGuncelle";
            btnGuncelle.Size = new Size(486, 42);
            btnGuncelle.TabIndex = 0;
            btnGuncelle.Text = "Aşama ve Teklifi Güncelle";
            btnGuncelle.UseVisualStyleBackColor = false;
            btnGuncelle.Click += btnGuncelle_Click;
            // 
            // txtMaas
            // 
            txtMaas.BackColor = Color.FromArgb(248, 250, 252);
            txtMaas.BorderStyle = BorderStyle.FixedSingle;
            txtMaas.Font = new Font("Segoe UI", 9.5F);
            txtMaas.Location = new Point(150, 352);
            txtMaas.Name = "txtMaas";
            txtMaas.Size = new Size(354, 29);
            txtMaas.TabIndex = 1;
            // 
            // cmbAsama
            // 
            cmbAsama.BackColor = Color.FromArgb(248, 250, 252);
            cmbAsama.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbAsama.FlatStyle = FlatStyle.Flat;
            cmbAsama.Font = new Font("Segoe UI", 9.5F);
            cmbAsama.Location = new Point(150, 312);
            cmbAsama.Name = "cmbAsama";
            cmbAsama.Size = new Size(354, 29);
            cmbAsama.TabIndex = 2;
            // 
            // lblMaas
            // 
            lblMaas.AutoSize = true;
            lblMaas.Font = new Font("Segoe UI", 9.5F);
            lblMaas.ForeColor = Color.FromArgb(71, 85, 105);
            lblMaas.Location = new Point(18, 355);
            lblMaas.Name = "lblMaas";
            lblMaas.Size = new Size(123, 21);
            lblMaas.TabIndex = 3;
            lblMaas.Text = "Teklif Maaşı (TL):";
            // 
            // lblAsama
            // 
            lblAsama.AutoSize = true;
            lblAsama.Font = new Font("Segoe UI", 9.5F);
            lblAsama.ForeColor = Color.FromArgb(71, 85, 105);
            lblAsama.Location = new Point(18, 315);
            lblAsama.Name = "lblAsama";
            lblAsama.Size = new Size(131, 21);
            lblAsama.TabIndex = 4;
            lblAsama.Text = "Mülakat Aşaması:";
            // 
            // lstAdaylar
            // 
            lstAdaylar.BackColor = Color.FromArgb(248, 250, 252);
            lstAdaylar.BorderStyle = BorderStyle.FixedSingle;
            lstAdaylar.Font = new Font("Segoe UI", 9.5F);
            lstAdaylar.ForeColor = Color.FromArgb(15, 23, 42);
            lstAdaylar.Location = new Point(18, 32);
            lstAdaylar.Name = "lstAdaylar";
            lstAdaylar.Size = new Size(486, 254);
            lstAdaylar.TabIndex = 5;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(9F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(241, 245, 249);
            ClientSize = new Size(960, 560);
            Controls.Add(grpYonetim);
            Controls.Add(grpAday);
            Controls.Add(grpPozisyon);
            Controls.Add(pnlHeader);
            Font = new Font("Segoe UI", 9.5F);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Proje 9A — ATS İşe Alım ve Aday Değerlendirme Sistemi";
            Load += Form1_Load;
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            grpPozisyon.ResumeLayout(false);
            grpPozisyon.PerformLayout();
            grpAday.ResumeLayout(false);
            grpAday.PerformLayout();
            grpYonetim.ResumeLayout(false);
            grpYonetim.PerformLayout();
            ResumeLayout(false);
        }

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblBaslik;
        private System.Windows.Forms.GroupBox grpPozisyon;
        private System.Windows.Forms.Label lblDepartman;
        private System.Windows.Forms.TextBox txtDepartman;
        private System.Windows.Forms.Label lblPozisyon;
        private System.Windows.Forms.TextBox txtPozisyon;
        private System.Windows.Forms.Label lblAranan;
        private System.Windows.Forms.TextBox txtAranan;
        private System.Windows.Forms.Button btnPozisyonEkle;
        private System.Windows.Forms.GroupBox grpAday;
        private System.Windows.Forms.Label lblAdayAd;
        private System.Windows.Forms.TextBox txtAdayAd;
        private System.Windows.Forms.Label lblYetenek;
        private System.Windows.Forms.TextBox txtAdayYetenek;
        private System.Windows.Forms.CheckBox chkDeneyimli;
        private System.Windows.Forms.Label lblBasvurulan;
        private System.Windows.Forms.ComboBox cmbPozisyon;
        private System.Windows.Forms.Button btnAdayEkle;
        private System.Windows.Forms.GroupBox grpYonetim;
        private System.Windows.Forms.ListBox lstAdaylar;
        private System.Windows.Forms.Label lblAsama;
        private System.Windows.Forms.ComboBox cmbAsama;
        private System.Windows.Forms.Label lblMaas;
        private System.Windows.Forms.TextBox txtMaas;
        private System.Windows.Forms.Button btnGuncelle;
    }
}