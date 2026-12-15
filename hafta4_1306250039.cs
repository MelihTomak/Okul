using System;
using System.Collections.Generic;
using System.IO;

namespace AkilliEvSistemi
{
    /*
    1. BÖLÜM: ARAYÜZLER (INTERFACES)
    Bildirim, dosya kaydı, cihaz ayarlama ve otomasyon senaryoları için
    ortak sözleşmeler burada tanımlanır (SOLID: ISP, OCP, DIP).
    */

    /* Bildirim gönderme davranışını temsil eden arayüz */
    interface IBildirimServisi
    {
        void BildirimGonder(string mesaj);
    }

    /*
    İşlem geçmişini kalıcı olarak kaydetme ve okuma davranışını soyutlar.
    CihazYoneticisi doğrudan dosya sistemine değil bu arayüze bağımlıdır.
    */
    interface IKayitServisi
    {
        void Kaydet(string islemMesaji);
        string GecmisiOku();
    }

    /* Lamba ve klima gibi sayısal ayarı yapılabilen cihazlar için arayüz */
    interface IAyarlanabilir
    {
        bool Ayarla(int yeniDeger);
    }

    /*
    Farklı otomasyon senaryolarını temsil eden arayüz.
    Program hangi senaryonun çalıştığını bilmeden bu arayüz üzerinden
    tüm senaryoları çok biçimli (polimorfik) olarak uygular.
    */
    interface ISenaryo
    {
        string Ad { get; }
        void Uygula(List<Cihaz> cihazlar);
    }

    /*
    2. BÖLÜM: SERVİSLER (BİLDİRİM VE DOSYA KAYDI)
    Dış dünya (konsol çıktısı ve metin dosyası) ile iletişim kuran sınıflar.
    Tek Sorumluluk Prensibi (SRP) gereği cihaz sınıflarından ayrı tutulur.
    */

    /* Bildirimleri konsola yazdıran servis sınıfı */
    class KonsolBildirimServisi : IBildirimServisi
    {
        public void BildirimGonder(string mesaj)
        {
            Console.WriteLine($"[BİLDİRİM] {mesaj}");
        }
    }

    /*
    Önemli işlemleri tarih-saat damgasıyla metin dosyasına kaydeden ve
    işlem geçmişini okuyan servis sınıfı.
    */
    class DosyaKayitServisi : IKayitServisi
    {
        private readonly string _dosyaYolu;

        public DosyaKayitServisi(string dosyaYolu = "islem_gecmisi.txt")
        {
            _dosyaYolu = dosyaYolu;
        }

        /*
        Yeni kayıtları mevcut dosyanın sonuna ekler (AppendAllText).
        Program yeniden başlatıldığında önceki kayıtlar silinmez.
        */
        public void Kaydet(string islemMesaji)
        {
            try
            {
                string kayitSatiri = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] {islemMesaji}{Environment.NewLine}";
                File.AppendAllText(_dosyaYolu, kayitSatiri);
            }
            catch (IOException ex)
            {
                Console.WriteLine($"Hata: İşlem dosyaya kaydedilemedi ({ex.Message}).");
            }
        }

        /*
        İşlem geçmişi dosyasını okur. Dosya henüz oluşturulmamışsa veya boşsa
        hata verip kapanmak yerine null döndürerek güvenli akış sağlar.
        */
        public string GecmisiOku()
        {
            try
            {
                if (!File.Exists(_dosyaYolu))
                {
                    return null;
                }

                string icerik = File.ReadAllText(_dosyaYolu);
                return string.IsNullOrWhiteSpace(icerik) ? null : icerik;
            }
            catch (IOException ex)
            {
                Console.WriteLine($"Hata: İşlem geçmişi okunamadı ({ex.Message}).");
                return null;
            }
        }
    }

    /*
    3. BÖLÜM: CİHAZ MODELLERİ (SOYUTLAMA, KALITIM VE KAPSÜLLEME)
    Cihaz sınıfları yalnızca kendi durumlarını ve geçerlilik kurallarını
    yönetir; bildirim ve dosya kaydıyla ilgilenmez.
    */

    /* Bütün cihazların ortak özelliklerini taşıyan soyut (abstract) temel sınıf */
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

        /* İşlem başarılıysa true, cihaz zaten açıksa false döner */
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

        /* İşlem başarılıysa true, cihaz zaten kapalıysa false döner */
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

    /*
    Lamba sınıfı: Varsayılan %50 parlaklık ile başlar.
    Kapatılıp tekrar açıldığında son parlaklık değerini korur.
    */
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

    /*
    Klima sınıfı: Varsayılan 24 °C hedef sıcaklık ile başlar.
    16-30 °C aralığı dışındaki girişlerde önceki değer korunur.
    */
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

    /* Güvenlik Sistemi sınıfı: Ayarlanabilir olmadığı için IAyarlanabilir uygulamaz */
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

    /*
    4. BÖLÜM: OTOMASYON SENARYOLARI (POLİMORFİZM VE OCP)
    Birden fazla cihazın durumunu tek hamlede değiştiren hazır senaryolar.
    Yeni senaryo eklemek için ISenaryo'yu uygulayan yeni bir sınıf açmak
    yeterlidir; CihazYoneticisi veya menü mantığı değişmez.
    */

    /*
    Evden Çıkış Senaryosu:
    Bütün lambaları ve klimaları kapatır, güvenlik sistemini açar.
    */
    class EvdenCikisSenaryosu : ISenaryo
    {
        public string Ad => "Evden Çıkış Senaryosu";

        public void Uygula(List<Cihaz> cihazlar)
        {
            foreach (Cihaz cihaz in cihazlar)
            {
                if (cihaz is Lamba || cihaz is Klima)
                {
                    if (cihaz.AcikMi)
                        cihaz.Kapat();
                }
                else if (cihaz is GuvenlikSistemi)
                {
                    if (!cihaz.AcikMi)
                        cihaz.Ac();
                }
            }
        }
    }

    /*
    Gece Senaryosu:
    Lambaları kapatır, klimaları açıp 22 °C uyku sıcaklığına ayarlar
    ve güvenlik sistemini aktif hale getirir.
    */
    class GeceSenaryosu : ISenaryo
    {
        public string Ad => "Gece Senaryosu";

        public void Uygula(List<Cihaz> cihazlar)
        {
            foreach (Cihaz cihaz in cihazlar)
            {
                if (cihaz is Lamba)
                {
                    if (cihaz.AcikMi)
                        cihaz.Kapat();
                }
                else if (cihaz is Klima klima)
                {
                    if (!klima.AcikMi)
                        klima.Ac();

                    klima.Ayarla(22);
                }
                else if (cihaz is GuvenlikSistemi)
                {
                    if (!cihaz.AcikMi)
                        cihaz.Ac();
                }
            }
        }
    }

    /*
    5. BÖLÜM: CİHAZ YÖNETİCİSİ (İŞ MANTIĞI KATMANI)
    Cihaz listesini, iş kurallarını, senaryo yürütmeyi, bildirimleri ve
    dosya kayıtlarını tek merkezden yönetir.
    */
    class CihazYoneticisi
    {
        private readonly List<Cihaz> _cihazlar;
        private readonly IBildirimServisi _bildirimServisi;
        private readonly IKayitServisi _kayitServisi;

        /* Bildirim ve kayıt servisleri constructor ile enjekte edilir (Dependency Injection) */
        public CihazYoneticisi(IBildirimServisi bildirimServisi, IKayitServisi kayitServisi)
        {
            _bildirimServisi = bildirimServisi ?? throw new ArgumentNullException(nameof(bildirimServisi));
            _kayitServisi = kayitServisi ?? throw new ArgumentNullException(nameof(kayitServisi));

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
            BildirVeKaydet($"Cihaz eklendi: {yeniCihaz.Ad} (Kimlik: {yeniCihaz.Kimlik}, Başlangıç durumu: Kapalı).");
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
                BildirVeKaydet($"Cihaz açıldı: {hedefCihaz.Ad} (Kimlik: {hedefCihaz.Kimlik}).");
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
                BildirVeKaydet($"Cihaz kapatıldı: {hedefCihaz.Ad} (Kimlik: {hedefCihaz.Kimlik}).");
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
                    BildirVeKaydet($"Cihaz ayarlandı: {lamba.Ad} parlaklığı %{lamba.Parlaklik} olarak ayarlandı.");
                }
                else if (hedefCihaz is Klima klima)
                {
                    BildirVeKaydet($"Cihaz ayarlandı: {klima.Ad} {klima.HedefSicaklik} °C olarak ayarlandı.");
                }
            }
        }

        /*
        Seçilen senaryoyu somut sınıfını bilmeden ISenaryo arayüzü üzerinden çalıştırır,
        ardından kullanıcıya bildirim gönderir ve işlemi dosyaya kaydeder.
        */
        public void SenaryoCalistir(ISenaryo senaryo)
        {
            if (senaryo == null)
            {
                Console.WriteLine("Hata: Geçersiz senaryo.");
                return;
            }

            senaryo.Uygula(_cihazlar);
            BildirVeKaydet($"Senaryo çalıştırıldı: {senaryo.Ad}.");
        }

        /* Dosyadaki işlem geçmişini ekrana yazdırır; dosya yoksa kullanıcıyı bilgilendirir */
        public void IslemGecmisiniGoster()
        {
            string gecmis = _kayitServisi.GecmisiOku();
            if (gecmis == null)
            {
                Console.WriteLine("Henüz işlem kaydı bulunmamaktadır.");
                return;
            }

            Console.WriteLine("--- İşlem Geçmişi ---");
            Console.Write(gecmis);
        }

        /* Hem bildirim göndermeyi hem de dosyaya kaydetmeyi tek noktada birleştirir */
        private void BildirVeKaydet(string mesaj)
        {
            _bildirimServisi.BildirimGonder(mesaj);
            _kayitServisi.Kaydet(mesaj);
        }
    }

    /*
    6. BÖLÜM: PROGRAM VE MENÜ AKIŞI (KULLANICI ARAYÜZÜ)
    Yalnızca bağımlılıkların kurulumu, menü gösterimi ve kullanıcıdan alınan
    girdilerin güvenli biçimde doğrulanmasından sorumludur.
    */
    class Program
    {
        static void Main(string[] args)
        {
            /* Bağımlılıkların oluşturulması ve CihazYoneticisi'ne enjekte edilmesi */
            IBildirimServisi bildirimServisi = new KonsolBildirimServisi();
            IKayitServisi kayitServisi = new DosyaKayitServisi("islem_gecmisi.txt");
            CihazYoneticisi yonetici = new CihazYoneticisi(bildirimServisi, kayitServisi);

            /* Sistemdeki tüm senaryolar ISenaryo tipinde tek bir listede tutulur */
            List<ISenaryo> senaryolar = new List<ISenaryo>
            {
                new EvdenCikisSenaryosu(),
                new GeceSenaryosu()
            };

            bool devam = true;

            while (devam)
            {
                Console.WriteLine("\n--- AKILLI EV CİHAZ YÖNETİMİ ---");
                Console.WriteLine("1 - Cihazlari Listele");
                Console.WriteLine("2 - Cihaz Ekle");
                Console.WriteLine("3 - Cihaz Ac");
                Console.WriteLine("4 - Cihaz Kapat");
                Console.WriteLine("5 - Cihaz Ayarla");
                Console.WriteLine("6 - Senaryo Calistir");
                Console.WriteLine("7 - Islem Gecmisini Goster");
                Console.WriteLine("0 - Cikis");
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
                    case "6":
                        SenaryoCalistirMenusu(yonetici, senaryolar);
                        break;
                    case "7":
                        yonetici.IslemGecmisiniGoster();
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

        /* Kullanıcıdan yeni cihaz bilgilerini alır ve doğruladıktan sonra yöneticiye iletir */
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
            string ad = Console.ReadLine()?.Trim();
            if (string.IsNullOrEmpty(ad))
            {
                Console.WriteLine("Hata: Cihaz adı boş bırakılamaz.");
                return;
            }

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

        /* Cihaz açma ve kapatma işlemleri için ortak menü akışı */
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

        /* Ayarlanabilir cihazlar için ön kontrolleri yapıp yeni değeri yöneticiye aktarır */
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

        /* Mevcut senaryoları listeler, kullanıcı seçimini doğrular ve ISenaryo üzerinden çalıştırır */
        static void SenaryoCalistirMenusu(CihazYoneticisi yonetici, List<ISenaryo> senaryolar)
        {
            Console.WriteLine("--- Mevcut Senaryolar ---");
            for (int i = 0; i < senaryolar.Count; i++)
            {
                Console.WriteLine($"{i + 1} - {senaryolar[i].Ad}");
            }

            Console.Write("Çalıştırmak istediğiniz senaryo numarasını giriniz: ");
            if (!int.TryParse(Console.ReadLine(), out int secim) || secim < 1 || secim > senaryolar.Count)
            {
                Console.WriteLine("Hata: Geçersiz senaryo seçimi.");
                return;
            }

            yonetici.SenaryoCalistir(senaryolar[secim - 1]);
        }
    }
}
