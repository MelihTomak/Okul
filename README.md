Hafta 2 Güncellemeleri

- Hafta 1'deki `Cihaz` sınıfı Hafta 2'de nasıl değişti?
  Birinci haftada doğrudan nesne üretilebilen somut `Cihaz` sınıfı, ikinci haftada tüm cihazların ortak özelliklerini (`Kimlik`, `Ad`, `AcikMi`) ve davranışlarını (`Ac()`, `Kapat()`) barındıran soyut (`abstract`) bir temel sınıfa dönüştürüldü. `CihazTuru` enum'ı yerine kalıtım kullanıldı ve her cihazın kendi bilgisini yazdırması için `BilgileriGoster()` metodu soyut hale getirildi.

- Neden `Lamba`, `Klima` ve `GuvenlikSistemi` ayrı sınıflara ayrıldı?
  Her cihaz türünün kendine özgü özellikleri ve doğrulama kuralları (lambada 1-100 arası `Parlaklik`, klimada 16-30 °C arası `HedefSicaklik`) ortaya çıktığı için tek bir `Cihaz` sınıfı bu sorumlulukları temiz biçimde taşıyamazdı. Ayrı sınıflara bölünerek hem gereksiz alanların (örneğin güvenlik sisteminde sıcaklık alanı) önüne geçildi hem de her sınıfın kendi davranışını yönetmesi sağlandı.

- `IAyarlanabilir` neden yalnızca `Lamba` ve `Klima` sınıflarında kullanıldı?
  Güvenlik sistemi yalnızca açılıp kapatılabilen bir cihazdır; herhangi bir sayısal ayar parametresine sahip değildir. `IAyarlanabilir` arayüzü sadece ayarlama yeteneği olan `Lamba` ve `Klima` sınıflarına uygulanarak yetenek ayrımı netleştirildi ve menüde güvenlik sistemi seçildiğinde cihazın ayarlanabilir olmadığı güvenli bir şekilde denetlenebildi.
