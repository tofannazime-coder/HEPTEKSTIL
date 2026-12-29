🎀 HEP TEKSTİL – E-Ticaret Web Uygulaması 🎀

## Proje Hakkında

HEP TEKSTİL, ailemize ait gerçek tekstil mağazası için geliştirilmiş bir e-ticaret web uygulamasıdır.
Proje, müşterilerin tekstil ürünlerini çevrim içi inceleyebileceği, favorilerine ekleyebileceği, alışveriş sepeti oluşturabileceği ve sipariş verebileceği bir platform sunmayı amaçlamaktadır. Ayrıca yöneticilerin ürün, kategori, sipariş ve indirim kuponu işlemlerini yönetebileceği bir yönetim paneli bulunmaktadır.

Uygulama, C# ve ASP.NET Core MVC kullanılarak geliştirilmiştir.

## Kullanılan Teknolojiler

| Teknoloji              | Açıklama 

| C#                     | Backend programlama dili |
| .NET 10                | Uygulama platformu |
| ASP.NET Core MVC       | Web uygulaması geliştirme |
| Entity Framework Core  | Veritabanı işlemleri |
| SQLite                 | Veritabanı yönetimi |
| ASP.NET Core Identity  | Kullanıcı üyelik ve kimlik doğrulama |
| HTML5                  | Sayfa yapısı |
| CSS3                   | Tasarım ve stillendirme |
| JavaScript             | Sayfa etkileşimleri |
| Bootstrap              | Arayüz bileşenleri |

## Uygulama Özellikleri

## Şifre Sıfırlama Özelliği

Uygulamada ASP.NET Core Identity kullanılarak şifre sıfırlama işlemi geliştirilmiştir.

- Kullanıcı, kayıtlı e-posta adresini girerek şifre sıfırlama bağlantısı oluşturabilir.
- Oluşturulan bağlantı üzerinden yeni şifre belirleyebilir.
- Yeni şifre ve şifre tekrarı kontrol edilir.
- Şifre başarıyla güncellendiğinde kullanıcıya bilgilendirme ekranı gösterilir.

**Not:** Bu özellik proje testleri kapsamında geliştirilmiştir. Gerçek e-posta gönderimi yapılandırılmadığından şifre sıfırlama bağlantısı test amacıyla uygulama ekranında gösterilmektedir.

### Müşteri İşlemleri

- Üye olma ve giriş yapma
- Ürünleri listeleme ve detaylarını görüntüleme
- Kategorilere göre ürünleri inceleme
- Ürün arama ve filtreleme
- Ürünlere yorum ve puan verme
- Ürünleri favorilere ekleme
- Alışveriş sepeti oluşturma ve yönetme
- İndirim kuponu kullanma
- Sipariş oluşturma
- Geçmiş siparişleri görüntüleme
- Sipariş detaylarını inceleme

### Yönetici İşlemleri
- Yönetici paneline erişim
- Ürün ekleme, düzenleme ve silme
- Kategori ekleme, düzenleme ve silme
- Siparişleri görüntüleme ve yönetme
- İndirim kuponu oluşturma ve yönetme

## Proje Yapısı
Proje içerisinde farklı sorumluluklar ayrı klasörlerde düzenlenmiştir.

| Klasör           | Görevi 

| Controllers      | Kullanıcı isteklerini ve uygulama akışını yönetir. |
| Models           | Uygulamanın veri modellerini içerir. |
| ViewModels       | Görünümlere gönderilecek verileri taşır. |
| DTOs             | Veri aktarım nesnelerini içerir. |
| Interfaces       | Interface tanımlarını içerir. |
| Repositories     | Veritabanı erişim işlemlerini yürütür. |
| Services         | İş mantığını yönetir. |
| Data             | Veritabanı bağlantısı ve DbContext yapılandırmasını içerir. |
| Views            | Kullanıcı arayüzlerini içerir. |
| Migrations       | Veritabanı şema değişikliklerini içerir. |
| wwwroot          | CSS, JavaScript, görseller ve statik dosyaları içerir. |

## Kullanılan Yazılım Yaklaşımları
- Generic Repository Pattern
- Dependency Injection
- Interface kullanımı
- Service katmanı
- Data Transfer Objects (DTO)
- Entity Framework Core Code First
- ASP.NET Core Identity

## Kurulum ve Çalıştırma
Projeyi kendi bilgisayarınızda çalıştırmak için aşağıdaki adımları izleyebilirsiniz.

### Gereksinimler
- .NET 10 SDK
- Git
- Visual Studio veya Visual Studio Code

### 1. Projeyi klonlayın
```bash
git clone https://github.com/tofannazime-coder/HEPTEKSTIL.git
```

### 2. Proje klasörüne girin
```bash
cd HEPTEKSTIL
```

### 3. NuGet paketlerini yükleyin
```bash
dotnet restore
```

### 4. Entity Framework Core aracını yükleyin
```bash
dotnet tool install --global dotnet-ef
```

Araç bilgisayarınızda zaten yüklüyse bu adımı tekrar uygulamanıza gerek yoktur.
### 5. Veritabanını oluşturun
```bash
dotnet ef database update
```

Bu komut, mevcut migration dosyalarını kullanarak SQLite veritabanını oluşturur.

### 6. Uygulamayı çalıştırın
```bash
dotnet run
```

Terminalde görüntülenen localhost adresini tarayıcınızda açarak uygulamaya erişebilirsiniz.

## Veritabanı

Projede SQLite kullanılmaktadır. Veritabanı bağlantısı `appsettings.json` dosyasında tanımlanmıştır.

SQLite veritabanı dosyası GitHub deposuna eklenmemiştir. Uygulamayı ilk kez çalıştırmadan önce migration işleminin uygulanması gerekir.

## Geliştirici    **Nazime Tofan**

- GitHub: [tofannazime-coder](https://github.com/tofannazime-coder)
- Proje: [HEPTEKSTIL](https://github.com/tofannazime-coder/HEPTEKSTIL)

---

**HEP TEKSTİL – Yazılım Bitirme Projesi**
