using System;
using System.Collections.Generic;

namespace AkilliEvSistemi
{
    // 1. Cihaz türlerini temsil eden enum
    enum CihazTuru
    {
        Lamba = 1,
        Klima = 2,
        GuvenlikSistemi = 3
    }

    // 2. Cihaz sınıfı
    class Cihaz
    {
        // 3. Cihaz özellikleri
        public int Kimlik { get; private set; }
        public string Ad { get; private set; }
        public CihazTuru Tur { get; private set; }
        public bool AcikMi { get; private set; }

        // 4. Constructor (Yeni cihaz başlangıçta kapalı olur)
        public Cihaz(int kimlik, string ad, CihazTuru tur)
        {
            Kimlik = kimlik;
            Ad = ad;
            Tur = tur;
            AcikMi = false;
        }

        // 5. Açma ve kapatma metotları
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

        // 6. Cihaz bilgilerini ekrana yazdıran metot
        public void BilgileriGoster()
        {
            string durum = AcikMi ? "Açık" : "Kapalı";
            Console.WriteLine($"Kimlik: {Kimlik} | Ad: {Ad} | Tür: {Tur} | Durum: {durum}");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            // 7. Cihazların List<Cihaz> içinde saklanması ve başlangıç verileri
            List<Cihaz> cihazlar = new List<Cihaz>
            {
                new Cihaz(1, "Salon Lambası", CihazTuru.Lamba),
                new Cihaz(2, "Oturma Odası Kliması", CihazTuru.Klima),
                new Cihaz(3, "Ana Kapı Alarmı", CihazTuru.GuvenlikSistemi)
            };

            bool devam = true;

            // 8. Kullanıcı menüsü
            while (devam)
            {
                Console.WriteLine("\n--- AKILLI EV CİHAZ YÖNETİMİ ---");
                Console.WriteLine("1. Cihazları Listele");
                Console.WriteLine("2. Yeni Cihaz Ekle");
                Console.WriteLine("3. Cihaz Aç");
                Console.WriteLine("4. Cihaz Kapat");
                Console.WriteLine("0. Çıkış");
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

            // 9. Aynı kimliğe sahip iki cihazın eklenmesini engelleme
            if (CihazBul(cihazlar, kimlik) != null)
            {
                Console.WriteLine("Hata: Bu kimliğe sahip bir cihaz zaten mevcut!");
                return;
            }

            Console.Write("Cihaz Adı: ");
            string ad = Console.ReadLine();

            Console.WriteLine("Cihaz Türü Seçiniz: (1: Lamba, 2: Klima, 3: GuvenlikSistemi)");
            Console.Write("Tür: ");
            if (!int.TryParse(Console.ReadLine(), out int turSecimi) || !Enum.IsDefined(typeof(CihazTuru), turSecimi))
            {
                Console.WriteLine("Hata: Geçersiz cihaz türü seçimi.");
                return;
            }

            CihazTuru tur = (CihazTuru)turSecimi;
            cihazlar.Add(new Cihaz(kimlik, ad, tur));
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

            // 10. Olmayan bir cihaz üzerinde işlem yapılmaya çalışıldığında hata mesajı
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