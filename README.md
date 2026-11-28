# 📚 Kütüphane Yönetim ve Takip Sistemi (Web API)

Bu proje, kurumsal backend mimarisi standartlarına uygun olarak geliştirilmiş; kitap envanteri, üyeler, emanet/ödünç alma ve iade süreçlerini yöneten kapsamlı bir **RESTful Web API** uygulamasıdır.

---

## 🛠️ Kullanılan Teknolojiler ve Mimariler

- **Çalışma Zamanı & Dil:** .NET Core / C#
- **API Mimarisi:** ASP.NET Core Web API (RESTful)
- **Mimari Yaklaşım:** Çok Katmanlı Mimari (N-Tier Architecture), Repository Pattern, Service Layer
- **Veri Erişimi (ORM):** Entity Framework Core (Code-First)
- **Veritabanı:** Microsoft SQL Server
- **Veri Transferi:** DTO (Data Transfer Object) Deseni
- **Güvenlik & Yetkilendirme:** JWT (JSON Web Token) tabanlı Kimlik Doğrulama
- **Bağımlılık Enjeksiyonu:** Dependency Injection (IoC)
- **Dokümantasyon & Test:** Swagger / OpenAPI

---

## 🏛️ Mimari Katman Yapısı

Proje, sorumlulukların net bir şekilde ayrılması (Separation of Concerns) amacıyla katmanlı yapıda tasarlanmıştır:

- **API:** HTTP isteklerini (GET, POST, PUT, DELETE) karşılayan Controller'lar ve middleware yapılandırmaları.
- **Business:** İş kuralları, doğrulama (validation) mekanizmaları, Service arayüzleri ve iş mantığı implementasyonları.
- **DataAccess:** Entity Framework Core `DbContext`, Generic Repository yapıları ve veritabanı migration süreçleri.
- **Entities & DTOs:** Veritabanı tablo modelleri ve katmanlar arası veri transferini güvenli kılan DTO sınıfları.

---

## 🚀 Başlangıç ve Kurulum

Projeyi yerel ortamınızda ayağa kaldırmak için:

1. **Repoyu klonlayın:**
   ```bash
   git clone [https://github.com/gylmze-sys/LibraryManagementSystem.git](https://github.com/gylmze-sys/LibraryManagementSystem.git)
