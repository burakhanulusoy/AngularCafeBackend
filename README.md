<div align="center">

# Kavra Kahve — Backend API

Bir kafenin web sitesini ve yönetim panelini besleyen REST API

![.NET](https://img.shields.io/badge/.NET_9-512BD4?style=flat-square&logo=dotnet&logoColor=white)
![C#](https://img.shields.io/badge/C%23-239120?style=flat-square&logo=csharp&logoColor=white)
![PostgreSQL](https://img.shields.io/badge/PostgreSQL-4169E1?style=flat-square&logo=postgresql&logoColor=white)
![EF Core](https://img.shields.io/badge/EF_Core-68217A?style=flat-square&logo=dotnet&logoColor=white)

</div>

---

## Ekran Görüntüsü

<div align="center">
  <img width="440" height="1600" alt="screen" src="https://github.com/user-attachments/assets/6a8b58e0-f4d0-4820-b875-95a0ef6bac9c" />
</div>

---

## Proje Hakkında

Kavra Kahve, bir kafenin web sitesi ve yönetim paneli için geliştirilmiş full-stack bir projedir. Bu repo, projenin backend tarafını içerir.

API iki farklı kullanıcı grubuna hizmet verir:

- **Ziyaretçiler**, sitede kafenin menüsünü, hikâyesini ve iletişim bilgilerini görüntüler ve iletişim formu üzerinden mesaj gönderir.
- **Yönetici**, sitedeki tüm içeriği admin paneli üzerinden yönetir: kategoriler, ürünler, banner, tarihçe, iletişim bilgileri ve gelen mesajlar.

Proje, **Clean Architecture** ve **CQRS** desenleri kullanılarak geliştirilmiştir. Katmanların birbirinden bağımsız olması, kodun okunabilirliği ve yeni özelliklerin kolayca eklenebilmesi temel hedeflerdir.

Frontend reposu: [AngularCafeFrontend](https://github.com/KULLANICI_ADI/AngularCafeFrontend)

---

## Özellikler

| Modül | Açıklama |
|---|---|
| **Kategoriler** | Kategori ekleme, listeleme, güncelleme ve silme. Kategorilerin ürünleriyle birlikte tek istekte getirilmesi |
| **Ürünler** | Görselli ürün ekleme ve yönetimi, kategori ilişkisi |
| **Banner** | Sitenin giriş bölümündeki görsel ve metinlerin yönetimi |
| **Tarihçe** | Kafenin hikâyesi, kuruluş yılı ve görseli |
| **İletişim** | Adres, telefon, e-posta, çalışma saatleri ve Google Maps haritası |
| **Mesajlar** | Ziyaretçi mesajları ve durum takibi (Bekliyor, Okundu, Yanıtlandı, İlgisiz) |

### Teknik Detaylar

- **Görsel yönetimi:** Görsel önce sunucuya yüklenir, ardından kayıt veritabanına yazılır. Kayıt başarısız olursa yüklenen görsel silinir. Güncelleme işleminde eski görsel yalnızca kayıt başarılı olduktan sonra kaldırılır. Böylece sunucuda sahipsiz dosya kalmaz.
- **Doğrulama:** Tüm istekler FluentValidation ile doğrulanır ve hata mesajları Türkçe döner.
- **Harita güvenliği:** Harita alanında yalnızca Google Maps embed bağlantıları kabul edilir.
- **Enum serileştirme:** Enum değerleri JSON'da sayı yerine metin olarak döner (örneğin `"Pending"`).
- **Kısmi güncelleme:** Mesaj durumu `PATCH` ile güncellenir. Yönetici mesaj içeriğini değiştiremez, yalnızca durumunu güncelleyebilir.

---

## Teknolojiler

| Teknoloji | Kullanım Amacı |
|---|---|
| .NET 9 Minimal API | API altyapısı |
| PostgreSQL, Entity Framework Core | Veritabanı ve ORM |
| MediatR | CQRS deseni ile Command / Query ayrımı |
| FluentValidation | İstek doğrulama |
| Mapster | Entity ve DTO dönüşümleri |
| Scalar | API dokümantasyonu ve test arayüzü |

---

## Mimari

Proje, Clean Architecture prensibine göre beş katmandan oluşur:

```
Cafe
├── Cafe.Domain           Entity ve enum tanımları
├── Cafe.Application      İş mantığı: Command, Query, Handler, Validator, Result
├── Cafe.Persistence      DbContext, Repository, Unit of Work, Migration
├── Cafe.Infrastructure   Dosya yükleme ve silme servisleri
└── Cafe.API              Endpoint, middleware, CORS ve uygulama yapılandırması
```

### İstek Akışı

```
İstek → Endpoint → MediatR → Validator → Handler → Repository → PostgreSQL
```

Doğrulama hatalarında istek handler'a ulaşmadan `400 Bad Request` ile birlikte hata mesajları döner.

Tüm yanıtlar ortak bir formatta döner:

```json
{
  "isSuccessful": true,
  "data": { },
  "errors": null
}
```

---

## Örnek Endpoint'ler: Mesajlar

| Metot | Adres | Açıklama |
|---|---|---|
| `GET` | `/api/messages` | Tüm mesajlar (en yeni en üstte) |
| `GET` | `/api/messages/{id}` | Mesaj detayı |
| `POST` | `/api/messages` | Yeni mesaj gönderme |
| `PATCH` | `/api/messages/status` | Mesaj durumunu güncelleme |
| `DELETE` | `/api/messages/{id}` | Mesaj silme |

Tüm endpoint'ler, uygulama çalışırken Scalar arayüzü üzerinden incelenebilir ve test edilebilir.

---

## Kurulum

**Gereksinimler:** .NET 9 SDK, PostgreSQL

**1. Repoyu klonlayın**
```bash
git clone https://github.com/KULLANICI_ADI/Cafe.git
cd Cafe
```

**2. Veritabanı bağlantısını ayarlayın:** `Cafe.API/appsettings.json`
```json
"ConnectionStrings": {
  "PostgreSql": "Host=localhost;Port=5432;Database=CafeDb;Username=postgres;Password=SIFRE"
}
```

**3. Veritabanını oluşturun**
```bash
dotnet ef database update --project Cafe.Persistence --startup-project Cafe.API
```

**4. Uygulamayı çalıştırın**
```bash
dotnet run --project Cafe.API
```

**5. API dokümantasyonu:** `https://localhost:7250/scalar/v1`

Frontend uygulamasının API'ye erişebilmesi için `appsettings.json` içindeki CORS ayarlarında `http://localhost:4200` adresi tanımlı olmalıdır.

---

## Geliştirici


[GitHub](https://github.com/KULLANICI_ADI) · [LinkedIn](https://www.linkedin.com/in/KULLANICI_ADI)
