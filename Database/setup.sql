/* =========================================================================
   NOVA BOOKS — ONE-FILE DATABASE SETUP
   -------------------------------------------------------------------------
   Run this ONE file to build the whole database from scratch:
       - drops any existing tables (so you start 100% clean)
       - creates every table the app needs
       - seeds Roles + Categories
       - loads the book catalogue (40 titles)

   Because it drops the tables first, running it also REMOVES ALL OLD USERS.
   After it finishes, just register new accounts on the website - their
   passwords are stored with BCrypt automatically.

   -------------------------------------------------------------------------
   HOW TO RUN
     1. Open SQL Server Management Studio (SSMS) - or in Visual Studio use
        View -> SQL Server Object Explorer.
     2. Make sure the correct database (e.g. BookDB) is selected at the top.
     3. Open this file, then press Execute (F5).

   To make the first account an admin, register on the site, then run:
       UPDATE Users SET RoleId = (SELECT RoleId FROM Roles WHERE RoleName='Admin')
        WHERE Email = 'you@example.com';

   *** WARNING: this DELETES all existing data every time you run it. ***
   ========================================================================= */


/* ============================ 1) DROP (clean slate) ============================ */
/* Child tables are dropped before the tables they point at (foreign keys). */

IF OBJECT_ID('Notifications','U')  IS NOT NULL DROP TABLE Notifications;
IF OBJECT_ID('Payments','U')       IS NOT NULL DROP TABLE Payments;
IF OBJECT_ID('OrderItems','U')     IS NOT NULL DROP TABLE OrderItems;
IF OBJECT_ID('StockMovements','U') IS NOT NULL DROP TABLE StockMovements;
IF OBJECT_ID('Reviews','U')        IS NOT NULL DROP TABLE Reviews;
IF OBJECT_ID('Wishlist','U')       IS NOT NULL DROP TABLE Wishlist;
IF OBJECT_ID('Cart','U')           IS NOT NULL DROP TABLE Cart;
IF OBJECT_ID('BookRequests','U')   IS NOT NULL DROP TABLE BookRequests;
IF OBJECT_ID('Orders','U')         IS NOT NULL DROP TABLE Orders;
IF OBJECT_ID('ActivityLogs','U')   IS NOT NULL DROP TABLE ActivityLogs;
IF OBJECT_ID('Books','U')          IS NOT NULL DROP TABLE Books;
IF OBJECT_ID('Users','U')          IS NOT NULL DROP TABLE Users;
IF OBJECT_ID('Suppliers','U')      IS NOT NULL DROP TABLE Suppliers;
IF OBJECT_ID('Categories','U')     IS NOT NULL DROP TABLE Categories;
IF OBJECT_ID('Roles','U')          IS NOT NULL DROP TABLE Roles;
GO


/* ============================ 2) CORE TABLES ============================ */

CREATE TABLE Roles (
    RoleId   INT PRIMARY KEY IDENTITY(1,1),
    RoleName NVARCHAR(50) NOT NULL UNIQUE
);
GO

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

CREATE TABLE Categories (
    CategoryId   INT PRIMARY KEY IDENTITY(1,1),
    CategoryName NVARCHAR(100) NOT NULL UNIQUE
);
GO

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

CREATE TABLE Cart (
    CartId   INT PRIMARY KEY IDENTITY(1,1),
    UserId   INT NOT NULL,
    BookId   INT NOT NULL,
    Quantity INT DEFAULT 1,
    FOREIGN KEY (UserId) REFERENCES Users(UserId),
    FOREIGN KEY (BookId) REFERENCES Books(BookId)
);
GO

CREATE TABLE Orders (
    OrderId     INT PRIMARY KEY IDENTITY(1,1),
    UserId      INT NOT NULL,
    TotalAmount DECIMAL(10,2),
    OrderStatus NVARCHAR(50) DEFAULT 'Pending',
    CreatedAt   DATETIME DEFAULT GETDATE(),
    FOREIGN KEY (UserId) REFERENCES Users(UserId)
);
GO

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

CREATE TABLE ActivityLogs (
    LogId     INT PRIMARY KEY IDENTITY(1,1),
    UserId    INT NULL,
    Action    NVARCHAR(100) NOT NULL,
    Details   NVARCHAR(500),
    CreatedAt DATETIME DEFAULT GETDATE()
);
GO

/* ===================== BOOK REQUESTS + NOTIFICATIONS ===================== */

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

CREATE INDEX IX_BookRequests_UserId    ON BookRequests(UserId);
CREATE INDEX IX_BookRequests_Status    ON BookRequests(Status);
CREATE INDEX IX_BookRequests_CreatedAt ON BookRequests(CreatedAt DESC);
GO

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

CREATE INDEX IX_Notifications_UserId    ON Notifications(UserId);
CREATE INDEX IX_Notifications_IsRead    ON Notifications(IsRead);
CREATE INDEX IX_Notifications_CreatedAt ON Notifications(CreatedAt DESC);
GO


/* ============================ 3) SEED LOOKUP DATA ============================ */

INSERT INTO Roles (RoleName) VALUES ('Admin');
INSERT INTO Roles (RoleName) VALUES ('Customer');
GO

INSERT INTO Categories (CategoryName) VALUES
    ('Fiction'), ('Mystery'), ('Sci-Fi'), ('Non-Fiction'), ('Action'), ('Biography');
GO


/* ============================ 4) SEED BOOK CATALOGUE ============================ */

DECLARE @Fic INT = (SELECT CategoryId FROM Categories WHERE CategoryName='Fiction');
DECLARE @Mys INT = (SELECT CategoryId FROM Categories WHERE CategoryName='Mystery');
DECLARE @Sci INT = (SELECT CategoryId FROM Categories WHERE CategoryName='Sci-Fi');
DECLARE @Non INT = (SELECT CategoryId FROM Categories WHERE CategoryName='Non-Fiction');
DECLARE @Act INT = (SELECT CategoryId FROM Categories WHERE CategoryName='Action');
DECLARE @Bio INT = (SELECT CategoryId FROM Categories WHERE CategoryName='Biography');

/* ---------------- FICTION ---------------- */
INSERT INTO Books (Title,Author,Publisher,Description,Price,StockQuantity,CategoryId,ImageUrl,PublishDate,IsFeatured)
VALUES ('1984','George Orwell','Secker & Warburg',
   'A dystopian masterpiece set in a totalitarian society ruled by the Party and its leader Big Brother. Winston Smith works at the Ministry of Truth.',
   12.99, 35, @Fic, 'https://covers.openlibrary.org/b/isbn/9780451524935-L.jpg', '1949-06-08', 1);

INSERT INTO Books (Title,Author,Publisher,Description,Price,StockQuantity,CategoryId,ImageUrl,PublishDate,IsFeatured)
VALUES ('To Kill a Mockingbird','Harper Lee','J. B. Lippincott & Co.',
   'A novel of warmth and humor despite dealing with serious issues of rape and racial inequality. Narrated by young Scout Finch.',
   14.50, 24, @Fic, 'https://covers.openlibrary.org/b/isbn/9780061120084-L.jpg', '1960-07-11', 1);

INSERT INTO Books (Title,Author,Publisher,Description,Price,StockQuantity,CategoryId,ImageUrl,PublishDate,IsFeatured)
VALUES ('The Great Gatsby','F. Scott Fitzgerald','Charles Scribner''s Sons',
   'The story of Jay Gatsby and his obsession with Daisy Buchanan, set against the decadent backdrop of Long Island in the Jazz Age.',
   11.99, 30, @Fic, 'https://covers.openlibrary.org/b/isbn/9780743273565-L.jpg', '1925-04-10', 1);

INSERT INTO Books (Title,Author,Publisher,Description,Price,StockQuantity,CategoryId,ImageUrl,PublishDate,IsFeatured)
VALUES ('Pride and Prejudice','Jane Austen','T. Egerton, Whitehall',
   'Elizabeth Bennet must navigate manners, morality, and marriage in early-19th-century England, sparring with the proud Mr. Darcy.',
   10.99, 28, @Fic, 'https://covers.openlibrary.org/b/isbn/9780141439518-L.jpg', '1813-01-28', 0);

INSERT INTO Books (Title,Author,Publisher,Description,Price,StockQuantity,CategoryId,ImageUrl,PublishDate,IsFeatured)
VALUES ('One Hundred Years of Solitude','Gabriel Garcia Marquez','Editorial Sudamericana',
   'The multi-generational story of the Buendia family in the fictional town of Macondo — magical realism at its peak.',
   16.99, 18, @Fic, 'https://covers.openlibrary.org/b/isbn/9780060883287-L.jpg', '1967-05-30', 0);

INSERT INTO Books (Title,Author,Publisher,Description,Price,StockQuantity,CategoryId,ImageUrl,PublishDate,IsFeatured)
VALUES ('The Kite Runner','Khaled Hosseini','Riverhead Books',
   'A story of friendship, betrayal, and redemption set against the backdrop of Afghanistan''s tumultuous history.',
   13.50, 22, @Fic, 'https://covers.openlibrary.org/b/isbn/9781594631931-L.jpg', '2003-05-29', 1);

INSERT INTO Books (Title,Author,Publisher,Description,Price,StockQuantity,CategoryId,ImageUrl,PublishDate,IsFeatured)
VALUES ('The Book Thief','Markus Zusak','Knopf',
   'Narrated by Death, the story follows Liesel Meminger, a girl living in Nazi Germany who discovers the power of words and books.',
   13.99, 19, @Fic, 'https://covers.openlibrary.org/b/isbn/9780375842207-L.jpg', '2005-09-01', 0);

INSERT INTO Books (Title,Author,Publisher,Description,Price,StockQuantity,CategoryId,ImageUrl,PublishDate,IsFeatured)
VALUES ('Little Fires Everywhere','Celeste Ng','Penguin Press',
   'In Shaker Heights, Ohio, the picture-perfect Richardson family is upended by the arrival of mysterious Mia Warren and her daughter.',
   15.00, 16, @Fic, 'https://covers.openlibrary.org/b/isbn/9780735224292-L.jpg', '2017-09-12', 0);

/* ---------------- MYSTERY ---------------- */
INSERT INTO Books (Title,Author,Publisher,Description,Price,StockQuantity,CategoryId,ImageUrl,PublishDate,IsFeatured)
VALUES ('Gone Girl','Gillian Flynn','Crown Publishing',
   'On a warm summer morning in Missouri, Nick Dunne''s clever and beautiful wife Amy disappears. A psychological thriller masterpiece.',
   14.99, 26, @Mys, 'https://covers.openlibrary.org/b/isbn/9780307588371-L.jpg', '2012-06-05', 1);

INSERT INTO Books (Title,Author,Publisher,Description,Price,StockQuantity,CategoryId,ImageUrl,PublishDate,IsFeatured)
VALUES ('The Girl with the Dragon Tattoo','Stieg Larsson','Norstedts Forlag',
   'Journalist Mikael Blomkvist teams with hacker Lisbeth Salander to investigate a 40-year-old disappearance.',
   15.99, 20, @Mys, 'https://covers.openlibrary.org/b/isbn/9780307454546-L.jpg', '2005-08-01', 1);

INSERT INTO Books (Title,Author,Publisher,Description,Price,StockQuantity,CategoryId,ImageUrl,PublishDate,IsFeatured)
VALUES ('And Then There Were None','Agatha Christie','Collins Crime Club',
   'Ten strangers, lured to an isolated island, are killed one by one. The world''s best-selling mystery novel.',
   12.50, 32, @Mys, 'https://covers.openlibrary.org/b/isbn/9780062073488-L.jpg', '1939-11-06', 1);

INSERT INTO Books (Title,Author,Publisher,Description,Price,StockQuantity,CategoryId,ImageUrl,PublishDate,IsFeatured)
VALUES ('Big Little Lies','Liane Moriarty','G.P. Putnam''s Sons',
   'Three mothers'' lives unravel to the point of murder in a sun-drenched Australian beach town.',
   14.00, 14, @Mys, 'https://covers.openlibrary.org/b/isbn/9780425274002-L.jpg', '2014-07-29', 0);

INSERT INTO Books (Title,Author,Publisher,Description,Price,StockQuantity,CategoryId,ImageUrl,PublishDate,IsFeatured)
VALUES ('The Da Vinci Code','Dan Brown','Doubleday',
   'Symbologist Robert Langdon is pulled into a deadly hunt across Paris and London chasing clues hidden in Da Vinci''s art.',
   13.99, 23, @Mys, 'https://covers.openlibrary.org/b/isbn/9780307474278-L.jpg', '2003-03-18', 0);

INSERT INTO Books (Title,Author,Publisher,Description,Price,StockQuantity,CategoryId,ImageUrl,PublishDate,IsFeatured)
VALUES ('The Woman in the Window','A. J. Finn','William Morrow',
   'An agoraphobic woman watches her neighbors from her window and witnesses something she shouldn''t.',
   13.50, 11, @Mys, 'https://covers.openlibrary.org/b/isbn/9780062678416-L.jpg', '2018-01-02', 0);

/* ---------------- SCI-FI ---------------- */
INSERT INTO Books (Title,Author,Publisher,Description,Price,StockQuantity,CategoryId,ImageUrl,PublishDate,IsFeatured)
VALUES ('Foundation','Isaac Asimov','Gnome Press',
   'Mathematician Hari Seldon foresees the fall of the Galactic Empire and creates a foundation to preserve civilization.',
   13.99, 21, @Sci, 'https://covers.openlibrary.org/b/isbn/9780553293357-L.jpg', '1951-05-01', 1);

INSERT INTO Books (Title,Author,Publisher,Description,Price,StockQuantity,CategoryId,ImageUrl,PublishDate,IsFeatured)
VALUES ('Ender''s Game','Orson Scott Card','Tor Books',
   'A child prodigy is recruited to train at Battle School to lead humanity''s fleets against an alien race.',
   12.99, 25, @Sci, 'https://covers.openlibrary.org/b/isbn/9780812550702-L.jpg', '1985-01-15', 1);

INSERT INTO Books (Title,Author,Publisher,Description,Price,StockQuantity,CategoryId,ImageUrl,PublishDate,IsFeatured)
VALUES ('The Hitchhiker''s Guide to the Galaxy','Douglas Adams','Pan Books',
   'Seconds before Earth is demolished, Arthur Dent is plucked off the planet by his friend Ford Prefect, a researcher for a guidebook.',
   11.50, 28, @Sci, 'https://covers.openlibrary.org/b/isbn/9780345391803-L.jpg', '1979-10-12', 1);

INSERT INTO Books (Title,Author,Publisher,Description,Price,StockQuantity,CategoryId,ImageUrl,PublishDate,IsFeatured)
VALUES ('Neuromancer','William Gibson','Ace Books',
   'The novel that defined cyberpunk: console-cowboy Case is hired for the ultimate hack.',
   14.50, 17, @Sci, 'https://covers.openlibrary.org/b/isbn/9780441569595-L.jpg', '1984-07-01', 0);

INSERT INTO Books (Title,Author,Publisher,Description,Price,StockQuantity,CategoryId,ImageUrl,PublishDate,IsFeatured)
VALUES ('Snow Crash','Neal Stephenson','Bantam Books',
   'In a near-future where the Mafia delivers pizza and the metaverse is real, Hiro Protagonist chases an info-virus.',
   15.50, 13, @Sci, 'https://covers.openlibrary.org/b/isbn/9780553380958-L.jpg', '1992-06-01', 0);

INSERT INTO Books (Title,Author,Publisher,Description,Price,StockQuantity,CategoryId,ImageUrl,PublishDate,IsFeatured)
VALUES ('The Three-Body Problem','Liu Cixin','Chongqing Press',
   'A secret military project sends signals into space, contacting an alien civilization on the brink of destruction.',
   16.99, 19, @Sci, 'https://covers.openlibrary.org/b/isbn/9780765382030-L.jpg', '2008-01-01', 1);

INSERT INTO Books (Title,Author,Publisher,Description,Price,StockQuantity,CategoryId,ImageUrl,PublishDate,IsFeatured)
VALUES ('The Martian','Andy Weir','Crown Publishing',
   'Astronaut Mark Watney is stranded alone on Mars. To survive, he must rely on his ingenuity and grit.',
   14.99, 22, @Sci, 'https://covers.openlibrary.org/b/isbn/9780553418026-L.jpg', '2014-02-11', 0);

/* ---------------- NON-FICTION ---------------- */
INSERT INTO Books (Title,Author,Publisher,Description,Price,StockQuantity,CategoryId,ImageUrl,PublishDate,IsFeatured)
VALUES ('Sapiens: A Brief History of Humankind','Yuval Noah Harari','Harper',
   'A sweeping narrative of humanity''s 100,000-year journey from foragers to spacefarers.',
   18.99, 30, @Non, 'https://covers.openlibrary.org/b/isbn/9780062316097-L.jpg', '2014-02-10', 1);

INSERT INTO Books (Title,Author,Publisher,Description,Price,StockQuantity,CategoryId,ImageUrl,PublishDate,IsFeatured)
VALUES ('Thinking, Fast and Slow','Daniel Kahneman','Farrar, Straus and Giroux',
   'Nobel laureate Kahneman takes us on a tour of the two systems that drive the way we think — fast intuition and slow reason.',
   17.50, 14, @Non, 'https://covers.openlibrary.org/b/isbn/9780374533557-L.jpg', '2011-10-25', 1);

INSERT INTO Books (Title,Author,Publisher,Description,Price,StockQuantity,CategoryId,ImageUrl,PublishDate,IsFeatured)
VALUES ('The Power of Habit','Charles Duhigg','Random House',
   'Why we do what we do in life and business — the science of habit formation and change.',
   14.50, 18, @Non, 'https://covers.openlibrary.org/b/isbn/9780812981605-L.jpg', '2012-02-28', 0);

INSERT INTO Books (Title,Author,Publisher,Description,Price,StockQuantity,CategoryId,ImageUrl,PublishDate,IsFeatured)
VALUES ('Outliers','Malcolm Gladwell','Little, Brown and Company',
   'What makes high-achievers different? Gladwell argues we pay too much attention to talent and not enough to where they come from.',
   13.99, 20, @Non, 'https://covers.openlibrary.org/b/isbn/9780316017930-L.jpg', '2008-11-18', 0);

INSERT INTO Books (Title,Author,Publisher,Description,Price,StockQuantity,CategoryId,ImageUrl,PublishDate,IsFeatured)
VALUES ('Quiet','Susan Cain','Crown Publishing',
   'The power of introverts in a world that can''t stop talking.',
   13.50, 12, @Non, 'https://covers.openlibrary.org/b/isbn/9780307352156-L.jpg', '2012-01-24', 0);

INSERT INTO Books (Title,Author,Publisher,Description,Price,StockQuantity,CategoryId,ImageUrl,PublishDate,IsFeatured)
VALUES ('Born a Crime','Trevor Noah','Spiegel & Grau',
   'Stories from a South African childhood. The Daily Show host''s acclaimed memoir of growing up in apartheid.',
   14.00, 16, @Non, 'https://covers.openlibrary.org/b/isbn/9780399588174-L.jpg', '2016-11-15', 0);

/* ---------------- BIOGRAPHY ---------------- */
INSERT INTO Books (Title,Author,Publisher,Description,Price,StockQuantity,CategoryId,ImageUrl,PublishDate,IsFeatured)
VALUES ('Steve Jobs','Walter Isaacson','Simon & Schuster',
   'The definitive biography of Apple''s co-founder, based on more than forty interviews with Jobs and conversations with family, friends, and colleagues.',
   18.50, 24, @Bio, 'https://covers.openlibrary.org/b/isbn/9781451648539-L.jpg', '2011-10-24', 1);

INSERT INTO Books (Title,Author,Publisher,Description,Price,StockQuantity,CategoryId,ImageUrl,PublishDate,IsFeatured)
VALUES ('The Diary of a Young Girl','Anne Frank','Contact Publishing',
   'The remarkable diary of a Jewish girl hiding in occupied Amsterdam during World War II.',
   10.99, 26, @Bio, 'https://covers.openlibrary.org/b/isbn/9780553296983-L.jpg', '1947-06-25', 1);

INSERT INTO Books (Title,Author,Publisher,Description,Price,StockQuantity,CategoryId,ImageUrl,PublishDate,IsFeatured)
VALUES ('Long Walk to Freedom','Nelson Mandela','Little, Brown and Company',
   'The autobiography of one of the great moral and political leaders of our time — Nelson Mandela''s account of his life and struggle.',
   17.00, 14, @Bio, 'https://covers.openlibrary.org/b/isbn/9780316548182-L.jpg', '1994-12-01', 0);

INSERT INTO Books (Title,Author,Publisher,Description,Price,StockQuantity,CategoryId,ImageUrl,PublishDate,IsFeatured)
VALUES ('Becoming','Michelle Obama','Crown Publishing',
   'An intimate, powerful, and inspiring memoir by the former First Lady of the United States.',
   19.99, 22, @Bio, 'https://covers.openlibrary.org/b/isbn/9781524763138-L.jpg', '2018-11-13', 1);

INSERT INTO Books (Title,Author,Publisher,Description,Price,StockQuantity,CategoryId,ImageUrl,PublishDate,IsFeatured)
VALUES ('I Am Malala','Malala Yousafzai','Little, Brown and Company',
   'The girl who stood up for education and was shot by the Taliban. A story of one young woman who changed the world.',
   13.99, 17, @Bio, 'https://covers.openlibrary.org/b/isbn/9780316322409-L.jpg', '2013-10-08', 0);

/* ---------------- ACTION ---------------- */
INSERT INTO Books (Title,Author,Publisher,Description,Price,StockQuantity,CategoryId,ImageUrl,PublishDate,IsFeatured)
VALUES ('The Hunger Games','Suzanne Collins','Scholastic Press',
   'In a dystopian future, Katniss Everdeen volunteers to take her sister''s place in a televised fight to the death.',
   12.99, 34, @Act, 'https://covers.openlibrary.org/b/isbn/9780439023481-L.jpg', '2008-09-14', 1);

INSERT INTO Books (Title,Author,Publisher,Description,Price,StockQuantity,CategoryId,ImageUrl,PublishDate,IsFeatured)
VALUES ('Jurassic Park','Michael Crichton','Alfred A. Knopf',
   'A scientific tour de force, a tale of unbridled greed and bioengineering gone catastrophically wrong.',
   14.50, 18, @Act, 'https://covers.openlibrary.org/b/isbn/9780345538987-L.jpg', '1990-11-20', 0);

INSERT INTO Books (Title,Author,Publisher,Description,Price,StockQuantity,CategoryId,ImageUrl,PublishDate,IsFeatured)
VALUES ('The Bourne Identity','Robert Ludlum','Richard Marek',
   'A man with no memory, a body riddled with bullets, washes ashore. He is Jason Bourne — or is he?',
   13.99, 16, @Act, 'https://covers.openlibrary.org/b/isbn/9780553213553-L.jpg', '1980-03-01', 0);

INSERT INTO Books (Title,Author,Publisher,Description,Price,StockQuantity,CategoryId,ImageUrl,PublishDate,IsFeatured)
VALUES ('The Maze Runner','James Dashner','Delacorte Press',
   'Thomas wakes in an elevator with no memory. He is the newest arrival to the Glade, a place surrounded by a deadly maze.',
   12.50, 20, @Act, 'https://covers.openlibrary.org/b/isbn/9780385737951-L.jpg', '2009-10-06', 1);

INSERT INTO Books (Title,Author,Publisher,Description,Price,StockQuantity,CategoryId,ImageUrl,PublishDate,IsFeatured)
VALUES ('Ready Player One','Ernest Cline','Crown Publishing',
   'In 2045 the world has gone to hell, but the OASIS — a vast virtual utopia — holds a deadly hunt for billions.',
   14.99, 23, @Act, 'https://covers.openlibrary.org/b/isbn/9780307887443-L.jpg', '2011-08-16', 0);
GO


/* ============================ 5) DONE ============================ */

PRINT '----------------------------------------------------------------';
PRINT 'Database created and seeded successfully.';
SELECT COUNT(*) AS TotalBooks FROM Books;
SELECT c.CategoryName, COUNT(b.BookId) AS BookCount
FROM Categories c LEFT JOIN Books b ON b.CategoryId = c.CategoryId
GROUP BY c.CategoryName ORDER BY c.CategoryName;
PRINT 'Next: register an account on the site, then promote it to Admin (see top of file).';
PRINT '----------------------------------------------------------------';
GO
