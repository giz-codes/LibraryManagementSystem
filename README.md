# Library Management System
Bu proje, kurumsal standartlarda N-Tier (Katmanlı) Mimari kullanılarak geliştirilmiş bir API projesidir.

🛠 Kullanılan Teknolojiler
Framework: .NET 8.0
Database: MS SQL Server & Entity Framework Core
Documentation: Swagger / OpenAPI

🏗 Mimari Yapı (Layers)
Core: Entity (Varlık) tanımlamaları.
DataAccess: Veritabanı bağlantısı ve EF Core yapılandırması (Migrations).
Business: İş mantığının (Business Logic) yürütüldüğü ve Interface'lerin bulunduğu katman.
API: Dış dünyaya açılan Controller katmanı.

🚀 Öne Çıkan Özellikler
Dependency Injection: Bağımlılıkların yönetimi için servis kayıtları yapıldı.
Repository Pattern: Veri erişimi soyutlanarak daha sürdürülebilir bir yapı kuruldu.
Swagger: API uç noktaları test edilebilir hale getirildi.
