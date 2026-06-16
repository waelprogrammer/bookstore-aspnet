/* =================================================================
   NOVA BOOKS — Full database schema
   -----------------------------------------------------------------
   Creates every table the application needs, then seeds the lookup
   data (Roles + Categories). Run this ONCE against an empty BookDB,
   then run seed-books.sql to load the catalogue.

   HOW TO RUN (Visual Studio):
     1. View -> SQL Server Object Explorer
     2. Expand (localdb)\MSSQLLocalDB -> Databases -> BookDB
        (if BookDB is missing, attach App_Data\BookDB.mdf via
         "Add SQL Server" -> AttachDbFilename)
     3. Right-click BookDB -> New Query, paste this file, Execute.

   Every CREATE is guarded so the script is safe to re-run.
   ================================================================= */

/* ============================== CORE ============================== */

IF OBJECT_ID('Roles','U') IS NULL
CREATE TABLE Roles (
    RoleId   INT PRIMARY KEY IDENTITY(1,1),
    RoleName NVARCHAR(50) NOT NULL UNIQUE
);
GO

IF OBJECT_ID('Users','U') IS NULL
CREATE TABLE Users (
    UserId             INT PRIMARY KEY IDENTITY(1,1),
    FullName           NVARCHAR(150) NOT NULL,
    Email              NVARCHAR(150) NOT NULL UNIQUE,
    PasswordHash       NVARCHAR(300) NOT NULL,
    Phone              NVARCHAR(30),
    [Address]          NVARCHAR(300),
    RoleId             INT NOT NULL,
    -- Used by the forgot-password flow to prove account ownership.
    SecurityQuestion   NVARCHAR(200) NULL,
    SecurityAnswerHash NVARCHAR(300) NULL,
    FOREIGN KEY (RoleId) REFERENCES Roles(RoleId)
);
GO

IF OBJECT_ID('Categories','U') IS NULL
CREATE TABLE Categories (
    CategoryId   INT PRIMARY KEY IDENTITY(1,1),
    CategoryName NVARCHAR(100) NOT NULL UNIQUE
);
GO

IF OBJECT_ID('Books','U') IS NULL
CREATE TABLE Books (
    BookId        INT PRIMARY KEY IDENTITY(1,1),
    Title         NVARCHAR(250) NOT NULL,
    Author        NVARCHAR(150) NOT NULL,
    Reviewer      NVARCHAR(150),
    Publisher     NVARCHAR(150),
    Description   NVARCHAR(MAX),
    Price         DECIMAL(10,2) NOT NULL,
    StockQuantity INT DEFAULT 0,
    CategoryId    INT,
    ImageUrl      NVARCHAR(500),
    PublishDate   DATE,
    IsFeatured    BIT DEFAULT 0,
    FOREIGN KEY (CategoryId) REFERENCES Categories(CategoryId)
);
GO

IF OBJECT_ID('Cart','U') IS NULL
CREATE TABLE Cart (
    CartId   INT PRIMARY KEY IDENTITY(1,1),
    UserId   INT NOT NULL,
    BookId   INT NOT NULL,
    Quantity INT DEFAULT 1,
    FOREIGN KEY (UserId) REFERENCES Users(UserId),
    FOREIGN KEY (BookId) REFERENCES Books(BookId)
);
GO

IF OBJECT_ID('Orders','U') IS NULL
CREATE TABLE Orders (
    OrderId     INT PRIMARY KEY IDENTITY(1,1),
    UserId      INT NOT NULL,
    TotalAmount DECIMAL(10,2),
    OrderStatus NVARCHAR(50) DEFAULT 'Pending',
    CreatedAt   DATETIME DEFAULT GETDATE(),
    FOREIGN KEY (UserId) REFERENCES Users(UserId)
);
GO

IF OBJECT_ID('OrderItems','U') IS NULL
CREATE TABLE OrderItems (
    OrderItemId INT PRIMARY KEY IDENTITY(1,1),
    OrderId     INT NOT NULL,
    BookId      INT NOT NULL,
    Quantity    INT NOT NULL,
    Price       DECIMAL(10,2) NOT NULL,   -- price captured at purchase time
    FOREIGN KEY (OrderId) REFERENCES Orders(OrderId),
    FOREIGN KEY (BookId)  REFERENCES Books(BookId)
);
GO

IF OBJECT_ID('Reviews','U') IS NULL
CREATE TABLE Reviews (
    ReviewId INT PRIMARY KEY IDENTITY(1,1),
    UserId   INT NOT NULL,
    BookId   INT NOT NULL,
    Rating   INT CHECK (Rating >= 1 AND Rating <= 5),
    Comment  NVARCHAR(1000),
    FOREIGN KEY (UserId) REFERENCES Users(UserId),
    FOREIGN KEY (BookId) REFERENCES Books(BookId)
);
GO

IF OBJECT_ID('Payments','U') IS NULL
CREATE TABLE Payments (
    PaymentId     INT PRIMARY KEY IDENTITY(1,1),
    OrderId       INT NOT NULL,
    PaymentMethod NVARCHAR(50),
    PaymentStatus NVARCHAR(50),
    Amount        DECIMAL(10,2),
    PaymentDate   DATETIME DEFAULT GETDATE(),
    FOREIGN KEY (OrderId) REFERENCES Orders(OrderId)
);
GO

IF OBJECT_ID('Wishlist','U') IS NULL
CREATE TABLE Wishlist (
    WishlistId INT PRIMARY KEY IDENTITY(1,1),
    UserId     INT NOT NULL,
    BookId     INT NOT NULL,
    AddedAt    DATETIME DEFAULT GETDATE(),
    FOREIGN KEY (UserId) REFERENCES Users(UserId),
    FOREIGN KEY (BookId) REFERENCES Books(BookId)
);
GO

/* ========================= INVENTORY / AUDIT ========================= */

IF OBJECT_ID('Suppliers','U') IS NULL
CREATE TABLE Suppliers (
    SupplierId   INT PRIMARY KEY IDENTITY(1,1),
    SupplierName NVARCHAR(150) NOT NULL,
    ContactName  NVARCHAR(150),
    Email        NVARCHAR(150),
    Phone        NVARCHAR(30),
    [Address]    NVARCHAR(300),
    CreatedAt    DATETIME DEFAULT GETDATE()
);
GO

IF OBJECT_ID('StockMovements','U') IS NULL
CREATE TABLE StockMovements (
    MovementId   INT PRIMARY KEY IDENTITY(1,1),
    BookId       INT NOT NULL,
    MovementType NVARCHAR(20) NOT NULL,   -- In / Out / Adjustment
    Quantity     INT NOT NULL,
    SupplierId   INT NULL,
    Note         NVARCHAR(300),
    CreatedAt    DATETIME DEFAULT GETDATE(),
    UserId       INT NULL,
    FOREIGN KEY (BookId)     REFERENCES Books(BookId),
    FOREIGN KEY (SupplierId) REFERENCES Suppliers(SupplierId)
);
GO

IF OBJECT_ID('ActivityLogs','U') IS NULL
CREATE TABLE ActivityLogs (
    LogId     INT PRIMARY KEY IDENTITY(1,1),
    UserId    INT NULL,
    Action    NVARCHAR(100) NOT NULL,
    Details   NVARCHAR(500),
    CreatedAt DATETIME DEFAULT GETDATE()
);
GO

/* ===================== BOOK REQUESTS + NOTIFICATIONS ===================== */

IF OBJECT_ID('BookRequests','U') IS NULL
CREATE TABLE BookRequests (
    RequestId   INT PRIMARY KEY IDENTITY(1,1),
    UserId      INT NOT NULL,
    BookTitle   NVARCHAR(255) NOT NULL,
    Author      NVARCHAR(255) NOT NULL,
    ISBN        NVARCHAR(20)  NULL,
    Publisher   NVARCHAR(255) NULL,
    Description NVARCHAR(MAX) NULL,
    Category    NVARCHAR(255) NULL,
    PublishYear INT NULL,
    Status      NVARCHAR(50) DEFAULT 'Pending',  -- Pending / Found / Fulfilled / Rejected
    CreatedAt   DATETIME DEFAULT GETDATE(),
    UpdatedAt   DATETIME DEFAULT GETDATE(),
    AdminNotes  NVARCHAR(MAX) NULL,
    FOREIGN KEY (UserId) REFERENCES Users(UserId)
);
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_BookRequests_UserId')
    CREATE INDEX IX_BookRequests_UserId    ON BookRequests(UserId);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_BookRequests_Status')
    CREATE INDEX IX_BookRequests_Status    ON BookRequests(Status);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_BookRequests_CreatedAt')
    CREATE INDEX IX_BookRequests_CreatedAt ON BookRequests(CreatedAt DESC);
GO

IF OBJECT_ID('Notifications','U') IS NULL
CREATE TABLE Notifications (
    NotificationId INT PRIMARY KEY IDENTITY(1,1),
    UserId         INT NOT NULL,
    -- Nullable: order-status notifications are not tied to a book request.
    BookRequestId  INT NULL,
    BookId         INT NULL,
    Title          NVARCHAR(255) NOT NULL,
    Message        NVARCHAR(MAX) NOT NULL,
    Type           NVARCHAR(50) DEFAULT 'BookFound',  -- BookFound / BookAdded / Order / General
    IsRead         BIT DEFAULT 0,
    CreatedAt      DATETIME DEFAULT GETDATE(),
    FOREIGN KEY (UserId)        REFERENCES Users(UserId),
    FOREIGN KEY (BookRequestId) REFERENCES BookRequests(RequestId),
    FOREIGN KEY (BookId)        REFERENCES Books(BookId)
);
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_Notifications_UserId')
    CREATE INDEX IX_Notifications_UserId    ON Notifications(UserId);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_Notifications_IsRead')
    CREATE INDEX IX_Notifications_IsRead    ON Notifications(IsRead);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_Notifications_CreatedAt')
    CREATE INDEX IX_Notifications_CreatedAt ON Notifications(CreatedAt DESC);
GO

/* ============================== SEED ============================== */

IF NOT EXISTS (SELECT 1 FROM Roles WHERE RoleName='Admin')    INSERT INTO Roles (RoleName) VALUES ('Admin');
IF NOT EXISTS (SELECT 1 FROM Roles WHERE RoleName='Customer') INSERT INTO Roles (RoleName) VALUES ('Customer');
GO

IF NOT EXISTS (SELECT 1 FROM Categories WHERE CategoryName='Fiction')     INSERT INTO Categories VALUES ('Fiction');
IF NOT EXISTS (SELECT 1 FROM Categories WHERE CategoryName='Mystery')     INSERT INTO Categories VALUES ('Mystery');
IF NOT EXISTS (SELECT 1 FROM Categories WHERE CategoryName='Sci-Fi')      INSERT INTO Categories VALUES ('Sci-Fi');
IF NOT EXISTS (SELECT 1 FROM Categories WHERE CategoryName='Non-Fiction') INSERT INTO Categories VALUES ('Non-Fiction');
IF NOT EXISTS (SELECT 1 FROM Categories WHERE CategoryName='Action')      INSERT INTO Categories VALUES ('Action');
IF NOT EXISTS (SELECT 1 FROM Categories WHERE CategoryName='Biography')   INSERT INTO Categories VALUES ('Biography');
GO

PRINT '----------------------------------------------------------------';
PRINT 'Schema installed. Next:';
PRINT '  1. Run seed-books.sql to load the catalogue.';
PRINT '  2. Register an account at /Pages/Register.aspx, then make it admin:';
PRINT '       UPDATE Users SET RoleId = (SELECT RoleId FROM Roles WHERE RoleName=''Admin'')';
PRINT '        WHERE Email = ''you@example.com'';';
PRINT '----------------------------------------------------------------';
GO
