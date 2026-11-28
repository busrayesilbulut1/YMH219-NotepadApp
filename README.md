# YMH219 - Not Defteri Uygulaması

Nesne Tabanlı Programlama (YMH 219) dersi kapsamında C# ve Windows Forms ile geliştirilmiş not defteri uygulamasıdır. Kullanıcı başlık ve içerikten oluşan notlar ekleyebilir, düzenleyebilir, silebilir ve arayabilir. Notlar JSON biçiminde dosyaya serileştirilerek saklanır; uygulama kapatılıp açıldığında otomatik olarak geri yüklenir.

- **Öğrenci Adı Soyadı:** Büşra Yeşilbulut
- **Öğrenci Numarası:** 240541094

## Kullanılan Teknolojiler

- C# / .NET 10, Windows Forms
- `System.IO` (`File`, `StreamWriter`): dosya okuma/yazma ve .txt dışa aktarma
- `System.Text.Json` (`JsonSerializer`): notların JSON olarak serileştirilmesi
- `List<Not>` koleksiyonu ve LINQ (arama/sıralama)
- Harici NuGet paketi kullanılmamıştır.

## Proje Yapısı

| Dosya | Açıklama |
|---|---|
| `Not.cs` | Bir notu temsil eden sınıf: `Id`, `Baslik`, `Icerik`, `OlusturmaTarihi`, `GuncellemeTarihi`. |
| `Form1.cs` | Arayüz olayları, not ekleme/güncelleme/silme, arama, JSON kaydetme/yükleme ve .txt dışa aktarma. |
| `Form1.Designer.cs` | Form kontrollerinin tasarımı. |

## Kurulum ve Çalıştırma

**Gereksinimler:** Windows işletim sistemi ve .NET 10 SDK veya .NET 10'u destekleyen Visual Studio (ör. Visual Studio 2026, ".NET masaüstü geliştirme" iş yükü ile).

### Visual Studio ile

1. Depoyu klonlayın:
   ```bash
   git clone [https://github.com/busrayesilbulut1/YMH219-NotepadApp.git](https://github.com/busrayesilbulut1/YMH219-NotepadApp.git)
