# YMH219 - OpenCV ile Yüz Algılama ve Tanıma Uygulaması

## Proje Açıklaması
Nesne Tabanlı Programlama (YMH 219) dersi kapsamında geliştirilmiş, OpenCvSharp4 kütüphanesi kullanarak kamera akışı veya görüntü dosyaları üzerinden yüz tespiti yapan ve yerel örnek veri kümesi üzerinde etiket/güven skoru tahmini gerçekleştiren C# Windows Forms uygulamasıdır.

## Kullanılan Teknolojiler
- **Dil:** C#
- **Çatı / Arayüz:** .NET 8.0 / Windows Forms
- **NuGet Paketleri:** `OpenCvSharp4.Windows`, `OpenCvSharp4.Extensions`
- **Algılama Modeli:** Haar Cascade (`haarcascade_frontalface_default.xml`)

## Kurulum ve Çalıştırma Adımları
1. Depoyu bilgisayarınıza klonlayın:
   `git clone https://github.com/5510-RGB/YMH219-FaceRecognition.git`
2. `YMH219-FaceRecognition.csproj` dosyasını Visual Studio ile açın (OpenCvSharp4 NuGet paketleri otomatik geri yüklenecektir).
3. `F5` tuşuna basarak uygulamayı başlatın.

## Uygulamanın Temel Özellikleri
- **Çoklu Kaynak Desteği:** Web kamerası üzerinden gerçek zamanlı veya dosya sisteminden seçilen görseller üzerinden yüz algılama (`FaceDetectorEngine`).
- **Yerel Örnek Veri Kümesi ve Tanıma:** Uygulama içerisinden gönüllü kişilere ait yüz örneklerini etiketleyerek kaydetme ve histogram korelasyonu ile güven skoru (
- ## Geliştirici Bilgileri
- **Ad Soyad:** Mehmet Polat Maç
- **Öğrenci Numarası:** 240542010
- ## Ekran Görüntüleri ve Geliştirme Ortamı Notu
> **Geliştirme Ortamı Bilgilendirmesi:** Bu proje macOS (Apple Silicon) işletim sistemi üzerinde geliştirilmiştir. Uygulama arayüzü Windows'a özgü `System.Windows.Forms` (`net8.0-windows`) mimarisini kullandığı için macOS ortamında yerel olarak çalıştırılamamakta ve çalışma zamanı ekran görüntüsü alınamamaktadır. Tüm sınıf tasarımları, event yapıları ve `.csproj` yapılandırması Windows ortamında doğrudan derlenip çalışacak şekilde standartlara uygun olarak hazırlanmıştır.

