Employee Management System

Bu proje, bir şirketin departman, pozisyon ve çalışan bilgilerini yönetmek için geliştirilmiş bir Console tabanlı C# uygulamasıdır. Katmanlı mimari prensipleri kullanılarak tasarlanmıştır.

Kullanılan Teknolojiler ve Desenler

C# (.NET) – Uygulamanın temel programlama dili
Entity Framework Core – Veri erişimi ve ORM işlemleri
Repository Design Pattern – Veri erişim katmanında soyutlama ve tekrar kullanılabilirlik
Unit of Work – Tüm veri işlemlerini tek bir noktadan yönetme ve transaction kontrolü
DTO (Data Transfer Object) – Katmanlar arası veri transferinde güvenlik ve performans için kullanıldı
Lazy Loading – İlişkili verilerin yalnızca ihtiyaç duyulduğunda yüklenmesi

Özellikler

Departman ekleme, listeleme ve silme

Çalışan ekleme, listeleme ve silme

Pozisyon ekleme, listeleme ve silme

Soft Delete desteği

Katmanlı mimari (Core, Repository, Service, UI)

PROJE MİMARİSİ : 
- Core       :Temel Entity’ler ve Base sınıflar
- Repository : Veri erişimi (EF Core + Repository Pattern)
- Service    : İş mantığı katmanı (Unit of Work, DTO)
- UI         : Console tabanlı kullanıcı arayüzü

