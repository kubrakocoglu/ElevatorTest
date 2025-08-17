# ElevatorTest (C# WinForms + EF Core + SQLite)

Bu proje, **asansör kontrol ve simülasyon sistemi** geliştirmek için hazırlanmıştır.  
WinForms arayüzü, EF Core veritabanı entegrasyonu ve SQLite altyapısı ile gerçek dünyadaki asansör mantığını modellemeyi amaçlar.  

## Özellikler
- Katlardan çağrı yapılabilme (Up / Down butonları).
- Asansörün bulunduğu katın görsel olarak gösterilmesi.
- Çağrılar **RequestList** içinde saklanır, analiz edilir.
- **AnalyzeService** ile çağrıların analizi, **TaskService** ile görevlerin sırayla işlenmesi.
- EF Core + SQLite ile veritabanına kayıt (Requests, Logs).
- Asansör hedef kata ulaştığında kapı animasyonu (açık/kapalı resim).
- DataGridView üzerinden aktif/görev isteklerinin görüntülenmesi.

## Kullanılan Teknolojiler
- **C# .NET 8 / WinForms**
- **Entity Framework Core**
- **SQLite** (local database)
- **Migrations** ile otomatik tablo oluşturma
- **OOP ve katmanlı mimari** (RequestService, AnalyzeService, TaskService)

## Proje Yapısı
- `Models/` → Entity sınıfları (ElevatorRequest, ElevatorLog, AnalyzeLog…)
- `ElevatorDbContext.cs` → EF Core veritabanı context’i
- `Services/` → Request, Analyze ve Task servisleri
- `Form1.cs` → Ana WinForms arayüzü
- `Migrations/` → EF Core migration dosyaları

## Çalıştırma
1. Projeyi klonla:
   ```bash
   git clone https://github.com/<kullanıcı-adın>/ElevatorTest.git
