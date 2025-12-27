using System;
using System.Windows.Forms;

namespace OtoparkOtomasyonu
{
    // Kullanıcı kimlik doğrulama işlemlerini yönettiğim Arayüz (Presentation Layer) katmanım.
    public partial class LoginForm : Form
    {
        // İş mantığı ve veritabanı erişimi için oluşturduğum Servis katmanını burada çağırıyorum.
        // Veritabanı bağımlılığını (Dependency) bu nesne üzerinden yönetiyorum.
        OtoparkService servis = new OtoparkService();

        public LoginForm()
        {
            InitializeComponent();
        }

        private void LoginForm_Load(object sender, EventArgs e)
        {
            // Form başlatma işlemleri (Initialization)
        }

        // Kullanıcı 'Giriş Yap' butonuna bastığında tetiklenen ana olay.
        private void btnGiris_Click(object sender, EventArgs e)
        {
            // 1. İstemci Tarafı Doğrulama (Client-side Validation)
            // Servise gitmeden önce temel veri kontrolü yapıyorum.
            if (txtKullaniciAdi.Text == "" || txtSifre.Text == "")
            {
                MessageBox.Show("Lütfen kullanıcı adı ve şifreyi giriniz!", "Eksik Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // 2. Servis Katmanı ile İletişim (Business Logic Call)
                // UI katmanında SQL kodu yazmak yerine, doğrulama işlemini servise devrediyorum (Separation of Concerns).
                // Servis bana sadece işlemin sonucunu (true/false) dönüyor.
                bool girisBasarili = servis.GirisYap(txtKullaniciAdi.Text, txtSifre.Text);

                if (girisBasarili)
                {
                    // Kimlik doğrulama başarılı ise kullanıcıyı bilgilendir ve ana panele yönlendir.
                    MessageBox.Show("Giriş Başarılı! Hoşgeldiniz.", "Sistem", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // Ana Operasyon Formunu (Dashboard) instance alıp gösteriyorum.
                    Form1 anaEkran = new Form1();
                    anaEkran.Show();

                    // Güvenlik gereği giriş ekranını kullanıcıdan gizliyorum.
                    this.Hide();
                }
                else
                {
                    // Yetkisiz giriş denemesi durumunda kullanıcıya geri bildirim.
                    MessageBox.Show("Hatalı Kullanıcı Adı veya Şifre!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception hata)
            {
                // Veritabanı bağlantısı veya sunucu kaynaklı hataları yakalayıp logluyorum (Exception Handling).
                MessageBox.Show("Sistem Hatası: " + hata.Message);
            }
        }

        // Arayüz tasarım aşamasında oluşturulan event stub'ları (Stabilite için korunmuştur).
        private void label1_Click(object sender, EventArgs e) { }
    }
}