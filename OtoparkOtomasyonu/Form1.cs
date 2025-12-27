using System;
using System.Collections.Generic; // List<> için gerekli
using System.Drawing;
using System.Drawing.Printing;
using System.Windows.Forms;
using System.Linq; // LINQ işlemleri için

namespace OtoparkOtomasyonu
{
    // ARTIK MODERN BİR UI! 🚀
    // Veriler DataTable (tablo) olarak değil, Nesne Listesi (List<Object>) olarak geliyor.
    public partial class Form1 : Form
    {
        OtoparkService servis = new OtoparkService();

        // Fiş değişkenleri
        string fisPlaka = "";
        string fisTutar = "";
        string fisSure = "";

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            VerileriYukle();
        }

        // --- MERKEZİ VERİ YÖNETİMİ ---
        private void VerileriYukle()
        {
            try
            {
                // 1. Araç Tipleri (List<AracTipi> geliyor)
                var aracTipleri = servis.GetAracTipleri();
                cmbAracTipi.DataSource = aracTipleri;
                cmbAracTipi.DisplayMember = "TipAdi"; // VeritabaniModelleri.cs'deki Property adı
                cmbAracTipi.ValueMember = "Id";
                cmbAracTipi.SelectedIndex = -1;

                // 2. Boş Park Yerleri
                var bosYerlerinListesi = servis.GetBosParkYerleri();
                cmbParkYeri.DataSource = bosYerlerinListesi;
                cmbParkYeri.DisplayMember = "YerKodu";
                cmbParkYeri.ValueMember = "Id";
                cmbParkYeri.SelectedIndex = -1;

                // 3. Çıkış Yapacak (Dolu) Araçlar
                var doluAraclar = servis.GetDoluAraclar();
                cmbCikisPlaka.DataSource = doluAraclar;
                cmbCikisPlaka.DisplayMember = "Plaka";
                cmbCikisPlaka.ValueMember = "Id";
                cmbCikisPlaka.SelectedIndex = -1;

                // 4. Yönetim Gridleri
                // Grid'e liste bağlayınca otomatik olarak sütunları oluşturur.
                // İstemediğimiz sütunları (Örn: İlişkili Tablolar) gizleyebiliriz ama şimdilik kalsın.
                dgvParkYerleri.DataSource = servis.GetTumParkYerleri();
                dgvAboneler.DataSource = servis.GetAboneler();
                dgvFiyatlar.DataSource = servis.GetAracTipleri(); // Fiyat güncelleme için

                // 5. İstatistikler
                IstatistikleriGuncelle();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Yükleme Hatası: " + ex.Message);
            }
        }

        // =========================================================
        // 1. BÖLÜM: FİYAT GÜNCELLEME (EF CORE İLE) 💰
        // =========================================================
        private void btnFiyatKaydet_Click(object sender, EventArgs e)
        {
            try
            {
                dgvFiyatlar.EndEdit(); // Düzenlemeyi bitir

                // DataGridView'in kaynağı artık bir List<AracTipi>
                var liste = dgvFiyatlar.DataSource as List<AracTipi>;

                if (liste != null)
                {
                    int sayac = 0;
                    foreach (var aracTipi in liste)
                    {
                        // Her satır için servise güncelleme emri gönder
                        servis.FiyatGuncelle(aracTipi.Id, aracTipi.Fiyat);
                        sayac++;
                    }
                    MessageBox.Show($"{sayac} Fiyat güncellendi! ✅");
                    VerileriYukle();
                }
            }
            catch (Exception ex) { MessageBox.Show("Hata: " + ex.Message); }
        }

        // =========================================================
        // 2. BÖLÜM: ARAÇ GİRİŞ İŞLEMİ 🚗
        // =========================================================
        private void btnAracGiris_Click(object sender, EventArgs e)
        {
            if (txtPlaka.Text == "" || cmbAracTipi.SelectedIndex == -1 || cmbParkYeri.SelectedIndex == -1)
            { MessageBox.Show("Eksik bilgi!"); return; }

            try
            {
                // 1. Abone Kontrol (EF Core üzerinden)
                string aboneIsim = servis.AboneKontrol(txtPlaka.Text.ToUpper());

                // 2. Kayıt (Artık int id olarak gönderiyoruz, servis nesneye çeviriyor)
                int tipId = (int)cmbAracTipi.SelectedValue;
                int yerId = (int)cmbParkYeri.SelectedValue;

                servis.AracGirisYap(txtPlaka.Text.ToUpper(), tipId, yerId);

                if (aboneIsim != "") MessageBox.Show($"Hoşgeldiniz Sayın {aboneIsim}! 👋\nAbone Girişi Onaylandı.");
                else MessageBox.Show("Araç Girişi Tamamlandı! ✅");

                txtPlaka.Clear();
                VerileriYukle();
            }
            catch (Exception hata) { MessageBox.Show("Giriş Hatası: " + hata.Message); }
        }

        // =========================================================
        // 3. BÖLÜM: HESAPLAMA VE ÇIKIŞ 💸
        // =========================================================
        private void cmbCikisPlaka_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbCikisPlaka.SelectedIndex == -1 || cmbCikisPlaka.SelectedValue == null) return;

            try
            {
                // Seçilen Hareketin ID'sini al
                if (int.TryParse(cmbCikisPlaka.SelectedValue.ToString(), out int hareketId))
                {
                    // Servisten detaylı DTO (Data Transfer Object) istiyoruz
                    var detay = servis.GetHareketDetay(hareketId);

                    if (detay != null)
                    {
                        // Hesaplama Mantığı (Business Logic)
                        TimeSpan sure = DateTime.Now - detay.GirisTarihi;
                        double saat = Math.Ceiling(sure.TotalHours);
                        if (saat == 0) saat = 1;

                        decimal tutar = (decimal)saat * detay.BirimFiyat;
                        lblBilgi.Text = $"Tip: {detay.TipAdi} | Konum: {detay.YerKodu} | Süre: {saat} Saat";

                        // Abone Kontrolü
                        if (servis.AboneMi(detay.Plaka))
                        {
                            tutar = 0;
                            lblTutar.Text = "ABONE (ÜCRETSİZ) ⭐";
                            lblTutar.ForeColor = Color.Green;
                        }
                        else
                        {
                            lblTutar.Text = tutar.ToString("0.00") + " TL";
                            lblTutar.ForeColor = Color.Black;
                        }
                        btnCikisYap.Tag = tutar;
                    }
                }
            }
            catch { }
        }

        private void btnCikisYap_Click(object sender, EventArgs e)
        {
            if (cmbCikisPlaka.SelectedIndex == -1) { MessageBox.Show("Araç seçin!"); return; }
            try
            {
                int hareketId = Convert.ToInt32(cmbCikisPlaka.SelectedValue);
                decimal tutar = (btnCikisYap.Tag != null) ? (decimal)btnCikisYap.Tag : 0;

                // Fiş bilgileri
                fisPlaka = cmbCikisPlaka.Text;
                fisTutar = (tutar == 0) ? "ÜCRETSİZ (ABONE)" : tutar.ToString("C2");
                fisSure = lblBilgi.Text.Contains("Süre:") ? lblBilgi.Text.Substring(lblBilgi.Text.IndexOf("Süre:") + 5).Trim() : "1 Saat";

                // Servis ile Çıkış (EF SaveChanges kullanır)
                servis.AracCikisYap(hareketId, tutar);

                DialogResult cevap = MessageBox.Show($"Tahsilat: {tutar} TL 💸\n\nFiş yazılsın mı?", "Çıkış", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (cevap == DialogResult.Yes)
                {
                    PrintDocument pd = new PrintDocument();
                    pd.PrintPage += new PrintPageEventHandler(FisYazdir);
                    PrintPreviewDialog onizleme = new PrintPreviewDialog();
                    onizleme.Document = pd;
                    onizleme.ShowDialog();
                }

                lblTutar.Text = "0.00 TL"; lblTutar.ForeColor = Color.Black; lblBilgi.Text = "..."; btnCikisYap.Tag = null;
                VerileriYukle();
            }
            catch (Exception ex) { MessageBox.Show("Hata: " + ex.Message); }
        }

        // =========================================================
        // 4. BÖLÜM: YÖNETİM VE İSTATİSTİK
        // =========================================================

        private void IstatistikleriGuncelle()
        {
            try
            {
                // Servisteki hazır metotları kullanıyoruz
                decimal para = servis.GetToplamCiro();
                if (lblToplamCiro != null) lblToplamCiro.Text = "Kasa: " + para.ToString("C2");

                int dolu = servis.GetDoluYerSayisi();
                int bos = servis.GetBosYerSayisi();

                int kapasite = dolu + bos;
                int oran = kapasite > 0 ? (dolu * 100) / kapasite : 0;

                if (lblIcerdekiArac != null) lblIcerdekiArac.Text = "İçerideki: " + dolu;
                if (lblBosYer != null) lblBosYer.Text = "Boş: " + bos;
                if (lblDoluluk != null) lblDoluluk.Text = "Doluluk: %" + oran;
            }
            catch { }
        }

        private void btnAboneEkle_Click(object sender, EventArgs e)
        {
            if (txtAbonePlaka.Text == "" || txtAboneSure.Text == "") return;
            try
            {
                int gun = Convert.ToInt32(txtAboneSure.Text);

                // Servisteki hazır metodu çağırıyoruz
                servis.AboneEkle(txtAbonePlaka.Text.ToUpper(), txtAboneAd.Text, gun);

                MessageBox.Show("Abone Eklendi!");
                txtAbonePlaka.Clear(); txtAboneAd.Clear(); txtAboneSure.Clear();
                VerileriYukle();
            }
            catch (Exception ex) { MessageBox.Show("Hata: " + ex.Message); }
        }

        private void btnYerEkle_Click(object sender, EventArgs e)
        {
            if (txtYeniYerAdi.Text == "") return;
            servis.ParkYeriEkle(txtYeniYerAdi.Text.ToUpper());
            MessageBox.Show("Eklendi"); txtYeniYerAdi.Text = ""; VerileriYukle();
        }

        private void btnYerSil_Click(object sender, EventArgs e)
        {
            if (dgvParkYerleri.SelectedRows.Count == 0) return;

            // Grid'den seçili nesneyi al (ParkYeri sınıfı olarak)
            var seciliYer = dgvParkYerleri.CurrentRow.DataBoundItem as ParkYeri;

            if (seciliYer != null)
            {
                if (seciliYer.Durum == "DOLU") { MessageBox.Show("Dolu yer silinemez"); return; }

                if (MessageBox.Show("Silinsin mi?", "Onay", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    servis.ParkYeriSil(seciliYer.Id);
                    VerileriYukle();
                }
            }
        }

        private void btnYerDurum_Click(object sender, EventArgs e)
        {
            if (dgvParkYerleri.SelectedRows.Count == 0) return;

            var seciliYer = dgvParkYerleri.CurrentRow.DataBoundItem as ParkYeri;

            if (seciliYer != null)
            {
                if (seciliYer.Durum == "DOLU") return;
                string yeniDurum = seciliYer.Durum == "BOŞ" ? "TADİLAT" : "BOŞ";

                servis.ParkYeriDurumDegistir(seciliYer.Id, yeniDurum);
                MessageBox.Show("Durum: " + yeniDurum); VerileriYukle();
            }
        }

        private void FisYazdir(object sender, PrintPageEventArgs e)
        {
            Font baslikFont = new Font("Arial", 14, FontStyle.Bold);
            Font altBaslikFont = new Font("Arial", 10, FontStyle.Bold);
            Font icerikFont = new Font("Courier New", 10, FontStyle.Regular);
            Brush firca = Brushes.Black;
            int y = 20; int x = 20;

            e.Graphics.DrawString("OTOPARK OTOMASYONU", baslikFont, firca, x + 10, y); y += 30;
            e.Graphics.DrawString("--------------------------------------", icerikFont, firca, x, y); y += 20;
            e.Graphics.DrawString($"Tarih : {DateTime.Now}", icerikFont, firca, x, y); y += 20;
            e.Graphics.DrawString($"Plaka : {fisPlaka}", altBaslikFont, firca, x, y); y += 20;
            e.Graphics.DrawString($"Süre  : {fisSure}", icerikFont, firca, x, y); y += 20;
            e.Graphics.DrawString("--------------------------------------", icerikFont, firca, x, y); y += 20;
            e.Graphics.DrawString($"TOPLAM: {fisTutar}", baslikFont, firca, x + 20, y); y += 40;
            e.Graphics.DrawString("--------------------------------------", icerikFont, firca, x, y); y += 20;
            e.Graphics.DrawString("Teşekkür Ederiz!", icerikFont, firca, x + 50, y);
        }

        // BOŞ EVENTLER
        private void label1_Click(object sender, EventArgs e) { }
        private void tabControl2_SelectedIndexChanged(object sender, EventArgs e) { }
        private void label2_Click(object sender, EventArgs e) { }
        private void tabPage1_Click(object sender, EventArgs e) { }
        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e) { }
        private void lblTutar_Click(object sender, EventArgs e) { }
        private void txtYeniYerAdi_Click(object sender, EventArgs e) { }
        private void label4_Click(object sender, EventArgs e) { }
        private void groupBox2_Enter(object sender, EventArgs e) { }
        private void label8_Click(object sender, EventArgs e) { }
        private void label6_Click(object sender, EventArgs e) { }
        private void label7_Click(object sender, EventArgs e) { }
        private void btnFiyatKaydet_Click_1(object sender, EventArgs e) { }
    }
}