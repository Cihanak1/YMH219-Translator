# Çok Dilli Sözlük ve Çeviri Uygulaması

## Projenin Amacı

Bu proje, YMH219 Nesne Tabanlı Programlama dersi kapsamında geliştirilmiş bir Windows masaüstü çeviri uygulamasıdır. Uygulama, seçilen kaynak ve hedef diller arasında çevrim içi çeviri yapmayı, arayüzü dondurmadan asenkron API istekleri yönetmeyi ve başarılı çevirileri geçmiş listesinde saklamayı amaçlar.

## Kullanılan Teknolojiler

- C#
- .NET 8
- Windows Forms
- HttpClient (`System.Net.Http`)
- async/await
- `System.Text.Json`
- MyMemory Translation API

Projede herhangi bir harici NuGet paketi kullanılmamıştır.

## Kullanılan Çeviri API'si

Uygulama, çeviri işlemleri için MyMemory Translation API'nin anahtarsız GET uç noktasını (`https://api.mymemory.translated.net/get`) kullanır.

- Resmi API Dokümantasyonu: https://mymemory.translated.net/doc/spec.php
- Kullanım Sınırları: https://mymemory.translated.net/doc/usagelimits.php

API kullanımına ilişkin önemli noktalar:

- Uygulama çalışırken çeviri yapmak için aktif internet bağlantısı gerektirir.
- İstek başına en fazla 500 UTF-8 bayt uzunluğunda metin gönderilebilir.
- Anonim kullanımda günlük 5000 karakter kotası bulunur.
- Çeviri sonuçlarının doğruluğu dış servise bağlıdır.
- Girilen metinler çeviri amacıyla internet üzerinden MyMemory servisine gönderilir. Bu nedenle hassas veya kişisel bilgiler girilmemelidir.

## Uygulamanın Özellikleri

- Sekiz farklı dil arasında kaynak ve hedef dil seçimi
- Kaynak ve hedef dilleri tek tuşla yer değiştirme
- `async/await` ve `HttpClient` ile arayüzü dondurmayan çeviri işlemi
- Devam eden çeviri isteğini `CancellationTokenSource` ile iptal etme
- Anlık UTF-8 bayt sayacı ve 500 bayt sınır kontrolü
- Bağlantı hatası, zaman aşımı, HTTP 429/5xx ve geçersiz JSON durumları için Türkçe hata mesajları
- Çeviri sonucunu panoya kopyalama, alanları temizleme ve `Ctrl+Enter` ile hızlı çeviri
- Başarılı çevirileri geçmiş listesinde görüntüleme ve geçmiş kaydından geri yükleme
- Çeviri geçmişini isteğe bağlı olarak yerel JSON dosyasına (`%LocalAppData%\TranslatorApp\gecmis.json`) kaydetme, açılışta geri yükleme ve temizleme

## Desteklenen Diller

| Dil | Dil Kodu |
| --- | --- |
| Türkçe | `tr` |
| İngilizce | `en` |
| Almanca | `de` |
| Fransızca | `fr` |
| İspanyolca | `es` |
| İtalyanca | `it` |
| Rusça | `ru` |
| Arapça | `ar` |

## Kurulum ve Çalıştırma

### Gereksinimler

- Windows işletim sistemi
- .NET 8 SDK veya .NET 8 Windows Desktop Runtime
- İnternet bağlantısı

### Visual Studio ile Çalıştırma

1. Depoyu bilgisayarınıza klonlayın.
2. `TranslatorApp.sln` dosyasını Visual Studio ile açın.
3. `TranslatorApp` projesinin başlangıç projesi olarak seçili olduğunu doğrulayın.
4. `F5` veya Başlat düğmesi ile uygulamayı çalıştırın.

### Terminalden Çalıştırma

Proje kök klasöründe aşağıdaki komutu çalıştırın:

```powershell
dotnet run --project TranslatorApp/TranslatorApp.csproj
```

## Ekran Görüntüleri

### Türkçe - İngilizce Çeviri

![Türkçe - İngilizce Çeviri](screenshots/ekran1.png)

### Türkçe - Almanca Çeviri ve Çeviri Geçmişi

![Türkçe - Almanca Çeviri ve Çeviri Geçmişi](screenshots/ekran2.png)

### Ağ Bağlantı Hatası Mesajı

![Ağ Bağlantı Hatası Mesajı](screenshots/ekran3.png)

## Bilinen Sınırlamalar ve Geliştirme Notları

- Uygulama internet bağlantısı gerektirir.
- Ücretsiz API kullanım sınırları vardır (istek başına 500 UTF-8 bayt, anonim kullanımda günlük 5000 karakter).
- Çeviri kalitesi dış servise bağlıdır.
- Uygulama Windows üzerinde çalışır.
- Geçmiş bilgileri yerel cihazda saklanır.
- Sesli çeviri ve çevrimdışı çeviri desteği yoktur.

## Öğrenci Bilgileri

- Ad Soyad: Cihan Akalın
- Öğrenci Numarası: 250541107
- Ders: YMH219 Nesne Tabanlı Programlama
