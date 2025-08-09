# KitapDünyası - ASP.NET Core E-Ticaret Projesi

> **Hazırlayan:** Altan Berk Eren
>
> Bu proje, **AcunMedya AkademIQ** eğitimi kapsamında tamamlanmış bir bitirme projesidir.

## Proje Hakkında

**KitapDünyası**, modern web teknolojileri kullanılarak geliştirilmiş bir online kitap satış platformudur. Proje, backend ve frontend katmanlarının birbirinden ayrıldığı bir mimari üzerine kurulmuştur. Backend katmanı **.NET Core Rest API** olarak CodeFirst yaklaşımıyla geliştirilirken, kullanıcı arayüzü (frontend) **.NET Core MVC** uygulaması olarak tasarlanmıştır. Bu iki katman, API aracılığıyla haberleşmektedir.

---

## Temel Özellikler

Proje, aşağıda listelenen tüm gereksinimleri başarıyla karşılamaktadır:

### 1. Backend: Rest API (CodeFirst Yaklaşımı)
- Veritabanı, **Entity Framework Core** ve **CodeFirst** yaklaşımı kullanılarak kod üzerinden oluşturulmuştur.
- Projede **Kullanıcı, Kategori, Kitap, Sipariş** ve **Favori** tablolarını yöneten API endpoint'leri bulunmaktadır.
- Tüm iş mantığı ve veri erişim işlemleri bu katmanda yönetilmektedir.

### 2. Frontend: MVC Uygulaması
- **Rest API** ile haberleşerek verileri dinamik olarak sunar.
- **Bootstrap** kullanılarak tamamen **responsive (duyarlı)** bir tasarım oluşturulmuştur.
- **`ViewBag`, `ViewData` ve `TempData`** kullanılarak controller'dan view'lara veri aktarımı sağlanmıştır.
- Ana menü yapısı aşağıdaki gibidir:
    - **Ana Sayfa:** Popüler kategoriler ve site özelliklerini (Hızlı Kargo, Güvenli Ödeme vb.) içeren karşılama sayfası.
    - **Kitaplar:** Tüm kitapların resimleri, fiyatları ve kategorileriyle listelendiği, filtrelenebilir sayfa.
    - **Kategoriler:** Kitap kategorilerinin listelendiği ve detaylarına ulaşılabildiği sayfa.
    - **Hakkımızda & İletişim:** Statik bilgilerin yer aldığı sayfalar.

### 3. Kullanıcı İşlevselliği
- **Sepet ve Sipariş:**
    - Kullanıcılar ürünleri sepete ekleyebilir.
    - Sepet içeriği **Session** yönetimi ile korunur.
    - Sipariş tamamlama ekranında alınan ürün bilgileri (`kim`, `ne`, `kaç adet`) **Sipariş** tablosuna kaydedilir.
- **Favoriler:**
    - Beğenilen kitaplar "Favorilere Ekle" butonu ile kullanıcının favori listesine kaydedilir.
    - Kullanıcılar profil menüsünden favori kitaplarını görüntüleyebilir.

### 4. Admin Paneli
- **Rol Tabanlı Yetkilendirme:** Veritabanında tanımlanan `Admin` ve `User` rolleri ile panel erişimi kısıtlanmıştır. Sadece `Admin` rolüne sahip kullanıcılar panele erişebilir.
- **CRUD İşlemleri:** Admin, panel üzerinden tam yetkiye sahiptir:
    - **Kullanıcı Yönetimi:** Kullanıcıları listeleme, düzenleme ve silme.
    - **Kategori Yönetimi:** Yeni kategori ekleme, güncelleme ve silme.
    - **Kitap Yönetimi:** Yeni kitap ekleme (resim yükleme dahil), mevcut kitapları güncelleme ve silme.
- **Görüntüleme:**
    - Verilen tüm siparişler ve favorilere eklenen ürünler admin tarafından görüntülenebilir.

---

## Veritabanı Yapısı (CodeFirst)

Projenin veritabanı, **Entity Framework Core CodeFirst** yaklaşımı ile oluşturulmuştur. Aşağıdaki ekran görüntüsünde, veritabanında kod ile oluşturulan tablolar (Users, Books, Categories, Orders vb.) görülmektedir.

![Veritabanı Tabloları](screenshots/11-veritabani-tablolari.png)

---

## Ekran Görüntüleri

### Kullanıcı Arayüzü
| Ana Sayfa | Kitaplar Sayfası |
| :---: | :---: |
| ![Ana Sayfa](screenshots/01-ana-sayfa.png) | ![Kitaplar Sayfası](screenshots/03-kitaplar-sayfasi.png) |
| **Kategoriler** | **Hakkımızda** |
| ![Kategoriler](screenshots/04-kategoriler-sayfasi.png) | ![Hakkımızda](screenshots/05-hakkimizda-sayfasi.png) |

### Kullanıcı Hesabı ve Etkileşim
| Kayıt Olma | Giriş Yapmış Kullanıcı Profili |
| :---: | :---: |
| ![Kayıt Olma](screenshots/07-kayit-ol-sayfasi.png) | ![Giriş Yapmış Kullanıcı](screenshots/06-kullanici-profil-menusu.png) |

### Admin Paneli
| Admin Panel Ana Sayfası | Kitap Yönetimi | Kitap Düzenleme |
| :---: | :---: | :---: |
| ![Admin Panel Ana Sayfası](screenshots/08-admin-panel-anasayfa.png) | ![Admin Kitap Yönetimi](screenshots/09-admin-kitap-yonetimi.png) | ![Admin Kitap Düzenleme](screenshots/10-admin-kitap-duzenleme.png) |