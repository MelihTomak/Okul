using System;
using System.Collections.Generic;

namespace AkilliEvSistemi
{
    // 7. Lamba ve klima için ortak ayarlanabilirlik arayüzü
    interface IAyarlanabilir
    {
        void Ayarla(int yeniDeger);
    }

    // 2. Bütün cihazların ortak özelliklerini taşıyan soyut (abstract) sınıf
    abstract class Cihaz
    {
        public int Kimlik { get; private set; }
        public string Ad { get; private set; }
        public bool AcikMi { get; private set; }

        // 4. Yeni oluşturulan bütün cihazlar kapalı başlar
        protected Cihaz(int kimlik, string ad)
        {
            Kimlik = kimlik;
            Ad = ad;
            AcikMi = false;
        }

        public void Ac()
        {
            if (AcikMi)
            {
                Console.WriteLine($"{Ad} zaten açık durumda.");
            }
            else
            {
                AcikMi = true;
                Console.WriteLine($"{Ad} açıldı.");
            }
        }

        public void Kapat()
        {
            if (!AcikMi)
            {
                Console.WriteLine($"{Ad} zaten kapalı durumda.");
            }
            else
            {
                AcikMi = false;
                Console.WriteLine($"{Ad} kapatıldı.");
            }
        }

        // Her alt sınıf kendi bilgilerini gösterecek şekilde bu metodu uygular
        public abstract void BilgileriGoster();
    }

    // 3 & 5. Lamba sınıfı (Cihaz'dan türer ve IAyarlanabilir arayüzünü uygular)
    class Lamba : Cihaz, IAyarlanabilir
    {
        public int Parlaklik { get; private set; }

        public Lamba(int kimlik, string ad) : base(kimlik, ad)
        {
            Parlaklik = 50; // Başlangıç değeri %50
        }

        public void Ayarla(int yeniDeger)
        {
            if (!AcikMi)
            {
                Console.WriteLine("Hata: Kapalı bir lambanın parlaklığı ayarlanamaz.");
                return;
            }

            if (yeniDeger < 1 || yeniDeger > 100)
            {
                Console.WriteLine($"Hata: Parlaklık 1 ile 100 arasında olmalıdır. Mevcut değer (%{Parlaklik}) korundu.");
                return;
            }

            Parlaklik = yeniDeger;
            Console.WriteLine($"{Ad} parlaklığı %{Parlaklik} olarak ayarlandı.");
        }

        public override void BilgileriGoster()
        {
            string durum = AcikMi ? "Açık" : "Kapalı";
            Console.WriteLine($"Kimlik: {Kimlik} | Ad: {Ad} | Tür: Lamba | Durum: {durum} | Parlaklık: %{Parlaklik}");
        }
    }

    // 3 & 6. Klima sınıfı (Cihaz'dan türer ve IAyarlanabilir arayüzünü uygular)
    class Klima : Cihaz, IAyarlanabilir
    {
        public int HedefSicaklik { get; private set; }

        public Klima(int kimlik, string ad) : base(kimlik, ad)
        {
            HedefSicaklik = 24; // Başlangıç değeri 24 °C
        }

        public void Ayarla(int yeniDeger)
        {
            if (!AcikMi)
            {
                Console.WriteLine("Hata: Kapalı bir klimanın sıcaklığı ayarlanamaz.");
                return;
            }

            if (yeniDeger < 16 || yeniDeger > 30)
            {
                Console.WriteLine($"Hata: Hedef sıcaklık 16 ile 30 °C arasında olmalıdır. Mevcut değer ({HedefSicaklik} °C) korundu.");
                return;
            }

            HedefSicaklik = yeniDeger;
            Console.WriteLine($"{Ad} hedef sıcaklığı {HedefSicaklik} °C olarak ayarlandı.");
        }

        public override void BilgileriGoster()
        {
            string durum = AcikMi ? "Açık" : "Kapalı";
            Console.WriteLine($"Kimlik: {Kimlik} | Ad: {Ad} | Tür: Klima | Durum: {durum} | Hedef Sıcaklık: {HedefSicaklik} °C");
        }
    }

    // 3 & 7. Güvenlik Sistemi sınıfı (IAyarlanabilir arayüzünü KULLANMAZ)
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

    class Program
    {
        static void Main(string[] args)
        {
            List<Cihaz> cihazlar = new List<Cihaz>
            {
                new Lamba(1, "Salon Lambası"),
                new Klima(2, "Oturma Odası Kliması"),
                new GuvenlikSistemi(3, "Ana Kapı Alarmı")
            };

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
                        CihazlariListele(cihazlar);
                        break;
                    case "2":
                        YeniCihazEkle(cihazlar);
                        break;
                    case "3":
                        CihazDurumDegistir(cihazlar, acilsinMi: true);
                        break;
                    case "4":
                        CihazDurumDegistir(cihazlar, acilsinMi: false);
                        break;
                    case "5":
                        CihazAyarla(cihazlar);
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

        static void CihazlariListele(List<Cihaz> cihazlar)
        {
            if (cihazlar.Count == 0)
            {
                Console.WriteLine("Sistemde kayıtlı cihaz bulunmamaktadır.");
                return;
            }

            Console.WriteLine("--- Kayıtlı Cihazlar ---");
            foreach (Cihaz cihaz in cihazlar)
            {
                cihaz.BilgileriGoster();
            }
        }

        static void YeniCihazEkle(List<Cihaz> cihazlar)
        {
            Console.Write("Cihaz Kimliği (Sayı): ");
            if (!int.TryParse(Console.ReadLine(), out int kimlik))
            {
                Console.WriteLine("Hata: Geçerli bir sayısal kimlik giriniz.");
                return;
            }

            if (CihazBul(cihazlar, kimlik) != null)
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

            cihazlar.Add(yeniCihaz);
            Console.WriteLine($"'{ad}' sisteme başarıyla eklendi (Başlangıç durumu: Kapalı).");
        }

        static void CihazDurumDegistir(List<Cihaz> cihazlar, bool acilsinMi)
        {
            Console.Write("İşlem yapılacak cihazın kimliğini giriniz: ");
            if (!int.TryParse(Console.ReadLine(), out int kimlik))
            {
                Console.WriteLine("Hata: Geçerli bir kimlik giriniz.");
                return;
            }

            Cihaz hedefCihaz = CihazBul(cihazlar, kimlik);
            if (hedefCihaz == null)
            {
                Console.WriteLine("Hata: Bu kimliğe sahip bir cihaz bulunamadı!");
                return;
            }

            if (acilsinMi)
                hedefCihaz.Ac();
            else
                hedefCihaz.Kapat();
        }

        // 8, 9, 10. Cihaz ayarlama işlemi
        static void CihazAyarla(List<Cihaz> cihazlar)
        {
            Console.Write("Ayarlanacak cihazın kimliğini giriniz: ");
            if (!int.TryParse(Console.ReadLine(), out int kimlik))
            {
                Console.WriteLine("Hata: Geçerli bir kimlik giriniz.");
                return;
            }

            Cihaz hedefCihaz = CihazBul(cihazlar, kimlik);
            if (hedefCihaz == null)
            {
                Console.WriteLine("Hata: Bu kimliğe sahip bir cihaz bulunamadı!");
                return;
            }

            // Güvenlik sistemi gibi ayarlanabilir olmayan cihaz kontrolü
            if (!(hedefCihaz is IAyarlanabilir ayarlanabilirCihaz))
            {
                Console.WriteLine($"'{hedefCihaz.Ad}' ayarlanabilir bir cihaz değildir.");
                return;
            }

            // Kapalı cihaz kontrolü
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

            ayarlanabilirCihaz.Ayarla(yeniDeger);
        }

        static Cihaz CihazBul(List<Cihaz> cihazlar, int kimlik)
        {
            foreach (Cihaz cihaz in cihazlar)
            {
                if (cihaz.Kimlik == kimlik)
                    return cihaz;
            }
            return null;
        }
    }
}