# Unity Age Gate & AdMob UMP

A reusable Unity system for age verification, AdMob integration, UMP consent management, and data persistence using Zenject.

## Features

- **Zenject DI:** Modular dependency injection architecture.
- **Age Gate:** Collects date of birth and calculates the user's age.
- **Automatic Age Updates:** Recalculates age on every game launch.
- **Consent Age Rules:** Includes country-based legal consent age thresholds, with 18 as the default.
- **Google UMP:** Updates consent information and displays consent forms when required.
- **AdMob:** Initializes ads after the consent flow when ad requests are permitted.
- **Custom SaveService:** Automatically detects and loads existing JSON save files.
- **Extensible Architecture:** Easily add new save data types and services.

## Save System

User data is stored in the `UserData` class as plain, unencrypted JSON files. The custom `SaveService` handles loading and saving and can be extended when needed.

## Technologies

- Unity
- C#
- Zenject
- Google Mobile Ads SDK
- Google UMP

---

# Unity Age Gate & AdMob UMP

Zenject kullanılarak geliştirilmiş; yaş doğrulama, AdMob entegrasyonu, UMP izin yönetimi ve veri kaydetme sistemi.

## Özellikler

- **Zenject DI:** Modüler bağımlılık yönetimi.
- **Age Gate:** Kullanıcının doğum tarihini alır ve yaşını hesaplar.
- **Otomatik Yaş Güncelleme:** Her oyun açılışında kullanıcının yaşı yeniden hesaplanır.
- **Yasal Rıza Yaşı:** Ülkelere göre yasal rıza yaş sınırları içerir. Varsayılan sınır 18'dir.
- **Google UMP:** Rıza bilgilerini günceller ve gerektiğinde izin formunu gösterir.
- **AdMob:** Rıza süreci tamamlandıktan ve reklam isteğine izin verildikten sonra başlatılır.
- **Özel SaveService:** Mevcut JSON kayıt dosyalarını otomatik bulur ve yükler.
- **Genişletilebilir Mimari:** Yeni kayıt veri türleri ve servisler kolayca eklenebilir.

## Kayıt Sistemi

Kullanıcı verileri `UserData` sınıfında, şifrelenmemiş JSON dosyaları olarak saklanır. Özel `SaveService` kayıt ve yükleme işlemlerini yönetir ve ihtiyaçlara göre genişletilebilir.

## Kullanılan Teknolojiler

- Unity
- C#
- Zenject
- Google Mobile Ads SDK
- Google UMP
