# 🛡️ C# Antivirus Simulator

![Language](https://img.shields.io/badge/Language-C%23-blue)
![Framework](https://img.shields.io/badge/Framework-.NET%20Windows%20Forms-purple)
![License](https://img.shields.io/badge/License-MIT-green)
![Status](https://img.shields.io/badge/Status-Educational-orange)

Bu proje, siber güvenlik dünyasında kullanılan **İmza Tabanlı (Signature-Based)** virüs tarama mantığını simüle etmek amacıyla C# ile geliştirilmiş bir Windows Forms uygulamasıdır.

Program, dosyaların içeriğini okuyarak **MD5 Hash** (Parmak izi) değerlerini hesaplar ve bunları kendi veritabanındaki "Zararlı Yazılım İmzaları" ile karşılaştırır. Eşleşme durumunda dosyayı tespit eder ve güvenli bir şekilde karantinaya alır.

---

## 🚀 Özellikler

* **🔍 Dosya Tarama:** Kullanıcının seçtiği herhangi bir dosyanın taranması.
* **🔢 MD5 Hash Hesaplama:** `System.Security.Cryptography` kütüphanesi kullanılarak dosyanın benzersiz hash değerinin çıkarılması.
* **🦠 Tehdit Algılama:** Hesaplanan hash değerinin, yasaklı listesinde olup olmadığının kontrolü.
* **🚫 Karantina Mekanizması:** Zararlı olduğu tespit edilen dosyaların `Karantina` klasörüne taşınarak izole edilmesi.
* **📝 Loglama:** Taranan dosya yolu, hesaplanan hash değeri ve tarama sonucunun ekranda listelenmesi.

---

## 🛠️ Nasıl Çalışır? (Teknik Mantık)

1.  **Girdi:** Kullanıcı bir dosya seçer (Örn: `test.txt`).
2.  **İşlem (Hashing):** Program, dosyanın baytlarını okur ve MD5 algoritması ile 32 karakterlik bir Hexadecimal kod üretir.
    * *Örnek Hash:* `5E3F5927513C7B08035D8900E4878239`
3.  **Karşılaştırma:** Üretilen bu kod, programın içindeki `List<string> VirusImzalari` listesiyle karşılaştırılır.
4.  **Sonuç:**
    * Eğer kod listede varsa -> **🚨 VİRÜS!** (Dosya Karantina klasörüne taşınır).
    * Eğer kod listede yoksa -> **✅ TEMİZ.**

---

## 🧪 Nasıl Test Edilir? (Simülasyon)

Bu program gerçek virüsleri değil, mantığı test etmek için oluşturulmuş **Simülasyon Dosyalarını** yakalar. Test etmek için şu adımları izleyin:

1.  Uygulamayı çalıştırın.
2.  Masaüstünde yeni bir metin belgesi oluşturun.
3.  İçine **sadece** aşağıdaki metni yapıştırın ve kaydedin (Boşluk bırakmayın):
    ```text
    DENEME_VIRUS
    ```
4.  Programdaki **"Dosya Seç"** butonuna basıp bu dosyayı seçin.
5.  **"Taramayı Başlat"** butonuna basın.
6.  Programın dosyayı "Zararlı" olarak algılayıp `Karantina` klasörüne taşıdığını gözlemleyin.

---

## 📂 Proje Yapısı

```bash
AntivirusSimulator/
├── AntivirusSimulator.sln  # Solution Dosyası
├── AntivirusSimulator/
│   ├── Form1.cs            # Ana Kodlar (Backend)
│   ├── Form1.Designer.cs   # Tasarım Kodları
│   ├── Program.cs
│   └── bin/
│       └── Debug/
│           ├── AntivirusSimulator.exe
│           └── Karantina/  # (Otomatik Oluşturulur) Virüslü dosyalar buraya taşınır.
