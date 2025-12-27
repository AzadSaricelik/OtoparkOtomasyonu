namespace OtoparkOtomasyonu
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
            tabControl1 = new TabControl();
            tabPage1 = new TabPage();
            btnAracGiris = new Button();
            label3 = new Label();
            cmbParkYeri = new ComboBox();
            cmbAracTipi = new ComboBox();
            label2 = new Label();
            txtPlaka = new TextBox();
            label1 = new Label();
            tabPage2 = new TabPage();
            btnCikisYap = new Button();
            lblTutar = new Label();
            lblBilgi = new Label();
            cmbCikisPlaka = new ComboBox();
            tabPage3 = new TabPage();
            groupBox2 = new GroupBox();
            lblIcerdekiArac = new Label();
            lblBosYer = new Label();
            lblDoluluk = new Label();
            lblToplamCiro = new Label();
            groupBox1 = new GroupBox();
            txtYeniYerAdi = new TextBox();
            label4 = new Label();
            btnYerDurum = new Button();
            btnYerSil = new Button();
            btnYerEkle = new Button();
            dgvParkYerleri = new DataGridView();
            tabPage4 = new TabPage();
            dgvAboneler = new DataGridView();
            btnAboneEkle = new Button();
            txtAboneSure = new TextBox();
            txtAboneAd = new TextBox();
            txtAbonePlaka = new TextBox();
            label7 = new Label();
            label6 = new Label();
            label5 = new Label();
            tabPage5 = new TabPage();
            btnFiyatKaydet = new Button();
            dgvFiyatlar = new DataGridView();
            tabControl1.SuspendLayout();
            tabPage1.SuspendLayout();
            tabPage2.SuspendLayout();
            tabPage3.SuspendLayout();
            groupBox2.SuspendLayout();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvParkYerleri).BeginInit();
            tabPage4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvAboneler).BeginInit();
            tabPage5.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvFiyatlar).BeginInit();
            SuspendLayout();
            // 
            // tabControl1
            // 
            tabControl1.Controls.Add(tabPage1);
            tabControl1.Controls.Add(tabPage2);
            tabControl1.Controls.Add(tabPage3);
            tabControl1.Controls.Add(tabPage4);
            tabControl1.Controls.Add(tabPage5);
            tabControl1.Location = new Point(12, 12);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(1029, 446);
            tabControl1.TabIndex = 0;
            // 
            // tabPage1
            // 
            tabPage1.Controls.Add(btnAracGiris);
            tabPage1.Controls.Add(label3);
            tabPage1.Controls.Add(cmbParkYeri);
            tabPage1.Controls.Add(cmbAracTipi);
            tabPage1.Controls.Add(label2);
            tabPage1.Controls.Add(txtPlaka);
            tabPage1.Controls.Add(label1);
            tabPage1.Location = new Point(4, 29);
            tabPage1.Name = "tabPage1";
            tabPage1.Padding = new Padding(3);
            tabPage1.Size = new Size(1021, 413);
            tabPage1.TabIndex = 0;
            tabPage1.Text = "Araç Giriş";
            tabPage1.UseVisualStyleBackColor = true;
            tabPage1.Click += tabPage1_Click;
            // 
            // btnAracGiris
            // 
            btnAracGiris.BackColor = Color.LightSkyBlue;
            btnAracGiris.Location = new Point(113, 138);
            btnAracGiris.Name = "btnAracGiris";
            btnAracGiris.Size = new Size(151, 29);
            btnAracGiris.TabIndex = 1;
            btnAracGiris.Text = "ARAÇ GİRİŞİ YAP";
            btnAracGiris.UseVisualStyleBackColor = false;
            btnAracGiris.Click += btnAracGiris_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 12F);
            label3.Location = new Point(6, 73);
            label3.Name = "label3";
            label3.Size = new Size(89, 28);
            label3.TabIndex = 5;
            label3.Text = "Park Yeri:";
            // 
            // cmbParkYeri
            // 
            cmbParkYeri.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbParkYeri.FormattingEnabled = true;
            cmbParkYeri.Location = new Point(113, 77);
            cmbParkYeri.Name = "cmbParkYeri";
            cmbParkYeri.Size = new Size(151, 28);
            cmbParkYeri.TabIndex = 4;
            // 
            // cmbAracTipi
            // 
            cmbAracTipi.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbAracTipi.FormattingEnabled = true;
            cmbAracTipi.Location = new Point(113, 49);
            cmbAracTipi.Name = "cmbAracTipi";
            cmbAracTipi.Size = new Size(151, 28);
            cmbAracTipi.TabIndex = 3;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F);
            label2.Location = new Point(6, 45);
            label2.Name = "label2";
            label2.Size = new Size(92, 28);
            label2.TabIndex = 2;
            label2.Text = "Araç Tipi:";
            label2.Click += label2_Click;
            // 
            // txtPlaka
            // 
            txtPlaka.Location = new Point(131, 22);
            txtPlaka.Name = "txtPlaka";
            txtPlaka.Size = new Size(125, 27);
            txtPlaka.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F);
            label1.Location = new Point(6, 18);
            label1.Name = "label1";
            label1.Size = new Size(119, 28);
            label1.TabIndex = 0;
            label1.Text = "Araç Plakası:";
            label1.Click += label1_Click;
            // 
            // tabPage2
            // 
            tabPage2.Controls.Add(btnCikisYap);
            tabPage2.Controls.Add(lblTutar);
            tabPage2.Controls.Add(lblBilgi);
            tabPage2.Controls.Add(cmbCikisPlaka);
            tabPage2.Location = new Point(4, 29);
            tabPage2.Name = "tabPage2";
            tabPage2.Padding = new Padding(3);
            tabPage2.Size = new Size(1021, 413);
            tabPage2.TabIndex = 1;
            tabPage2.Text = "Araç Çıkış";
            tabPage2.UseVisualStyleBackColor = true;
            // 
            // btnCikisYap
            // 
            btnCikisYap.BackColor = Color.PaleGreen;
            btnCikisYap.Location = new Point(36, 157);
            btnCikisYap.Name = "btnCikisYap";
            btnCikisYap.Size = new Size(151, 35);
            btnCikisYap.TabIndex = 3;
            btnCikisYap.Text = "ÖDEME AL VE ÇIKIŞ YAP";
            btnCikisYap.UseVisualStyleBackColor = false;
            btnCikisYap.Click += btnCikisYap_Click;
            // 
            // lblTutar
            // 
            lblTutar.AutoSize = true;
            lblTutar.Font = new Font("Segoe UI", 20F);
            lblTutar.Location = new Point(36, 95);
            lblTutar.Name = "lblTutar";
            lblTutar.Size = new Size(124, 46);
            lblTutar.TabIndex = 2;
            lblTutar.Text = "0.00 TL";
            lblTutar.Click += lblTutar_Click;
            // 
            // lblBilgi
            // 
            lblBilgi.AutoSize = true;
            lblBilgi.Font = new Font("Segoe UI", 12F);
            lblBilgi.Location = new Point(36, 53);
            lblBilgi.Name = "lblBilgi";
            lblBilgi.Size = new Size(145, 28);
            lblBilgi.TabIndex = 1;
            lblBilgi.Text = "Araç seçilmedi..";
            // 
            // cmbCikisPlaka
            // 
            cmbCikisPlaka.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCikisPlaka.FormattingEnabled = true;
            cmbCikisPlaka.Location = new Point(36, 22);
            cmbCikisPlaka.Name = "cmbCikisPlaka";
            cmbCikisPlaka.Size = new Size(151, 28);
            cmbCikisPlaka.TabIndex = 0;
            cmbCikisPlaka.SelectedIndexChanged += cmbCikisPlaka_SelectedIndexChanged;
            // 
            // tabPage3
            // 
            tabPage3.Controls.Add(groupBox2);
            tabPage3.Controls.Add(groupBox1);
            tabPage3.Controls.Add(dgvParkYerleri);
            tabPage3.Location = new Point(4, 29);
            tabPage3.Name = "tabPage3";
            tabPage3.Padding = new Padding(3);
            tabPage3.Size = new Size(1021, 413);
            tabPage3.TabIndex = 2;
            tabPage3.Text = "Otopark Durumu";
            tabPage3.UseVisualStyleBackColor = true;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(lblIcerdekiArac);
            groupBox2.Controls.Add(lblBosYer);
            groupBox2.Controls.Add(lblDoluluk);
            groupBox2.Controls.Add(lblToplamCiro);
            groupBox2.Location = new Point(6, 169);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(576, 231);
            groupBox2.TabIndex = 2;
            groupBox2.TabStop = false;
            groupBox2.Text = "CANLI İSTATİSTİKLER VE KASA";
            groupBox2.Enter += groupBox2_Enter;
            // 
            // lblIcerdekiArac
            // 
            lblIcerdekiArac.AutoSize = true;
            lblIcerdekiArac.Font = new Font("Segoe UI", 15F);
            lblIcerdekiArac.Location = new Point(343, 106);
            lblIcerdekiArac.Name = "lblIcerdekiArac";
            lblIcerdekiArac.Size = new Size(190, 35);
            lblIcerdekiArac.TabIndex = 3;
            lblIcerdekiArac.Text = "İçerideki Araç: 0";
            lblIcerdekiArac.Click += label8_Click;
            // 
            // lblBosYer
            // 
            lblBosYer.AutoSize = true;
            lblBosYer.Font = new Font("Segoe UI", 15F);
            lblBosYer.Location = new Point(22, 106);
            lblBosYer.Name = "lblBosYer";
            lblBosYer.Size = new Size(121, 35);
            lblBosYer.TabIndex = 2;
            lblBosYer.Text = "Boş Yer: 0";
            // 
            // lblDoluluk
            // 
            lblDoluluk.AutoSize = true;
            lblDoluluk.Font = new Font("Segoe UI", 15F);
            lblDoluluk.Location = new Point(357, 34);
            lblDoluluk.Name = "lblDoluluk";
            lblDoluluk.Size = new Size(145, 35);
            lblDoluluk.TabIndex = 1;
            lblDoluluk.Text = "Doluluk: %0";
            // 
            // lblToplamCiro
            // 
            lblToplamCiro.AutoSize = true;
            lblToplamCiro.Font = new Font("Segoe UI", 16F);
            lblToplamCiro.Location = new Point(22, 34);
            lblToplamCiro.Name = "lblToplamCiro";
            lblToplamCiro.Size = new Size(170, 37);
            lblToplamCiro.TabIndex = 0;
            lblToplamCiro.Text = "Kasa: 0.00 TL";
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(txtYeniYerAdi);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(btnYerDurum);
            groupBox1.Controls.Add(btnYerSil);
            groupBox1.Controls.Add(btnYerEkle);
            groupBox1.Font = new Font("Segoe UI", 12F);
            groupBox1.Location = new Point(6, 6);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(576, 157);
            groupBox1.TabIndex = 1;
            groupBox1.TabStop = false;
            groupBox1.Text = "Park Yeri Yönetimi";
            // 
            // txtYeniYerAdi
            // 
            txtYeniYerAdi.Location = new Point(136, 56);
            txtYeniYerAdi.MaxLength = 10;
            txtYeniYerAdi.Name = "txtYeniYerAdi";
            txtYeniYerAdi.Size = new Size(125, 34);
            txtYeniYerAdi.TabIndex = 5;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(13, 56);
            label4.Name = "label4";
            label4.Size = new Size(117, 28);
            label4.TabIndex = 4;
            label4.Text = "Yeni Yer Adı:";
            label4.Click += label4_Click;
            // 
            // btnYerDurum
            // 
            btnYerDurum.BackColor = Color.SandyBrown;
            btnYerDurum.Location = new Point(295, 94);
            btnYerDurum.Name = "btnYerDurum";
            btnYerDurum.Size = new Size(268, 37);
            btnYerDurum.TabIndex = 3;
            btnYerDurum.Text = "BAKIMA AL / AÇ";
            btnYerDurum.UseVisualStyleBackColor = false;
            btnYerDurum.Click += btnYerDurum_Click;
            // 
            // btnYerSil
            // 
            btnYerSil.BackColor = Color.IndianRed;
            btnYerSil.Location = new Point(13, 96);
            btnYerSil.Name = "btnYerSil";
            btnYerSil.Size = new Size(268, 35);
            btnYerSil.TabIndex = 2;
            btnYerSil.Text = "SEÇİLİ YERİ SİL";
            btnYerSil.UseVisualStyleBackColor = false;
            btnYerSil.Click += btnYerSil_Click;
            // 
            // btnYerEkle
            // 
            btnYerEkle.BackColor = Color.PaleGreen;
            btnYerEkle.Location = new Point(295, 58);
            btnYerEkle.Name = "btnYerEkle";
            btnYerEkle.Size = new Size(268, 32);
            btnYerEkle.TabIndex = 1;
            btnYerEkle.Text = "YENİ PARK YERİ EKLE";
            btnYerEkle.UseVisualStyleBackColor = false;
            btnYerEkle.Click += btnYerEkle_Click;
            // 
            // dgvParkYerleri
            // 
            dgvParkYerleri.AllowUserToAddRows = false;
            dgvParkYerleri.AllowUserToDeleteRows = false;
            dgvParkYerleri.AllowUserToResizeColumns = false;
            dgvParkYerleri.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvParkYerleri.Location = new Point(588, 0);
            dgvParkYerleri.Name = "dgvParkYerleri";
            dgvParkYerleri.RowHeadersWidth = 51;
            dgvParkYerleri.Size = new Size(427, 400);
            dgvParkYerleri.TabIndex = 0;
            // 
            // tabPage4
            // 
            tabPage4.Controls.Add(dgvAboneler);
            tabPage4.Controls.Add(btnAboneEkle);
            tabPage4.Controls.Add(txtAboneSure);
            tabPage4.Controls.Add(txtAboneAd);
            tabPage4.Controls.Add(txtAbonePlaka);
            tabPage4.Controls.Add(label7);
            tabPage4.Controls.Add(label6);
            tabPage4.Controls.Add(label5);
            tabPage4.Location = new Point(4, 29);
            tabPage4.Name = "tabPage4";
            tabPage4.Padding = new Padding(3);
            tabPage4.Size = new Size(1021, 413);
            tabPage4.TabIndex = 3;
            tabPage4.Text = "Abonelik İşlemleri";
            tabPage4.UseVisualStyleBackColor = true;
            // 
            // dgvAboneler
            // 
            dgvAboneler.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvAboneler.Location = new Point(324, 6);
            dgvAboneler.Name = "dgvAboneler";
            dgvAboneler.RowHeadersWidth = 51;
            dgvAboneler.Size = new Size(480, 188);
            dgvAboneler.TabIndex = 7;
            // 
            // btnAboneEkle
            // 
            btnAboneEkle.Location = new Point(82, 175);
            btnAboneEkle.Name = "btnAboneEkle";
            btnAboneEkle.Size = new Size(94, 29);
            btnAboneEkle.TabIndex = 6;
            btnAboneEkle.Text = "ABONE EKLE";
            btnAboneEkle.UseVisualStyleBackColor = true;
            btnAboneEkle.Click += btnAboneEkle_Click;
            // 
            // txtAboneSure
            // 
            txtAboneSure.Location = new Point(153, 108);
            txtAboneSure.Name = "txtAboneSure";
            txtAboneSure.Size = new Size(125, 27);
            txtAboneSure.TabIndex = 5;
            // 
            // txtAboneAd
            // 
            txtAboneAd.Location = new Point(153, 59);
            txtAboneAd.Name = "txtAboneAd";
            txtAboneAd.Size = new Size(125, 27);
            txtAboneAd.TabIndex = 4;
            // 
            // txtAbonePlaka
            // 
            txtAbonePlaka.Location = new Point(153, 16);
            txtAbonePlaka.Name = "txtAbonePlaka";
            txtAbonePlaka.Size = new Size(125, 27);
            txtAbonePlaka.TabIndex = 3;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(21, 115);
            label7.Name = "label7";
            label7.Size = new Size(81, 20);
            label7.TabIndex = 2;
            label7.Text = "Süre (Gün):";
            label7.Click += label7_Click;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(21, 62);
            label6.Name = "label6";
            label6.Size = new Size(76, 20);
            label6.TabIndex = 1;
            label6.Text = "Ad Soyad:";
            label6.Click += label6_Click;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(21, 19);
            label5.Name = "label5";
            label5.Size = new Size(47, 20);
            label5.TabIndex = 0;
            label5.Text = "Plaka:";
            // 
            // tabPage5
            // 
            tabPage5.Controls.Add(btnFiyatKaydet);
            tabPage5.Controls.Add(dgvFiyatlar);
            tabPage5.Location = new Point(4, 29);
            tabPage5.Name = "tabPage5";
            tabPage5.Padding = new Padding(3);
            tabPage5.Size = new Size(1021, 413);
            tabPage5.TabIndex = 4;
            tabPage5.Text = "Fiyat Ayarları";
            tabPage5.UseVisualStyleBackColor = true;
            // 
            // btnFiyatKaydet
            // 
            btnFiyatKaydet.Location = new Point(47, 297);
            btnFiyatKaydet.Name = "btnFiyatKaydet";
            btnFiyatKaydet.Size = new Size(348, 29);
            btnFiyatKaydet.TabIndex = 1;
            btnFiyatKaydet.Text = "GÜNCEL FİYATLARI KAYDET";
            btnFiyatKaydet.UseVisualStyleBackColor = true;
            btnFiyatKaydet.Click += btnFiyatKaydet_Click;
            // 
            // dgvFiyatlar
            // 
            dgvFiyatlar.AllowUserToAddRows = false;
            dgvFiyatlar.AllowUserToDeleteRows = false;
            dgvFiyatlar.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvFiyatlar.Location = new Point(18, 18);
            dgvFiyatlar.Name = "dgvFiyatlar";
            dgvFiyatlar.RowHeadersWidth = 51;
            dgvFiyatlar.Size = new Size(442, 257);
            dgvFiyatlar.TabIndex = 0;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1070, 713);
            Controls.Add(tabControl1);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            tabControl1.ResumeLayout(false);
            tabPage1.ResumeLayout(false);
            tabPage1.PerformLayout();
            tabPage2.ResumeLayout(false);
            tabPage2.PerformLayout();
            tabPage3.ResumeLayout(false);
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvParkYerleri).EndInit();
            tabPage4.ResumeLayout(false);
            tabPage4.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvAboneler).EndInit();
            tabPage5.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvFiyatlar).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private TabControl tabControl1;
        private TabPage tabPage1;
        private TabPage tabPage2;
        private TabPage tabPage3;
        private Label label1;
        private TextBox txtPlaka;
        private Label label2;
        private ComboBox cmbParkYeri;
        private ComboBox cmbAracTipi;
        private Label label3;
        private Button btnAracGiris;
        private Button btnCikisYap;
        private Label lblTutar;
        private Label lblBilgi;
        private ComboBox cmbCikisPlaka;
        private DataGridView dgvParkYerleri;
        private GroupBox groupBox1;
        private Button btnYerDurum;
        private Button btnYerSil;
        private Button btnYerEkle;
        private Label label4;
        private TextBox txtYeniYerAdi;
        private GroupBox groupBox2;
        private Label lblIcerdekiArac;
        private Label lblBosYer;
        private Label lblDoluluk;
        private Label lblToplamCiro;
        private TabPage tabPage4;
        private DataGridView dgvAboneler;
        private Button btnAboneEkle;
        private TextBox txtAboneSure;
        private TextBox txtAboneAd;
        private TextBox txtAbonePlaka;
        private Label label7;
        private Label label6;
        private Label label5;
        private TabPage tabPage5;
        private Button btnFiyatKaydet;
        private DataGridView dgvFiyatlar;
    }
}
