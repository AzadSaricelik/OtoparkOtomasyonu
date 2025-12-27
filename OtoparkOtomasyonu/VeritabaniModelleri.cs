using Microsoft.EntityFrameworkCore;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema; // Bu kütüphane Identity ayarı için şart
using System.Collections.Generic;

namespace OtoparkOtomasyonu
{
    // ==========================================
    // VERİTABANI BAĞLANTISI VE AYARLARI (CONTEXT)
    // ==========================================
    public class OtoparkContext : DbContext
    {
        // Tablolarımızın C# tarafındaki karşılıkları
        public DbSet<Kullanici> Kullanicilar { get; set; }
        public DbSet<AracTipi> AracTipleri { get; set; }
        public DbSet<ParkYeri> ParkYerleri { get; set; }
        public DbSet<Abone> Aboneler { get; set; }
        public DbSet<Hareket> Hareketler { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            // PostgreSQL Bağlantı Adresimiz
            optionsBuilder.UseNpgsql("Host=localhost;Username=postgres;Password=****;Database=OtoparkDB");
        }
    }

    // ==========================================
    // TABLO MODELLERİ (ENTITIES)
    // ==========================================

    [Table("kullanicilar")]
    public class Kullanici
    {
        [Key]
        [Column("id")]
        // BU SATIR ÇOK ÖNEMLİ: ID'yi veritabanı otomatik versin diyoruz
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Column("kullanici_adi")]
        public string KullaniciAdi { get; set; }

        [Column("sifre")]
        public string Sifre { get; set; }
    }

    [Table("arac_tipleri")]
    public class AracTipi
    {
        [Key]
        [Column("id")]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Column("tip_adi")]
        public string TipAdi { get; set; }

        [Column("fiyat")]
        public decimal Fiyat { get; set; }
    }

    [Table("park_yerleri")]
    public class ParkYeri
    {
        [Key]
        [Column("id")]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Column("yer_kodu")]
        public string YerKodu { get; set; }

        [Column("durum")]
        public string Durum { get; set; } // 'BOŞ', 'DOLU'
    }

    [Table("aboneler")]
    public class Abone
    {
        [Key]
        [Column("id")]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Column("plaka")]
        public string Plaka { get; set; }

        [Column("ad_soyad")]
        public string AdSoyad { get; set; }

        [Column("kayit_tarihi")]
        public DateTime KayitTarihi { get; set; }

        [Column("abonelik_bitis_tarihi")]
        public DateTime BitisTarihi { get; set; }
    }

    [Table("hareketler")]
    public class Hareket
    {
        [Key]
        [Column("id")]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Column("plaka")]
        public string Plaka { get; set; }

        [Column("giris_tarihi")]
        public DateTime GirisTarihi { get; set; } = DateTime.Now;

        [Column("cikis_tarihi")]
        public DateTime? CikisTarihi { get; set; } // Boş olabilir (Nullable)

        [Column("ucret")]
        public decimal? Ucret { get; set; } // Boş olabilir

        [Column("islem_bitti_mi")]
        public bool IslemBittiMi { get; set; } = false;

        // İLİŞKİLER (Foreign Keys)
        [Column("arac_tip_id")]
        public int AracTipId { get; set; }

        [ForeignKey("AracTipId")]
        public virtual AracTipi AracTipi { get; set; } // Join işlemi için

        [Column("park_yeri_id")]
        public int ParkYeriId { get; set; }

        [ForeignKey("ParkYeriId")]
        public virtual ParkYeri ParkYeri { get; set; } // Join işlemi için
    }
}