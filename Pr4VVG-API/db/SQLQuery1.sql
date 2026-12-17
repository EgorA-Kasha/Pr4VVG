USE Marketplace;
GO

-- =========================================================
-- 1. РОЛИ (справочник)
-- Явные Id, чтобы можно было ставить DEFAULT в Users.RoleId.
-- Гость в БД не хранится — это анонимный вызов API без токена.
-- =========================================================
CREATE TABLE Roles (
    Id   INT          NOT NULL PRIMARY KEY,
    Name NVARCHAR(50) NOT NULL,
    CONSTRAINT UQ_Roles_Name UNIQUE (Name),
    CONSTRAINT CK_Roles_Id   CHECK (Id IN (1,2))
);
INSERT INTO Roles (Id, Name) VALUES
    (1, N'User'),
    (2, N'Admin');

-- =========================================================
-- 2. ПОЛЬЗОВАТЕЛИ
-- Пароль — только хэш (PBKDF2/BCrypt/SHA256+salt).
-- =========================================================
CREATE TABLE Users (
    Id           INT IDENTITY(1,1) PRIMARY KEY,
    Login        NVARCHAR(50)  NOT NULL,
    PasswordHash NVARCHAR(256) NOT NULL,
    RoleId       INT           NOT NULL
                 CONSTRAINT DF_Users_RoleId DEFAULT (1),
    CreatedAt    DATETIME2     NOT NULL CONSTRAINT DF_Users_CreatedAt DEFAULT SYSDATETIME(),
    CONSTRAINT UQ_Users_Login  UNIQUE (Login),
    CONSTRAINT FK_Users_Roles  FOREIGN KEY (RoleId) REFERENCES Roles(Id)
);
CREATE INDEX IX_Users_Role ON Users(RoleId);

-- =========================================================
-- 3. КАТЕГОРИИ
-- =========================================================
CREATE TABLE Categories (
    Id   INT IDENTITY(1,1) PRIMARY KEY,
    Name NVARCHAR(100) NOT NULL,
    CONSTRAINT UQ_Categories_Name UNIQUE (Name)
);

-- =========================================================
-- 4. ТОВАРЫ
-- ImagePath — только имя файла / путь (сама картинка в проекте).
-- AverageRating / RatingsCount денормализованы под триггер.
-- =========================================================
CREATE TABLE Products (
    Id              INT IDENTITY(1,1) PRIMARY KEY,
    Name            NVARCHAR(200)  NOT NULL,
    Price           DECIMAL(18,2)  NOT NULL CONSTRAINT CK_Products_Price CHECK (Price >= 0),
    Description     NVARCHAR(MAX)  NULL,
    CategoryId      INT            NOT NULL,
    ImagePath       NVARCHAR(260)  NULL,
    StockQuantity   INT            NOT NULL CONSTRAINT DF_Products_Stock DEFAULT (0)
                                   CONSTRAINT CK_Products_Stock CHECK (StockQuantity >= 0),
    ItemsPerPackage INT            NULL
                                   CONSTRAINT CK_Products_ItemsPerPackage
                                   CHECK (ItemsPerPackage IS NULL OR ItemsPerPackage > 0),
    IsAvailable     BIT            NOT NULL CONSTRAINT DF_Products_Available DEFAULT (1),
    AverageRating   float   NOT NULL CONSTRAINT DF_Products_Avg DEFAULT (0),
    RatingsCount    INT            NOT NULL CONSTRAINT DF_Products_Ratings DEFAULT (0),
    CONSTRAINT FK_Products_Category
        FOREIGN KEY (CategoryId) REFERENCES Categories(Id)
);
CREATE INDEX IX_Products_Category ON Products(CategoryId);
CREATE INDEX IX_Products_Name     ON Products(Name);
CREATE INDEX IX_Products_Price    ON Products(Price);

-- =========================================================
-- 5. ОТЗЫВЫ
-- IsDeleted — мягкое удаление некорректных отзывов админом.
-- Один пользователь — один отзыв на товар.
-- =========================================================
CREATE TABLE Reviews (
    Id         INT IDENTITY(1,1) PRIMARY KEY,
    ProductId  INT            NOT NULL,
    UserId     INT            NOT NULL,
    Rating     TINYINT        NOT NULL CONSTRAINT CK_Reviews_Rating CHECK (Rating BETWEEN 1 AND 5),
    Comment    NVARCHAR(1000) NULL,
    CreatedAt  DATETIME2      NOT NULL CONSTRAINT DF_Reviews_CreatedAt DEFAULT SYSDATETIME(),
    IsDeleted  BIT            NOT NULL CONSTRAINT DF_Reviews_Deleted DEFAULT (0),
    CONSTRAINT FK_Reviews_Product FOREIGN KEY (ProductId) REFERENCES Products(Id) ON DELETE CASCADE,
    CONSTRAINT FK_Reviews_User    FOREIGN KEY (UserId)    REFERENCES Users(Id),
    CONSTRAINT UQ_Reviews_User_Product UNIQUE (UserId, ProductId)
);
CREATE INDEX IX_Reviews_Product ON Reviews(ProductId);

-- =========================================================
-- 6. ИЗБРАННОЕ
-- =========================================================
CREATE TABLE Favorites (
    UserId    INT NOT NULL,
    ProductId INT NOT NULL,
    AddedAt   DATETIME2 NOT NULL CONSTRAINT DF_Favorites_AddedAt DEFAULT SYSDATETIME(),
    CONSTRAINT PK_Favorites PRIMARY KEY (UserId, ProductId),
    CONSTRAINT FK_Favorites_User    FOREIGN KEY (UserId)    REFERENCES Users(Id)    ON DELETE CASCADE,
    CONSTRAINT FK_Favorites_Product FOREIGN KEY (ProductId) REFERENCES Products(Id) ON DELETE CASCADE
);

-- =========================================================
-- 7. КОРЗИНА
-- =========================================================
CREATE TABLE CartItems (
    Id        INT IDENTITY(1,1) PRIMARY KEY,
    UserId    INT NOT NULL,
    ProductId INT NOT NULL,
    Quantity  INT NOT NULL CONSTRAINT CK_Cart_Quantity CHECK (Quantity > 0),
    CONSTRAINT FK_Cart_User    FOREIGN KEY (UserId)    REFERENCES Users(Id)    ON DELETE CASCADE,
    CONSTRAINT FK_Cart_Product FOREIGN KEY (ProductId) REFERENCES Products(Id),
    CONSTRAINT UQ_Cart_User_Product UNIQUE (UserId, ProductId)
);

-- =========================================================
-- 8. ПВЗ
-- =========================================================
CREATE TABLE PickupPoints (
    Id       INT IDENTITY(1,1) PRIMARY KEY,
    Name     NVARCHAR(100) NOT NULL,
    Address  NVARCHAR(300) NOT NULL,
    IsActive BIT NOT NULL CONSTRAINT DF_PP_IsActive DEFAULT (1)
);

-- =========================================================
-- 9. СТАТУСЫ ЗАКАЗОВ
-- =========================================================
CREATE TABLE OrderStatuses (
    Id   INT          PRIMARY KEY,
    Name NVARCHAR(50) NOT NULL,
    CONSTRAINT UQ_OrderStatuses_Name UNIQUE (Name)
);
INSERT INTO OrderStatuses (Id, Name) VALUES
    (1, N'Оформлен'),
    (2, N'В обработке'),
    (3, N'Передан в доставку'),
    (4, N'Готов к выдаче'),
    (5, N'Получен'),
    (6, N'Отменён');

INSERT INTO DeliveryMethods (Id, Name) VALUES
    (1, N'Самовывоз (ПВЗ)'),
    (2, N'Доставка по адресу');

-- =========================================================
-- 10. ЗАКАЗЫ
-- =========================================================
CREATE TABLE DeliveryMethods (
    Id   INT          NOT NULL PRIMARY KEY,
    Name NVARCHAR(50) NOT NULL,
);
CREATE TABLE Orders (
    Id              INT IDENTITY(1,1) PRIMARY KEY,
    UserId          INT           NOT NULL,
    CreatedAt       DATETIME2     NOT NULL CONSTRAINT DF_Orders_CreatedAt DEFAULT SYSDATETIME(),
    TotalPrice      float NOT NULL CONSTRAINT CK_Orders_Total CHECK (TotalPrice >= 0),
    DeliveryMethodId  int  NOT NULL,
    DeliveryAddress NVARCHAR(300) NULL,
    PickupPointId   INT           NULL,
    StatusId        INT           NOT NULL CONSTRAINT DF_Orders_Status DEFAULT (1),
    CONSTRAINT FK_Orders_User        FOREIGN KEY (UserId)        REFERENCES Users(Id),
    CONSTRAINT FK_Orders_PickupPoint FOREIGN KEY (PickupPointId) REFERENCES PickupPoints(Id),
    CONSTRAINT FK_Orders_Status      FOREIGN KEY (StatusId)      REFERENCES OrderStatuses(Id),
     CONSTRAINT FK_Orders_DeliveryMethod  FOREIGN KEY (DeliveryMethodId) REFERENCES DeliveryMethods(Id)
);
CREATE INDEX IX_Orders_User   ON Orders(UserId);
CREATE INDEX IX_Orders_Date   ON Orders(CreatedAt);
-- =========================================================
-- 11. ПОЗИЦИИ ЗАКАЗА
-- UnitPrice и ProductName — снимок на момент покупки.
-- =========================================================
CREATE TABLE OrderItems (
    Id          INT IDENTITY(1,1) PRIMARY KEY,
    OrderId     INT           NOT NULL,
    ProductId   INT           NOT NULL,
    ProductName NVARCHAR(200) NOT NULL,
    Quantity    INT           NOT NULL CONSTRAINT CK_OrderItems_Qty CHECK (Quantity > 0),
    UnitPrice   DECIMAL(18,2) NOT NULL CONSTRAINT CK_OrderItems_Price CHECK (UnitPrice >= 0),
    CONSTRAINT FK_OrderItems_Order   FOREIGN KEY (OrderId)   REFERENCES Orders(Id)   ON DELETE CASCADE,
    CONSTRAINT FK_OrderItems_Product FOREIGN KEY (ProductId) REFERENCES Products(Id)
);
CREATE INDEX IX_OrderItems_Order ON OrderItems(OrderId);

-- =========================================================
-- 12. ТРИГГЕР ПЕРЕСЧЁТА СРЕДНЕЙ ОЦЕНКИ
-- =========================================================
GO
CREATE OR ALTER TRIGGER TR_Reviews_RecalcRating
ON Reviews
AFTER INSERT, UPDATE, DELETE
AS
BEGIN
    SET NOCOUNT ON;

    ;WITH Affected AS (
        SELECT ProductId FROM inserted
        UNION
        SELECT ProductId FROM deleted
    )
    UPDATE p
       SET AverageRating = ISNULL(
               (SELECT AVG(CAST(r.Rating AS DECIMAL(3,2)))
                  FROM Reviews r
                 WHERE r.ProductId = p.Id AND r.IsDeleted = 0), 0),
           RatingsCount = (
               SELECT COUNT(*)
                 FROM Reviews r
                WHERE r.ProductId = p.Id AND r.IsDeleted = 0)
      FROM Products p
      JOIN Affected a ON a.ProductId = p.Id;
END;
GO
INSERT INTO Categories (Name) VALUES
    (N'Электроника'),
    (N'Книги'),
    (N'Одежда'),
    (N'Бытовая химия');

INSERT INTO PickupPoints (Name, Address) VALUES
    (N'ПВЗ Центральный', N'г. Москва, ул. Ленина, 10'),
    (N'ПВЗ Северный',    N'г. Москва, ул. Полярная, 25'),
    (N'ПВЗ Южный',       N'г. Москва, ул. Южная, 3');

INSERT INTO Products
    (Name, Price, Description, CategoryId, ImagePath, StockQuantity, ItemsPerPackage, IsAvailable)
VALUES
    (N'Смартфон X100',          29990.00, N'Смартфон с OLED-экраном', 1, N'smartphone_x100.jpg', 15, NULL, 1),
    (N'Наушники BT-Air',         3490.00, N'Беспроводные наушники',   1, N'bt_air.jpg',          40, NULL, 1),
    (N'Книга «SQL за 10 дней»',   890.00, N'Учебник по SQL',          2, N'sql_book.jpg',        25, NULL, 1),
    (N'Футболка х/б',             590.00, N'Хлопковая футболка',      3, N'tshirt.jpg',         100, NULL, 1),
    (N'Средство для посуды',      250.00, N'Концентрат 1л',           4, N'dish_soap.jpg',       60, 12,   1),
    (N'Салфетки универсальные',   120.00, N'Упаковка 100 шт.',        4, N'napkins.jpg',         80, 20,   1);
GO