 --CREATE DATABASE BookstoreDBWepApi;
 --GO

 --USE BookstoreDBWepApi;
 --GO

--CREATE TABLE Writers (
--    WriterId INT PRIMARY KEY IDENTITY(1,1),
--    UserId NVARCHAR(450) NOT NULL UNIQUE,  -- References AspNetUsers.Id
   
--    TotalBooks INT DEFAULT 0,
--    FOREIGN KEY (UserId) REFERENCES AspNetUsers(Id) ON DELETE CASCADE
--);

---- Books Table
--CREATE TABLE Books (
--    BookId INT PRIMARY KEY IDENTITY(1,1),
--    Title NVARCHAR(200) NOT NULL,
--    Description NVARCHAR(MAX),
  
--    Price DECIMAL(10,2) NOT NULL,
   
--    Genre NVARCHAR(50),
--    CoverImage NVARCHAR(255),
--    Stock INT DEFAULT 0,
--    WriterId INT NOT NULL,
   
--    FOREIGN KEY (WriterId) REFERENCES Writers(WriterId) ON DELETE CASCADE
--);

--GO
-------------------------------------------------

--Payment 
--CREATE TABLE Payments (
--    Id INT PRIMARY KEY IDENTITY(1,1),
--    Amount DECIMAL(18,2) NOT NULL,
--    PaymentDate DATETIME2 NOT NULL DEFAULT GETDATE(),
--    PaymentMethod NVARCHAR(MAX) NULL,
--    TransactionId NVARCHAR(MAX) NULL,
--    Status INT NOT NULL DEFAULT 0, -- Pending = 0 if enum starts at 0
--    OrderId INT NOT NULL,

--    CONSTRAINT FK_Payment_Order FOREIGN KEY (OrderId)
--        REFERENCES [Orders](Id) ON DELETE CASCADE
--);


-------------------------
--CREATE TABLE Carts (
--    Id INT PRIMARY KEY IDENTITY(1,1),
--    UserId NVARCHAR(450) NOT NULL, -- matches AspNetUsers.Id length

--    CONSTRAINT FK_Cart_User FOREIGN KEY (UserId)
--        REFERENCES AspNetUsers(Id) ON DELETE CASCADE
--);

----------------------
--CREATE TABLE CartItems (
--    Id INT PRIMARY KEY IDENTITY(1,1),
--    BookId INT NOT NULL,
--    Quantity INT NOT NULL,
--    CartId INT NOT NULL,

--    CONSTRAINT FK_CartItem_Book FOREIGN KEY (BookId)
--        REFERENCES Books(BookId) ON DELETE CASCADE,

--    CONSTRAINT FK_CartItem_Cart FOREIGN KEY (CartId)
--        REFERENCES Carts(Id) ON DELETE NO ACTION
--);

--------------

-- CREATE TABLE Orders (
--    Id INT PRIMARY KEY IDENTITY(1,1),
--    OrderDate DATETIME2 NOT NULL DEFAULT GETDATE(),
--    TotalAmount DECIMAL(18,2) NOT NULL,
--    Status INT NOT NULL DEFAULT 0,
--    UserId NVARCHAR(450) NOT NULL,

--    CONSTRAINT FK_Orders_User FOREIGN KEY (UserId)
--        REFERENCES AspNetUsers(Id) ON DELETE CASCADE
--);
--------------------------
--CREATE TABLE OrderItems (
--    Id INT PRIMARY KEY IDENTITY(1,1),
--    BookId INT NOT NULL,
--    OrderId INT NOT NULL,
--    Quantity INT NOT NULL DEFAULT 1,
--    Price DECIMAL(18,2) NOT NULL,

--    CONSTRAINT FK_OrderItems_Book FOREIGN KEY (BookId)
--        REFERENCES Books(BookId) ON DELETE NO ACTION,

--    CONSTRAINT FK_OrderItems_Order FOREIGN KEY (OrderId)
--        REFERENCES Orders(Id) ON DELETE CASCADE
--);
