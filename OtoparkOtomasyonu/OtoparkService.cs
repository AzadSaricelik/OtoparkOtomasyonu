using System;
using System.Collections.Generic;
using System.Linq; 
using Microsoft.EntityFrameworkCore;

namespace OtoparkOtomasyonu
{

    // Veritabanı işlemlerini nesne yönelimli olarak yönettiğim servis katmanım.
    public class OtoparkService
    {
        // --- GİRİŞ KONTROLÜ  ---
        public bool GirisYap(string kadi, string sifre)
        {
            // Context nesnesini 'using' ile açıyorum ki iş bitince bellekten silinsin.
            using (var db = new OtoparkContext())
            {
                // SQL: SELECT COUNT(*) FROM... yerine
                // LINQ: Any() metodu "Böyle bir kayıt var mı?" kontrolü yapar.
                return db.Kullanicilar.Any(x => x.KullaniciAdi == kadi && x.Sifre == sifre);
            }
        }

        // --- VERİ LİSTELEME METOTLARI (SELECT) ---
        // Artık eski usül 'DataTable' değil, modern 'List<Nesne>' döndürüyoruz.

        public List<AracTipi> GetAracTipleri()
        {
            using (var db = new OtoparkContext())
            {
                // Veritabanındaki araç tiplerini ID sırasına göre çekip listeliyorum.
                return db.AracTipleri.OrderBy(x => x.Id).ToList();
            }
        }

        public List<ParkYeri> GetBosParkYerleri()
        {
            using (var db = new OtoparkContext())
            {
                // WHERE koşulunu Lambda İfadesi (x => ...) ile yazıyorum.
                return db.ParkYerleri.Where(x => x.Durum == "BOŞ").OrderBy(x => x.YerKodu).ToList();
            }
        }

        public List<ParkYeri> GetTumParkYerleri()
        {
            using (var db = new OtoparkContext())
            {
                return db.ParkYerleri.OrderBy(x => x.Id).ToList();
            }
        }

        public List<Hareket> GetDoluAraclar()
        {
            using (var db = new OtoparkContext())
            {
                // Çıkış tarihi 'null' olanlar hala içeridedir.
                return db.Hareketler.Where(x => x.CikisTarihi == null).ToList();
            }
        }

        public List<Abone> GetAboneler()
        {
            using (var db = new OtoparkContext())
            {
                return db.Aboneler.OrderByDescending(x => x.Id).ToList();
            }
        }

        // --- İŞLEM METOTLARI (INSERT / UPDATE) ---

        public void AracGirisYap(string plaka, int tipId, int parkYeriId)
        {
            using (var db = new OtoparkContext())
            {
                // 1. Yeni bir Hareket nesnesi (Entity) oluşturuyorum.
                var yeniHareket = new Hareket
                {
                    Plaka = plaka,
                    AracTipId = tipId,
                    ParkYeriId = parkYeriId,
                    GirisTarihi = DateTime.Now // Giriş saati şu an
                };

                // Entity Framework'e "Bunu ekle" diyorum.
                db.Hareketler.Add(yeniHareket);

                // 2. Park Yerini bulup durumunu güncelliyorum.
                var parkYeri = db.ParkYerleri.FirstOrDefault(x => x.Id == parkYeriId);
                if (parkYeri != null)
                {
                    parkYeri.Durum = "DOLU";
                }

                // SaveChanges çağrıldığında EF Core tüm işlemleri tek bir Transaction içinde yapar.
                db.SaveChanges();
            }
        }

        public void AracCikisYap(int hareketId, decimal ucret)
        {
            using (var db = new OtoparkContext())
            {
                // 1. Çıkış yapacak hareketi bul
                var hareket = db.Hareketler.FirstOrDefault(x => x.Id == hareketId);
                if (hareket != null)
                {
                    hareket.CikisTarihi = DateTime.Now;
                    hareket.Ucret = ucret;
                    hareket.IslemBittiMi = true;

                    // 2. Park yerini bul ve BOŞA çıkart
                    var parkYeri = db.ParkYerleri.FirstOrDefault(x => x.Id == hareket.ParkYeriId);
                    if (parkYeri != null)
                    {
                        parkYeri.Durum = "BOŞ";
                    }

                    db.SaveChanges(); // Veritabanına işle
                }
            }
        }

        // --- ABONE İŞLEMLERİ ---

        public string AboneKontrol(string plaka)
        {
            using (var db = new OtoparkContext())
            {
                // İlk eşleşen aboneyi bul, yoksa null döner.
                var abone = db.Aboneler.FirstOrDefault(x => x.Plaka == plaka && x.BitisTarihi >= DateTime.Now);
                return abone != null ? abone.AdSoyad : "";
            }
        }

        public bool AboneMi(string plaka)
        {
            using (var db = new OtoparkContext())
            {
                // Any() true/false döner
                return db.Aboneler.Any(x => x.Plaka == plaka && x.BitisTarihi >= DateTime.Now);
            }
        }

        public void AboneEkle(string plaka, string adSoyad, int gun)
        {
            using (var db = new OtoparkContext())
            {
                var yeniAbone = new Abone
                {
                    Plaka = plaka,
                    AdSoyad = adSoyad,
                    KayitTarihi = DateTime.Now,
                    BitisTarihi = DateTime.Now.AddDays(gun)
                };
                db.Aboneler.Add(yeniAbone);
                db.SaveChanges();
            }
        }

        // --- YÖNETİM VE İSTATİSTİK METOTLARI ---

        public void FiyatGuncelle(int id, decimal yeniFiyat)
        {
            using (var db = new OtoparkContext())
            {
                var tip = db.AracTipleri.Find(id);
                if (tip != null)
                {
                    tip.Fiyat = yeniFiyat;
                    db.SaveChanges();
                }
            }
        }

        public void ParkYeriEkle(string kod)
        {
            using (var db = new OtoparkContext())
            {
                db.ParkYerleri.Add(new ParkYeri { YerKodu = kod, Durum = "BOŞ" });
                db.SaveChanges();
            }
        }

        public void ParkYeriSil(int id)
        {
            using (var db = new OtoparkContext())
            {
                var yer = db.ParkYerleri.Find(id);
                if (yer != null)
                {
                    db.ParkYerleri.Remove(yer);
                    db.SaveChanges();
                }
            }
        }

        public void ParkYeriDurumDegistir(int id, string yeniDurum)
        {
            using (var db = new OtoparkContext())
            {
                var yer = db.ParkYerleri.Find(id);
                if (yer != null)
                {
                    yer.Durum = yeniDurum;
                    db.SaveChanges();
                }
            }
        }

        // Çıkış ekranında hesaplama yapmak için detaylı veri getiren metot (JOIN işlemini burada yapıyoruz)
        public HareketDetayDto GetHareketDetay(int hareketId)
        {
            using (var db = new OtoparkContext())
            {
                // LINQ Join İşlemi
                // Hareketler tablosunu Araç Tipleri ve Park Yerleri ile birleştiriyoruz.
                var kayit = (from h in db.Hareketler
                             join t in db.AracTipleri on h.AracTipId equals t.Id
                             join p in db.ParkYerleri on h.ParkYeriId equals p.Id
                             where h.Id == hareketId
                             select new HareketDetayDto
                             {
                                 Plaka = h.Plaka,
                                 GirisTarihi = h.GirisTarihi,
                                 TipAdi = t.TipAdi,
                                 BirimFiyat = t.Fiyat,
                                 YerKodu = p.YerKodu
                             }).FirstOrDefault();

                return kayit;
            }
        }

        // İstatistikler için yardımcı metotlar (Aggregation)
        public decimal GetToplamCiro()
        {
            using (var db = new OtoparkContext())
            {
                // Null ise 0 kabul et (Coalesce mantığı)
                return db.Hareketler.Sum(x => x.Ucret ?? 0);
            }
        }

        public int GetDoluYerSayisi()
        {
            using (var db = new OtoparkContext())
            {
                return db.ParkYerleri.Count(x => x.Durum == "DOLU");
            }
        }

        public int GetBosYerSayisi()
        {
            using (var db = new OtoparkContext())
            {
                return db.ParkYerleri.Count(x => x.Durum == "BOŞ");
            }
        }
    }

    // Veri taşımak için basit bir sınıf (DTO - Data Transfer Object)
    // Bunu Form1'de hesaplama yaparken kullanacağız.
    public class HareketDetayDto
    {
        public string Plaka { get; set; }
        public DateTime GirisTarihi { get; set; }
        public string TipAdi { get; set; }
        public decimal BirimFiyat { get; set; }
        public string YerKodu { get; set; }
    }
}