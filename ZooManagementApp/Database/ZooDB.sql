IF DB_ID('ZooDB') IS NOT NULL
BEGIN
    ALTER DATABASE ZooDB SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE ZooDB;
END
GO

CREATE DATABASE ZooDB;
GO

USE ZooDB;
GO

CREATE TABLE Roles (
    Id INT PRIMARY KEY IDENTITY(1,1),
    RoleName NVARCHAR(50) NOT NULL UNIQUE
);

CREATE TABLE Users (
    Id INT PRIMARY KEY IDENTITY(1,1),
    Username NVARCHAR(50) NOT NULL UNIQUE,
    Password NVARCHAR(100) NOT NULL,
    FullName NVARCHAR(100) NOT NULL,
    RoleId INT NOT NULL FOREIGN KEY REFERENCES Roles(Id)
);

CREATE TABLE Enclosures (
    Id INT PRIMARY KEY IDENTITY(1,1),
    Name NVARCHAR(100) NOT NULL,
    ZoneType NVARCHAR(50) NOT NULL,
    Capacity INT NOT NULL
);

CREATE TABLE Animals (
    Id INT PRIMARY KEY IDENTITY(1,1),
    Name NVARCHAR(100) NOT NULL,
    Species NVARCHAR(100) NOT NULL,
    BirthYear INT NOT NULL,
    Gender NVARCHAR(10) CHECK (Gender IN (N'М', N'Ж')),
    HealthStatus NVARCHAR(50) DEFAULT N'Здоров',
    EnclosureId INT FOREIGN KEY REFERENCES Enclosures(Id) ON DELETE SET NULL
);

INSERT INTO Roles (RoleName) VALUES
(N'Администратор'),
(N'Ветеринар'),
(N'Кипер');

INSERT INTO Users (Username, Password, FullName, RoleId) VALUES
(N'admin',  N'123456', N'Иванов И.И.', 1),
(N'vet',    N'123456', N'Петрова А.В.', 2),
(N'keeper', N'123456', N'Сидоров А.С.', 3);

INSERT INTO Enclosures (Name, ZoneType, Capacity) VALUES
(N'Саванна №1',     N'Открытый вольер', 10),
(N'Террариум №2',   N'Закрытый бокс',   5),
(N'Птичник',        N'Авиарий',         25);

INSERT INTO Animals (Name, Species, BirthYear, Gender, HealthStatus, EnclosureId) VALUES
(N'Симба',  N'Лев',            2019, N'М', N'Здоров',     1),
(N'Нала',   N'Лев',            2020, N'Ж', N'Здоров',     1),
(N'Каа',    N'Тигровый питон', 2021, N'Ж', N'На лечении', 2),
(N'Гоша',   N'Попугай Ара',    2020, N'М', N'Здоров',     3),
(N'Кеша',   N'Попугай Ара',    2022, N'М', N'Карантин',   3),
(N'Шерхан', N'Амурский тигр',  2018, N'М', N'На лечении', 1),
(N'Даша',   N'Черепаха',       2015, N'Ж', N'Здоров',     2);