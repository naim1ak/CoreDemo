🧠 CoreDemo - ASP.NET MVC 5.0 Layered Architecture Blog & Writer Platform

CoreDemo, ASP.NET Core MVC, N-Tier Architecture, Entity Framework Code First, Identity, FluentValidation ve JWT API teknolojileri kullanılarak geliştirilmiş çok katmanlı bir blog ve yazar yönetim platformudur.

Bu proje, modern yazılım mimarisi prensiplerini öğrenmek ve uygulamak amacıyla geliştirilmiştir. Sistem içerisinde blog yönetimi, kategori yönetimi, mesajlaşma, bildirim sistemi, kullanıcı kimlik doğrulama ve admin paneli gibi birçok yapı bulunmaktadır.

🎯 Proje Amacı

Bu proje;

✅ Katmanlı mimariyi uygulamalı öğrenmek
✅ Repository Pattern ve Generic yapı kullanımı
✅ Entity Framework Code First yaklaşımı
✅ ASP.NET Core Identity ile kullanıcı yönetimi
✅ FluentValidation ile validasyon süreçleri
✅ ViewComponent ile modüler UI geliştirme
✅ JWT Authentication ile API güvenliği
✅ Admin & Writer panel mimarisi oluşturma

amaçlarıyla geliştirilmiştir.

🏗️ Proje Mimarisi

Proje N-Tier Architecture (Katmanlı Mimari) kullanılarak geliştirilmiştir.

Presentation Layer (CoreDemo)
        ↓
Business Layer
        ↓
Data Access Layer
        ↓
Entity Layer
        ↓
Core Layer (Ortak altyapı)

📂 Solution Yapısı

Solution toplam 5 projeden oluşmaktadır.

📌 1 — CoreDemo (Presentation Layer)

Kullanıcı arayüzü, controller yönetimi, ViewComponent yapıları ve UI işlemlerini içerir.

📁 Areas

Admin paneline ait controller ve view yapıları bulunmaktadır.

📁 Controllers

Kullanıcı isteklerini karşılayan ana controller sınıfları.

📁 Models

ViewModel ve UI veri modelleri içerir.

📁 ViewComponents

UI içerisinde tekrar kullanılabilir bileşenler.

📁 Views

Razor View Engine ile geliştirilmiş kullanıcı arayüzleri.

📁 wwwroot

Statik dosyalar (CSS, JS, tema dosyaları).

📁 Data

UI tarafına ait veri model sınıfları.

📁 Shared Layouts

_Layout.cshtml

AdminLayout.cshtml

WriterLayout.cshtml

UserLayout.cshtml

📌 2 — BusinessLayer

İş kurallarının yönetildiği katmandır.

📁 Abstract

Servis interface tanımları.

📁 Concrete

Interface implementasyonları.

📁 ValidationRules

FluentValidation kullanılarak yazılmış validasyon kuralları.

📌 3 — DataAccessLayer

Veritabanı CRUD işlemlerinin yönetildiği katman.

📁 Abstract

DAL interface yapıları.

📁 Concrete
EntityFramework

EF tabanlı repository sınıfları.

📁 Repositories

Generic repository implementasyonu.

📁 Context

Entity Framework DbContext sınıfı.

📁 Migrations

Code First migration dosyaları.

📌 4 — EntityLayer

Veritabanı tablolarını temsil eden entity sınıfları.

📌 5 — CoreLayer

Projede ortak kullanılan altyapı kodlarını barındırır.

Bu katman diğer katmanlardan bağımsız olarak çalışır.

📌 6 — jwt_core_project_camp (API Katmanı)

JWT Authentication kullanılan Web API projesidir.

Swagger ve JWT tabanlı authentication yapısı bulunmaktadır.

⚙️ Kullanılan Teknolojiler
Backend

ASP.NET Core MVC

Entity Framework Core

ASP.NET Core Identity

JWT Authentication

FluentValidation

Repository Pattern

Generic Repository Pattern

N-Tier Architecture

Frontend

Razor View Engine

Bootstrap

jQuery

Ajax

Chart yapıları

Database

MSSQL Server

Entity Framework Code First

Tools & Libraries

X.PagedList

ClosedXML

Swashbuckle (Swagger)

🚀 Öne Çıkan Teknik Özellikler

✅ Katmanlı Mimari
✅ Generic Repository Kullanımı
✅ FluentValidation ile Validasyon
✅ Identity ile Authentication & Authorization
✅ ViewComponent ile Modüler UI
✅ Admin Area Yapısı
✅ JWT API Entegrasyonu
✅ Migration Yönetimi
✅ Pagination Desteği
✅ Excel Export İşlemleri

🔐 Kimlik Doğrulama

Proje içerisinde:

ASP.NET Core Identity

Role & Claim yönetimi

JWT Authentication (API tarafında)

kullanılmıştır.

📊 ViewComponent Kullanımı

Projede ViewComponent yapısı ile:

Dashboard istatistikleri

Blog listeleri

Bildirim bileşenleri

Kategori listeleri

modüler şekilde geliştirilmiştir.

🧪 Validasyon Yönetimi

FluentValidation kullanılarak:

Blog doğrulamaları

Kategori doğrulamaları

Writer doğrulamaları

Business katmanında uygulanmıştır.

🗄️ Veritabanı Yönetimi

Entity Framework Code First yaklaşımı kullanılmıştır.

Migration yapısı:

InitCreate

Writer-Blog relation

Newsletter tablosu

Notification tablosu

Message tabloları

Identity yapı güncellemeleri
