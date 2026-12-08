using System;
using System.Collections.Generic;

namespace AkilliEvSistemi
{
    // 2. Bildirim gönderme davranışını temsil eden arayüz
    interface IBildirimServisi
    {
        void BildirimGonder(string mesaj);
    }

    // 3. Bildirimleri konsola yazdıran sınıf
    class KonsolBildirimServisi : IBildirimServisi
    {
        public void BildirimGonder(string mesaj)
        {
            Console.WriteLine($"[BİLDİRİM] {mesaj}");
        }
    }

    // Lamba ve klima için ortak ayarlanabilirlik arayüzü
    interface IAyarlanabilir
    {
        bool Ayarla(int yeniDeger);
    }

    // Bütün cihazların ortak özelliklerini taşıyan soyut (abstract) sınıf
    abstract class Cihaz
    {
        public int Kimlik { get; private set; }
        public string Ad { get; private set; }
        public bool AcikMi { get; private set; }

        protected Cihaz(int kimlik, string ad)
        {
            Kimlik = kimlik;
            Ad = ad;
            AcikMi = false;
        }

        // İşlem başarılıysa true, zaten açıksa false döner (bildirim kontrolü için)
        public bool Ac()
        {
            if (AcikMi)
            {
                Console.WriteLine($"{Ad} zaten açık durumda.");
                return false;
            }

            AcikMi = true;
            return true;
        }

        // İşlem başarılıysa true, zaten kapalıysa false döner
        public bool Kapat()
        {
            if (!AcikMi)
            {
                Console.WriteLine($"{Ad} zaten kapalı durumda.");
                return false;
            }

            AcikMi = false;
            return true;
        }

        public abstract void BilgileriGoster();
    }

    // 8. Lamba sınıfı yalnızca kendi durum ve davranışlarını yönetir (bildirimle ilgilenmez)
    class Lamba : Cihaz, IAyarlanabilir
    {
        public int Parlaklik { get; private set; }

        public Lamba(int kimlik, string ad) : base(kimlik, ad)
        {
            Parlaklik = 50;
        }

        public bool Ayarla(int yeniDeger)
        {
            if (!AcikMi)
            {
                Console.WriteLine("Hata: Kapalı bir lambanın parlaklığı ayarlanamaz.");
                return false;
            }

            if (yeniDeger < 1 || yeniDeger > 100)
            {
                Console.WriteLine($"Hata: Parlaklık 1 ile 100 arasında olmalıdır. Mevcut değer (%{Parlaklik}) korundu.");
                return false;
            }

            Parlaklik = yeniDeger;
            return true;
        }

        public override void BilgileriGoster()
        {
            string durum = AcikMi ? "Açık" : "Kapalı";
            Console.WriteLine($"Kimlik: {Kimlik} | Ad: {Ad} | Tür: Lamba | Durum: {durum} | Parlaklık: %{Parlaklik}");
        }
    }

    // 8. Klima sınıfı yalnızca kendi durum ve davranışlarını yönetir
    class Klima : Cihaz, IAyarlanabilir
    {
        public int HedefSicaklik { get; private set; }

        public Klima(int kimlik, string ad) : base(kimlik, ad)
        {
            HedefSicaklik = 24;
        }

        public bool Ayarla(int yeniDeger)
        {
            if (!AcikMi)
            {
                Console.WriteLine("Hata: Kapalı bir klimanın sıcaklığı ayarlanamaz.");
                return false;
            }

            if (yeniDeger < 16 || yeniDeger > 30)
            {
                Console.WriteLine($"Hata: Hedef sıcaklık 16 ile 30 °C arasında olmalıdır. Mevcut değer ({HedefSicaklik} °C) korundu.");
                return false;
            }

            HedefSicaklik = yeniDeger;
            return true;
        }

        public override void BilgileriGoster()
        {
            string durum = AcikMi ? "Açık" : "Kapalı";
            Console.WriteLine($"Kimlik: {Kimlik} | Ad: {Ad} | Tür: Klima | Durum: {durum} | Hedef Sıcaklık: {HedefSicaklik} °C");
        }
    }

    // 8. Güvenlik Sistemi sınıfı (IAyarlanabilir arayüzünü kullanmaz, bildirimle ilgilenmez)
    class GuvenlikSistemi : Cihaz
    {
        public GuvenlikSistemi(int kimlik, string ad) : base(kimlik, ad)
        {
        }

        public override void BilgileriGoster()
        {
            string durum = AcikMi ? "Açık" : "Kapalı";
            Console.WriteLine($"Kimlik: {Kimlik} | Ad: {Ad} | Tür: Güvenlik Sistemi | Durum: {durum}");
        }
    }

    // 4, 5, 6, 7, 10. Cihaz listesini ve işlemlerini yöneten sınıf
    class CihazYoneticisi
    {
        private readonly List<Cihaz> _cihazlar;
        private readonly IBildirimServisi _bildirimServisi;

        // 6. Bildirim servisi dışarıdan constructor ile enjekte edilir (Dependency Injection)
        public CihazYoneticisi(IBildirimServisi bildirimServisi)
        {
            _bildirimServisi = bildirimServisi ?? throw new ArgumentNullException(nameof(bildirimServisi));
            _cihazlar = new List<Cihaz>
            {
                new Lamba(1, "Salon Lambası"),
                new Klima(2, "Oturma Odası Kliması"),
                new GuvenlikSistemi(3, "Ana Kapı Alarmı")
            };
        }

        public Cihaz CihazBul(int kimlik)
        {
            foreach (Cihaz cihaz in _cihazlar)
            {
                if (cihaz.Kimlik == kimlik)
                    return cihaz;
            }
            return null;
        }

        public void CihazlariListele()
        {
            if (_cihazlar.Count == 0)
            {
                Console.WriteLine("Sistemde kayıtlı cihaz bulunmamaktadır.");
                return;
            }

            Console.WriteLine("--- Kayıtlı Cihazlar ---");
            foreach (Cihaz cihaz in _cihazlar)
            {
                cihaz.BilgileriGoster();
            }
        }

        public void CihazEkle(Cihaz yeniCihaz)
        {
            if (CihazBul(yeniCihaz.Kimlik) != null)
            {
                Console.WriteLine("Hata: Bu kimliğe sahip bir cihaz zaten mevcut!");
                return;
            }

            _cihazlar.Add(yeniCihaz);
            _bildirimServisi.BildirimGonder($"{yeniCihaz.Ad} sisteme eklendi (Başlangıç durumu: Kapalı).");
        }

        public void CihazAc(int kimlik)
        {
            Cihaz hedefCihaz = CihazBul(kimlik);
            if (hedefCihaz == null)
            {
                Console.WriteLine("Hata: Bu kimliğe sahip bir cihaz bulunamadı!");
                return;
            }

            if (hedefCihaz.Ac())
            {
                _bildirimServisi.BildirimGonder($"{hedefCihaz.Ad} açıldı.");
            }
        }

        public void CihazKapat(int kimlik)
        {
            Cihaz hedefCihaz = CihazBul(kimlik);
            if (hedefCihaz == null)
            {
                Console.WriteLine("Hata: Bu kimliğe sahip bir cihaz bulunamadı!");
                return;
            }

            if (hedefCihaz.Kapat())
            {
                _bildirimServisi.BildirimGonder($"{hedefCihaz.Ad} kapatıldı.");
            }
        }

        public void CihazAyarla(int kimlik, int yeniDeger)
        {
            Cihaz hedefCihaz = CihazBul(kimlik);
            if (hedefCihaz == null)
            {
                Console.WriteLine("Hata: Bu kimliğe sahip bir cihaz bulunamadı!");
                return;
            }

            if (!(hedefCihaz is IAyarlanabilir ayarlanabilirCihaz))
            {
                Console.WriteLine($"'{hedefCihaz.Ad}' ayarlanabilir bir cihaz değildir.");
                return;
            }

            if (ayarlanabilirCihaz.Ayarla(yeniDeger))
            {
                if (hedefCihaz is Lamba lamba)
                {
                    _bildirimServisi.BildirimGonder($"{lamba.Ad} parlaklığı %{lamba.Parlaklik} olarak ayarlandı.");
                }
                else if (hedefCihaz is Klima klima)
                {
                    _bildirimServisi.BildirimGonder($"{klima.Ad} {klima.HedefSicaklik} dereceye ayarlandı.");
                }
            }
        }
    }

    // Program sınıfı artık yalnızca menü ve kullanıcı etkileşiminden sorumludur
    class Program
    {
        static void Main(string[] args)
        {
            IBildirimServisi bildirimServisi = new KonsolBildirimServisi();
            CihazYoneticisi yonetici = new CihazYoneticisi(bildirimServisi);

            bool devam = true;

            while (devam)
            {
                Console.WriteLine("\n--- AKILLI EV CİHAZ YÖNETİMİ ---");
                Console.WriteLine("1 - Cihazları Listele");
                Console.WriteLine("2 - Yeni Cihaz Ekle");
                Console.WriteLine("3 - Cihaz Aç");
                Console.WriteLine("4 - Cihaz Kapat");
                Console.WriteLine("5 - Cihaz Ayarla");
                Console.WriteLine("0 - Çıkış");
                Console.Write("Seçiminiz: ");

                string secim = Console.ReadLine();
                Console.WriteLine();

                switch (secim)
                {
                    case "1":
                        yonetici.CihazlariListele();
                        break;
                    case "2":
                        YeniCihazEkleMenusu(yonetici);
                        break;
                    case "3":
                        CihazDurumMenusu(yonetici, acilsinMi: true);
                        break;
                    case "4":
                        CihazDurumMenusu(yonetici, acilsinMi: false);
                        break;
                    case "5":
                        CihazAyarlaMenusu(yonetici);
                        break;
                    case "0":
                        devam = false;
                        Console.WriteLine("Sistemden çıkılıyor...");
                        break;
                    default:
                        Console.WriteLine("Geçersiz seçim! Lütfen menüdeki bir numarayı giriniz.");
                        break;
                }
            }
        }

        static void YeniCihazEkleMenusu(CihazYoneticisi yonetici)
        {
            Console.Write("Cihaz Kimliği (Sayı): ");
            if (!int.TryParse(Console.ReadLine(), out int kimlik))
            {
                Console.WriteLine("Hata: Geçerli bir sayısal kimlik giriniz.");
                return;
            }

            if (yonetici.CihazBul(kimlik) != null)
            {
                Console.WriteLine("Hata: Bu kimliğe sahip bir cihaz zaten mevcut!");
                return;
            }

            Console.Write("Cihaz Adı: ");
            string ad = Console.ReadLine();

            Console.WriteLine("Cihaz Türü Seçiniz: (1: Lamba, 2: Klima, 3: Güvenlik Sistemi)");
            Console.Write("Tür: ");
            string turSecimi = Console.ReadLine();

            Cihaz yeniCihaz = null;
            switch (turSecimi)
            {
                case "1":
                    yeniCihaz = new Lamba(kimlik, ad);
                    break;
                case "2":
                    yeniCihaz = new Klima(kimlik, ad);
                    break;
                case "3":
                    yeniCihaz = new GuvenlikSistemi(kimlik, ad);
                    break;
                default:
                    Console.WriteLine("Hata: Geçersiz cihaz türü seçimi.");
                    return;
            }

            yonetici.CihazEkle(yeniCihaz);
        }

        static void CihazDurumMenusu(CihazYoneticisi yonetici, bool acilsinMi)
        {
            Console.Write("İşlem yapılacak cihazın kimliğini giriniz: ");
            if (!int.TryParse(Console.ReadLine(), out int kimlik))
            {
                Console.WriteLine("Hata: Geçerli bir kimlik giriniz.");
                return;
            }

            if (acilsinMi)
                yonetici.CihazAc(kimlik);
            else
                yonetici.CihazKapat(kimlik);
        }

        static void CihazAyarlaMenusu(CihazYoneticisi yonetici)
        {
            Console.Write("Ayarlanacak cihazın kimliğini giriniz: ");
            if (!int.TryParse(Console.ReadLine(), out int kimlik))
            {
                Console.WriteLine("Hata: Geçerli bir kimlik giriniz.");
                return;
            }

            Cihaz hedefCihaz = yonetici.CihazBul(kimlik);
            if (hedefCihaz == null)
            {
                Console.WriteLine("Hata: Bu kimliğe sahip bir cihaz bulunamadı!");
                return;
            }

            if (!(hedefCihaz is IAyarlanabilir))
            {
                Console.WriteLine($"'{hedefCihaz.Ad}' ayarlanabilir bir cihaz değildir.");
                return;
            }

            if (!hedefCihaz.AcikMi)
            {
                Console.WriteLine($"Hata: '{hedefCihaz.Ad}' şu anda kapalı. Ayar yapabilmek için önce cihazı açmalısınız.");
                return;
            }

            if (hedefCihaz is Lamba)
            {
                Console.Write("Yeni parlaklık değerini giriniz (1-100): ");
            }
            else if (hedefCihaz is Klima)
            {
                Console.Write("Yeni hedef sıcaklık değerini giriniz (16-30 °C): ");
            }

            if (!int.TryParse(Console.ReadLine(), out int yeniDeger))
            {
                Console.WriteLine("Hata: Geçerli bir sayısal değer giriniz. Mevcut ayar korundu.");
                return;
            }

            yonetici.CihazAyarla(kimlik, yeniDeger);
        }
    }
}
