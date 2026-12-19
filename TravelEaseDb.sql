-- TravelEase | SQL Server | 19.12.2026
-- SSMS-də bütün faylı bir dəfə icra edin. Hesablar yalnız lokal sınaq üçündür.
USE [master];
GO
IF DB_ID(N'TravelEaseDb') IS NULL
    EXEC(N'CREATE DATABASE [TravelEaseDb]');
GO
USE [TravelEaseDb];
GO
SET XACT_ABORT ON;
SET NOCOUNT ON;

IF DB_NAME() <> N'TravelEaseDb' OR EXISTS (SELECT 1 FROM sys.tables WHERE is_ms_shipped = 0)
    THROW 50001, N'İdxal üçün boş TravelEaseDb bazası lazımdır. Mövcud məlumatlar saxlanıldı.', 1;

BEGIN TRANSACTION;

CREATE TABLE [dbo].[Tours] (
    [Id] int NOT NULL IDENTITY,
    [Name] nvarchar(150) NOT NULL,
    [Destination] nvarchar(100) NOT NULL,
    [StartDate] date NOT NULL,
    [Price] decimal(18,2) NOT NULL,
    [Capacity] int NOT NULL,
    CONSTRAINT [PK_Tours] PRIMARY KEY ([Id])
);

CREATE TABLE [dbo].[Users] (
    [Id] int NOT NULL IDENTITY,
    [FullName] nvarchar(150) NOT NULL,
    [Email] nvarchar(255) COLLATE Latin1_General_100_CI_AS NOT NULL,
    [Password] nvarchar(max) NOT NULL,
    CONSTRAINT [PK_Users] PRIMARY KEY ([Id])
);

CREATE TABLE [dbo].[Bookings] (
    [Id] int NOT NULL IDENTITY,
    [UserId] int NOT NULL,
    [TourId] int NOT NULL,
    [CustomerName] nvarchar(150) NOT NULL,
    [SeatCount] int NOT NULL,
    [UnitPrice] decimal(18,2) NOT NULL,
    [TotalPrice] decimal(28,2) NOT NULL,
    [Status] nvarchar(20) NOT NULL,
    [CreatedAt] datetime NOT NULL,
    [UpdatedAt] datetime NULL,
    CONSTRAINT [PK_Bookings] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_Bookings_Tours_TourId] FOREIGN KEY ([TourId]) REFERENCES [dbo].[Tours] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_Bookings_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [dbo].[Users] ([Id]) ON DELETE NO ACTION
);

CREATE INDEX [IX_Bookings_TourId] ON [dbo].[Bookings] ([TourId]);

CREATE INDEX [IX_Bookings_UserId] ON [dbo].[Bookings] ([UserId]);

CREATE UNIQUE INDEX [IX_Users_Email] ON [dbo].[Users] ([Email]);

CREATE TABLE [dbo].[__EFMigrationsHistory] (
    [MigrationId] nvarchar(150) NOT NULL,
    [ProductVersion] nvarchar(32) NOT NULL,
    CONSTRAINT [PK___EFMigrationsHistory] PRIMARY KEY ([MigrationId])
);

INSERT INTO dbo.__EFMigrationsHistory (MigrationId, ProductVersion) VALUES
(N'20261212094027_ConnectionSqlDB', N'10.0.16'),
(N'20261212100856_RemoveUserRoles', N'10.0.16'),
(N'20261217104312_AddBookingTotalPriceAndUpdatedAt', N'10.0.16'),
(N'20261217104732_AddBookingUnitPrice', N'10.0.16'),
(N'20261219080834_UseDateTimeForBookingDates', N'10.0.16');

SET IDENTITY_INSERT dbo.Tours ON;
INSERT INTO dbo.Tours (Id, Name, Destination, StartDate, Price, Capacity) VALUES
(1,  N'Şahdağ',      N'Qusar',     '20270109', 85.00, 18),
(4,  N'Quba',        N'Qəçrəş',    '20270115', 250.00, 12),
(5,  N'Qax',         N'İlisu',     '20270123', 65.00, 16),
(6,  N'Tufandağ',    N'Qəbələ',    '20270130', 95.00, 20),
(7,  N'İçərişəhər',  N'Bakı',      '20270206', 25.00, 10),
(8,  N'Karvansaray', N'Şəki',      '20270213', 75.00, 18),
(9,  N'Kapadokya',   N'Nevşehir',  '20270220', 695.00, 14),
(10, N'Göygöl',      N'Gəncə',     '20270227', 89.00, 22),
(11, N'Nohurgöl',    N'Qəbələ',    '20270306', 55.00, 24),
(12, N'Bosfor',      N'İstanbul',  '20270313', 549.00, 16),
(13, N'Novruz',      N'Şamaxı',    '20270320', 120.00, 30),
(14, N'Xınalıq',     N'Quba',      '20270327', 79.00, 6);
SET IDENTITY_INSERT dbo.Tours OFF;

INSERT INTO dbo.Users (FullName, Email, [Password]) VALUES
(N'Aysel Əliyeva', N'demo@example.com', N'Demo123!'),
(N'Murad Məmmədov', N'demo2@example.com', N'Demo123!');

INSERT INTO dbo.Bookings
    (UserId, TourId, CustomerName, SeatCount, UnitPrice, TotalPrice, Status, CreatedAt, UpdatedAt)
VALUES
    (1, 4, N'Leyla Həsənova', 9, 250.00, 2000.00, N'Cancelled',
     '2026-12-15T22:57:41.260', '2026-12-17T15:21:51.377');

COMMIT;
PRINT N'TravelEaseDb hazırdır.';
GO
