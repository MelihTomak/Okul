Akıllı Ev Simülatörü — Final Sürüm (v1.0)

Projenin Amacı
C# ile Nesne Yönelimli Programlama (OOP) ve SOLID prensipleri kullanılarak geliştirilen Akıllı Ev Simülatörü'nün final sürümüdür. İlk üç haftada kurulan cihaz yönetimi (`CihazYoneticisi`) ve bildirim (`IBildirimServisi`) altyapısının üzerine **4. haftada otomasyon senaryoları, kalıcı dosya kaydı, kapsamlı hata yönetimi ve detaylı kod içi dokümantasyon** eklenerek sistem tamamlanmıştır.

4. Haftada Eklenen Yenilikler ve Temel Özellikler
3. haftadaki cihaz ekleme, listeleme, açma, kapatma, ayarlama ve konsol bildirimi özelliklerinin üzerine bu final sürümde şunlar eklenmiştir:

- Otomasyon Senaryoları (`ISenaryo`):** Birden fazla cihazı tek komutla yönetebilmek için `EvdenCikisSenaryosu` (lambalar ve klimalar kapalı, güvenlik sistemi açık) ve `GeceSenaryosu` (lambalar kapalı, klima 22 °C açık, güvenlik sistemi açık) eklendi.
- Kalıcı İşlem Geçmişi (`DosyaKayitServisi`):** Cihaz ekleme, açma, kapatma, ayarlama ve senaryo çalıştırma işlemleri tarih-saat damgasıyla `islem_gecmisi.txt` dosyasına kaydedilir. Kayıtlar mevcut dosyanın sonuna eklendiği için program yeniden başlatıldığında önceki geçmiş silinmez.
- **Yeni Menü Seçenekleri:** Ana menüye `6 - Senaryo Calistir` ve `7 - Islem Gecmisini Goster` seçenekleri eklendi.
- **Gelişmiş Hata Yönetimi:** `islem_gecmisi.txt` henüz mevcut değilken programın çökmeden kullanıcıyı bilgilendirmesi sağlandı. Ayrıca geçersiz senaryo seçimi, geçersiz menü seçimi, boş cihaz adı, olmayan/tekrarlayan kimlik, kapalı veya ayarlanamayan cihazı ayarlama ve sayısal olmayan girişler güvenli biçimde kontrol altına alındı.
- **Detaylı Kod İçi Açıklamalar:** Kodun okunabilirliğini ve mimarinin anlaşılırlığını artırmak için tüm arayüz, servis, model, senaryo, yönetici ve menü bölümlerine kapsamlı `/* ... */` yorum blokları eklendi.

Kullanılan OOP Kavramları
- Çok Biçimlilik (Polymorphism):** `Program` ve `CihazYoneticisi`, hangi senaryonun çalıştırıldığını bilmeden tüm senaryoları ortak `ISenaryo` arayüzü üzerinden çalıştırır; cihazlar kendi durumlarını `BilgileriGoster()` metodunu `override` ederek gösterir.
- Soyutlama (Abstraction):** 3. haftadaki `Cihaz`, `IAyarlanabilir` ve `IBildirimServisi` yapılarına ek olarak `ISenaryo` ve `IKayitServisi` arayüzleri eklendi.
- Kalıtım (Inheritance) ve Kapsülleme (Encapsulation):** `Lamba`, `Klima` ve `GuvenlikSistemi` sınıfları `Cihaz` temel sınıfından türetilmiş olup, geçersiz parlaklık/sıcaklık girişlerinde önceki değerleri korur.

Kullanılan SOLID Prensipleri
- Single Responsibility (SRP):** Dosya yazma ve okuma işlemleri cihaz sınıflarının içine alınmadan ayrı bir `DosyaKayitServisi` sınıfında toplandı; her senaryo kendi sınıfında tanımlandı.
- Open/Closed (OCP):** Yeni bir otomasyon senaryosu eklemek için `CihazYoneticisi` veya menü akışını değiştirmeden `ISenaryo` arayüzünü uygulayan yeni bir sınıf eklemek yeterlidir.
- Interface Segregation (ISP):** Ayarlanabilir olmayan `GuvenlikSistemi` sınıfı `IAyarlanabilir` arayüzünü uygulamaya zorlanmamıştır.
- Dependency Inversion (DIP):** `CihazYoneticisi`, `IBildirimServisi` ile birlikte yeni eklenen `IKayitServisi` bağımlılığını da constructor üzerinden (Dependency Injection) soyut arayüz olarak alır.

Programın Nasıl Çalıştırılacağı
- Terminal / CLI ile:** Proje klasöründe `dotnet run` komutunu çalıştırınız.
- Visual Studio / IDE ile:** `.sln` veya `.csproj` dosyasını açıp **Run (F5)** ile uygulamayı başlatınız.
