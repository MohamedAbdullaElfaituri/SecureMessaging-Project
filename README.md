# Hibrit Şifreleme (RSA + AES) ve Sertifika Otoritesi Destekli Güvenli Mesajlaşma Sistemi

## Proje Özeti
Bu proje, C# ve Windows Forms (WinForms) kullanılarak geliştirilmiş, uçtan uca güvenli bir mesajlaşma (chat) uygulamasıdır. Sistem, ağ üzerindeki istemcilerin (client) birbirleriyle güvenli bir şekilde haberleşmesini sağlamak amacıyla modern kriptografi standartlarını simüle eder.

Projenin temel amacı, sadece mesajları şifrelemek değil, aynı zamanda "Kimlik Doğrulama" (Authentication) ve "Güvenli Anahtar Değişimi" (Secure Key Exchange) süreçlerini de içeren tam kapsamlı bir güvenlik altyapısı sunmaktır. Bu amaçla, RSA (Asimetrik) ve AES (Simetrik) algoritmalarını bir araya getiren **Hibrit Şifreleme Modeli** kullanılmıştır. Ayrıca, ağdaki kullanıcıların kimliklerini doğrulamak için merkezi bir **Sertifika Otoritesi (CA)** sunucusu geliştirilmiştir.

## Temel Özellikler

* **Hibrit Şifreleme Mimarisi:** Güvenlik ve performans dengesi için RSA ve AES algoritmaları birlikte kullanılmıştır.
    * **RSA (2048-bit):** Kimlik doğrulama (dijital imza) ve simetrik oturum anahtarının (Master Key) güvenli değişimi için kullanılır.
    * **AES (256-bit):** Sohbet mesajlarının hızlı ve güvenli bir şekilde şifrelenip çözülmesi için kullanılır.
* **Sertifika Otoritesi (CA):** İstemcilerin Public Key'lerini (Açık Anahtar) dijital olarak imzalayarak sahte kimlikleri önleyen merkezi güven sunucusu.
* **Karşılıklı Kimlik Doğrulama (Mutual Authentication):** İki istemci bağlantı kurduğunda, önce birbirlerinin CA imzalı sertifikalarını değiştirir ve doğrularlar.
* **TCP/IP Soket Haberleşmesi:** Tüm veri trafiği (sertifika istekleri, anahtar değişimi ve mesajlar) TCP soketleri üzerinden yönetilir.
* **Çoklu İş Parçacığı (Multithreading):** Sunucu ve istemciler, gelen bağlantıları ve mesajları ana arayüzü dondurmadan arka planda dinler.

## Sistem Mimarisi ve Çalışma Akışı

Sistem üç ana bileşenden oluşur: Sertifika Otoritesi (CA), İstemciler (SecureClient) ve Ortak Güvenlik Kütüphanesi (SecurityLibrary). Çalışma mantığı aşağıdaki adımları takip eder:

### 1. Başlangıç ve Anahtar Üretimi (Setup Phase)
İstemci uygulaması başlatıldığında ve dinleme moduna geçildiğinde:
* İstemci kendi içinde bir RSA Public/Private anahtar çifti üretir.
* Belirtilen port üzerinden gelen bağlantıları dinlemeye başlar (TCP Listener).

### 2. Sertifikasyon Süreci (Certification Phase)
İstemci, ağdaki diğer kişilerle konuşmadan önce güvenilir bir kimlik edinmelidir:
* İstemci, adını ve RSA Public Key'ini CA sunucusuna gönderir.
* CA sunucusu bu bilgileri alır, kendi RSA Private Key'i ile dijital olarak imzalar ve bir "Dijital Sertifika" oluşturur.
* Bu imzalı sertifika istemciye geri gönderilir. İstemci artık onaylı bir kimliğe sahiptir.

### 3. El Sıkışma ve Bağlantı (Handshake Phase)
İki istemci birbirine bağlanmak istediğinde:
* **Bağlantı:** Başlatan taraf, karşı tarafın IP ve Portuna TCP bağlantısı açar.
* **Sertifika Değişimi:** Her iki taraf kendi dijital sertifikalarını birbirine gönderir.
* **Doğrulama:** Taraflar, gelen sertifikadaki imzanın CA'ya ait olup olmadığını kontrol eder. İmza geçerliyse kimlik doğrulanmış olur.

### 4. Güvenli Anahtar Değişimi (Key Exchange Phase)
Kimlikler doğrulandıktan sonra mesajlaşma için ortak bir anahtar belirlenir:
* Bağlantıyı başlatan taraf, rastgele ve tek seferlik bir **AES Master Key (Oturum Anahtarı)** üretir.
* Bu AES anahtarını, karşı tarafın sertifikasından aldığı **RSA Public Key** ile şifreler.
* Şifrelenmiş anahtar paketi karşı tarafa gönderilir.
* Alıcı taraf, kendi **RSA Private Key**'ini kullanarak bu paketi çözer ve AES Master Key'i elde eder.
* *Sonuç: Artık her iki tarafta da sadece kendilerinin bildiği ortak bir AES anahtarı vardır.*

### 5. Güvenli Mesajlaşma (Secure Chat Phase)
* Gönderilecek mesajlar, ortak AES Master Key kullanılarak şifrelenir.
* Şifreli veri ağ üzerinden gönderilir.
* Alıcı taraf, aynı AES Master Key ile şifreyi çözer ve orijinal metni görüntüler.

## Kullanılan Teknolojiler ve Kütüphaneler

* **.NET (C#):** Ana programlama dili ve framework.
* **Windows Forms (WinForms):** Kullanıcı arayüzü.
* **System.Security.Cryptography:** RSA, AES ve dijital imza işlemleri için kullanılan temel .NET kütüphanesi.
* **System.Net.Sockets:** Ağ haberleşmesi (TCP/IP) için.
* **System.Text.Json:** Sertifika ve veri paketlerinin serileştirilmesi/deserileştirilmesi için.
* **System.Threading:** Arka plan dinleme işlemleri için.

## Proje Yapısı

* **`CertificateAuthority_CA/`**: Sertifika Otoritesi sunucu uygulaması. Gelen sertifika imzalama isteklerini dinler ve yanıtlar.
* **`SecureClient/`**: Son kullanıcıların kullandığı mesajlaşma istemcisi. Hem sunucu (dinleyici) hem de istemci (bağlanıcı) olarak çalışabilir.
* **`SecurityLibrary/`**: Şifreleme yardımcı sınıflarını (`RsaHelper`, `AesHelper`) ve veri modellerini (`CertificateModel`) içeren paylaşımlı kütüphane projesi.
