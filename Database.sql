CREATE DATABASE MailingListDb;
GO

USE MailingListDb;
GO

CREATE TABLE Countries (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Name NVARCHAR(100) NOT NULL
);

CREATE TABLE Cities (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Name NVARCHAR(100) NOT NULL,
    CountryId INT NOT NULL FOREIGN KEY REFERENCES Countries(Id)
);

CREATE TABLE Categories (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Name NVARCHAR(100) NOT NULL
);

CREATE TABLE Buyers (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    FullName NVARCHAR(200) NOT NULL,
    BirthDate DATE NOT NULL,
    Gender NVARCHAR(20) NOT NULL,
    Email NVARCHAR(200) NOT NULL,
    CountryId INT NOT NULL FOREIGN KEY REFERENCES Countries(Id),
    CityId INT NOT NULL FOREIGN KEY REFERENCES Cities(Id)
);

CREATE TABLE BuyerCategories (
    BuyerId INT NOT NULL FOREIGN KEY REFERENCES Buyers(Id),
    CategoryId INT NOT NULL FOREIGN KEY REFERENCES Categories(Id),
    PRIMARY KEY (BuyerId, CategoryId)
);

CREATE TABLE Promotions (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    ProductName NVARCHAR(200) NOT NULL,
    CategoryId INT NOT NULL FOREIGN KEY REFERENCES Categories(Id),
    CountryId INT NOT NULL FOREIGN KEY REFERENCES Countries(Id),
    StartDate DATE NOT NULL,
    EndDate DATE NOT NULL
);
GO

INSERT INTO Countries (Name) VALUES ('Україна'), ('Польща'), ('Німеччина');

INSERT INTO Cities (Name, CountryId) VALUES
('Київ', 1), ('Львів', 1), ('Варшава', 2), ('Берлін', 3);

INSERT INTO Categories (Name) VALUES
('Мобільні телефони'), ('Ноутбуки'), ('Кухонна техніка');

INSERT INTO Buyers (FullName, BirthDate, Gender, Email, CountryId, CityId) VALUES
('Шевченко Тарас Іванович', '1990-03-09', 'Чоловіча', 'shevchenko@example.com', 1, 1),
('Коваленко Олена Петрівна', '1995-07-14', 'Жіноча', 'kovalenko@example.com', 1, 2),
('Kowalski Jan', '1988-11-02', 'Чоловіча', 'kowalski@example.com', 2, 3),
('Muller Anna', '1992-05-20', 'Жіноча', 'muller@example.com', 3, 4);

INSERT INTO BuyerCategories (BuyerId, CategoryId) VALUES
(1, 1), (1, 2), (2, 3), (3, 1), (4, 2), (4, 3);

INSERT INTO Promotions (ProductName, CategoryId, CountryId, StartDate, EndDate) VALUES
('iPhone 15 знижка 10%', 1, 1, '2026-06-01', '2026-07-31'),
('Ноутбук Lenovo знижка 15%', 2, 1, '2026-06-15', '2026-08-15'),
('Блендер Bosch знижка 20%', 3, 2, '2026-07-01', '2026-07-31'),
('Смартфон Samsung знижка 12%', 1, 3, '2026-06-01', '2026-09-01');
GO
