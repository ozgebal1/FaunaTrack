/* Hayvan Bakım - LocalDB şema dosyası
   Uygulama tabloları ilk açılışta otomatik kurar. Bu dosya teslim paketinde
   veritabanı yapısını incelemek veya SQL Server'da kurmak için eklenmiştir.
*/
IF DB_ID(N'FaunaTrackDb') IS NULL EXEC(N'CREATE DATABASE FaunaTrackDb');
GO
USE FaunaTrackDb;
GO

IF OBJECT_ID(N'dbo.Hayvanlar', N'U') IS NULL
CREATE TABLE dbo.Hayvanlar (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Tur NVARCHAR(80) NOT NULL,
    Ad NVARCHAR(100) NOT NULL,
    AltTurIrk NVARCHAR(100) NULL,
    DogumTarihi DATE NOT NULL,
    Cinsiyet NVARCHAR(20) NOT NULL,
    KayitTarihi DATETIME2 NOT NULL DEFAULT SYSDATETIME()
);
GO

IF OBJECT_ID(N'dbo.BeslenmeKayitlari', N'U') IS NULL
CREATE TABLE dbo.BeslenmeKayitlari (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    HayvanId INT NOT NULL REFERENCES dbo.Hayvanlar(Id),
    MamaYem NVARCHAR(120) NOT NULL,
    Miktar DECIMAL(10,2) NOT NULL,
    Birim NVARCHAR(20) NOT NULL,
    TarihSaat DATETIME2 NOT NULL,
    Notlar NVARCHAR(500) NULL
);
GO

IF OBJECT_ID(N'dbo.BakimKayitlari', N'U') IS NULL
CREATE TABLE dbo.BakimKayitlari (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    HayvanId INT NOT NULL REFERENCES dbo.Hayvanlar(Id),
    BakimIslemi NVARCHAR(120) NOT NULL,
    TarihSaat DATETIME2 NOT NULL,
    TekrarAraligi NVARCHAR(30) NOT NULL,
    Notlar NVARCHAR(500) NULL,
    Tamamlandi BIT NOT NULL DEFAULT 0
);
GO

IF OBJECT_ID(N'dbo.HijyenKayitlari', N'U') IS NULL
CREATE TABLE dbo.HijyenKayitlari (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    HayvanId INT NOT NULL REFERENCES dbo.Hayvanlar(Id),
    Islem NVARCHAR(120) NOT NULL,
    TarihSaat DATETIME2 NOT NULL,
    TekrarAraligi NVARCHAR(30) NOT NULL,
    Tamamlandi BIT NOT NULL DEFAULT 0,
    Notlar NVARCHAR(500) NULL
);
GO

IF OBJECT_ID(N'dbo.GelisimKayitlari', N'U') IS NULL
CREATE TABLE dbo.GelisimKayitlari (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    HayvanId INT NOT NULL REFERENCES dbo.Hayvanlar(Id),
    Tarih DATE NOT NULL,
    AgirlikGrami DECIMAL(10,2) NULL,
    UzunlukCm DECIMAL(10,2) NULL,
    Notlar NVARCHAR(1000) NULL,
    FotoDosyaAdi NVARCHAR(260) NULL,
    FotoVerisi VARBINARY(MAX) NULL
);
GO

IF OBJECT_ID(N'dbo.SaglikKayitlari', N'U') IS NULL
CREATE TABLE dbo.SaglikKayitlari (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    HayvanId INT NOT NULL REFERENCES dbo.Hayvanlar(Id),
    KayitTuru NVARCHAR(80) NOT NULL,
    Tarih DATE NOT NULL,
    Veteriner NVARCHAR(120) NULL,
    Teshis NVARCHAR(250) NULL,
    Tedavi NVARCHAR(250) NULL,
    Notlar NVARCHAR(500) NULL
);
GO

IF OBJECT_ID(N'dbo.SuTakibi', N'U') IS NULL
CREATE TABLE dbo.SuTakibi (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    HayvanId INT NOT NULL REFERENCES dbo.Hayvanlar(Id),
    SuIslemi NVARCHAR(50) NOT NULL,
    Tarih DATE NOT NULL,
    Saat TIME NOT NULL,
    SuMiktariMl DECIMAL(10,2) NULL,
    Notlar NVARCHAR(500) NULL,
    KayitTarihi DATETIME2 NOT NULL DEFAULT SYSDATETIME()
);
GO

IF OBJECT_ID(N'dbo.OrtamTakibi', N'U') IS NULL
CREATE TABLE dbo.OrtamTakibi (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Ortam NVARCHAR(100) NOT NULL,
    Tarih DATE NOT NULL,
    Saat TIME NOT NULL,
    Sicaklik DECIMAL(5,2) NULL,
    Nem DECIMAL(5,2) NULL,
    TemizlikDurumu NVARCHAR(50) NULL,
    Notlar NVARCHAR(500) NULL,
    KayitTarihi DATETIME2 NOT NULL DEFAULT SYSDATETIME()
);
GO

IF OBJECT_ID(N'dbo.UremeKayitlari', N'U') IS NULL
CREATE TABLE dbo.UremeKayitlari (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    HayvanId INT NOT NULL REFERENCES dbo.Hayvanlar(Id),
    EsHayvanId INT NULL REFERENCES dbo.Hayvanlar(Id),
    OlayTuru NVARCHAR(100) NOT NULL,
    Tarih DATE NOT NULL,
    YavruSayisi INT NOT NULL DEFAULT 0,
    Durum NVARCHAR(30) NOT NULL,
    Notlar NVARCHAR(500) NULL
);
GO

IF OBJECT_ID(N'dbo.YemStoklari', N'U') IS NULL
CREATE TABLE dbo.YemStoklari (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    HayvanId INT NULL,
    YemAdi NVARCHAR(120) NOT NULL,
    Miktar DECIMAL(12,2) NOT NULL DEFAULT 0,
    Birim NVARCHAR(20) NOT NULL,
    MinimumStok DECIMAL(12,2) NOT NULL DEFAULT 0,
    SonKullanmaTarihi DATE NULL,
    Notlar NVARCHAR(500) NULL,
    GuncellemeTarihi DATETIME2 NOT NULL DEFAULT SYSDATETIME(),
    CONSTRAINT FK_YemStoklari_Hayvanlar FOREIGN KEY (HayvanId) REFERENCES dbo.Hayvanlar(Id)
);
GO

IF COL_LENGTH(N'dbo.YemStoklari', N'HayvanId') IS NULL
    ALTER TABLE dbo.YemStoklari ADD HayvanId INT NULL;
GO

IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name=N'FK_YemStoklari_Hayvanlar')
    ALTER TABLE dbo.YemStoklari ADD CONSTRAINT FK_YemStoklari_Hayvanlar
        FOREIGN KEY (HayvanId) REFERENCES dbo.Hayvanlar(Id);
GO
