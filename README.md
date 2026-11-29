# YMH219-NotepadApp

Nesne Tabanlı Programlama (YMH 219) dersi kapsamında geliştirilen, notları bilgisayarda kalıcı olarak saklayan C# / .NET Windows Forms not defteri uygulamasıdır. Uygulama, dosya işlemleri (File I/O) ve JSON serileştirme kullanarak verilerin program kapatılıp açıldığında korunmasını sağlar.

## Kullanılan Teknolojiler ve Paketler

* **Dil:** C#
* **Platform / Çatı:** .NET 8.0 (Windows Forms)
* **Geliştirme Ortamı:** Visual Studio
* **Kullanılan Kütüphaneler:** `System.IO` (`File`, `StreamReader`, `StreamWriter`), `System.Text.Json`
* **Harici NuGet Paketleri:** Yok (yalnızca .NET dahili kütüphaneleri kullanılmıştır)

## Uygulamanın Temel Özellikleri

* **Not Yönetimi:** Başlık ve içerikten oluşan notları ekleme, listeleme, düzenleme ve silme.
* **Nesne Tabanlı Yapı:** Notların `Not` modeli ve `List<Not>` koleksiyonu üzerinden yönetilmesi.
* **Tarih Takibi:** Her not için oluşturma ve son düzenleme tarihlerinin otomatik kaydedilmesi ve görüntülenmesi.
* **Kalıcı Depolama (Serileştirme):** Notların `System.Text.Json` ile `notlar.json` dosyasına kaydedilmesi ve uygulama açıldığında otomatik olarak geri yüklenmesi.
* **Dışa Aktarma:** Seçili notun başlık, tarih bilgisi ve içeriğiyle birlikte düz metin (`.txt`) dosyası olarak dışa aktarılması.
* **Hata Yönetimi:** Kayıt dosyasının bulunmaması, boş olması veya JSON yapısının bozuk olması gibi durumlarda kullanıcının bilgilendirilmesi ve uygulamanın çökmeden devam etmesi.

## Kurulum ve Çalıştırma Adımları

1. Depoyu bilgisayarınıza klonlayın:
   ```bash
   git clone [https://github.com/](https://github.com/)[kullanici-adiniz]/YMH219-NotepadApp.git
