Hafta 3 - Bildirim Sistemi ve Mimari Sorular

CihazYoneticisi neden oluşturuldu?
Hafta 2'de `Program` sınıfı hem kullanıcı menüsünü yönetiyor hem de cihaz listesini tutup açma, kapatma, ekleme ve ayarlama gibi iş mantığı işlemlerini yapıyordu. `CihazYoneticisi` sınıfı, cihaz yönetim sorumluluğunu kullanıcı arayüzünden (menüden) ayırmak ve kodun bakımını kolaylaştırmak için oluşturuldu.

CihazYoneticisi neden doğrudan KonsolBildirimServisi'ne bağlı değildir?
Doğrudan `KonsolBildirimServisi` sınıfına bağlı olsaydı, ileride SMS veya e-posta gibi yeni bir bildirim yöntemi eklendiğinde `CihazYoneticisi` kodunun değiştirilmesi gerekirdi. Bunun yerine `IBildirimServisi` arayüzüne bağlı kalarak somut sınıflara olan sıkı bağımlılık (tight coupling) ortadan kaldırıldı.

Bildirim servisi neden constructor üzerinden verilmektedir?
Bağımlılık Enjeksiyonu (Dependency Injection) uygulamak için bildirim servisi constructor üzerinden dışarıdan verilmektedir. Bu sayede `CihazYoneticisi`, hangi bildirim servisinin kullanılacağını bilmek veya nesnesini kendi içinde `new` ile oluşturmak zorunda kalmaz; sisteme farklı bir `IBildirimServisi` implementasyonu kolayca takılabilir.

Kullanılan SOLID Prensipleri ve Kullanım Amaçları
Tek Sorumluluk Prensibi (SRP): `Program` sadece menüyü, `CihazYoneticisi` cihaz işlemlerini, `KonsolBildirimServisi` bildirim göndermeyi, cihaz sınıfları (`Lamba`, `Klima`, `GuvenlikSistemi`) ise yalnızca kendi durum ve davranışlarını yönetir.
Açık/Kapalı Prensibi (OCP): Sisteme yeni bir cihaz türü veya yeni bir bildirim kanalı (ör. `SmsBildirimServisi`) eklendiğinde mevcut `CihazYoneticisi` kodunu değiştirmeden sistem genişletilebilir.
Liskov Yerine Geçme Prensibi (LSP): `Cihaz` soyut sınıfından türeyen tüm alt sınıflar (`Lamba`, `Klima`, `GuvenlikSistemi`), `List<Cihaz>` içinde temel sınıfın yerine sorunsuzca kullanılabilir.
Arayüz Ayrımı Prensibi (ISP): `IAyarlanabilir` arayüzü yalnızca ayarlanabilen cihazlara (`Lamba`, `Klima`) uygulanmıştır; `GuvenlikSistemi` kullanmadığı bir metodu uygulamaya zorlanmaz.
Bağımlılıkların Tersine Çevrilmesi Prensibi (DIP): Üst seviye `CihazYoneticisi` sınıfı, alt seviye `KonsolBildirimServisi` sınıfına değil, `IBildirimServisi` soyutlamasına bağımlıdır.
