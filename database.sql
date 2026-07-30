-- Create tables for the LMS app and sample data
CREATE TABLE Books13 (
    BookId INT IDENTITY(1,1) PRIMARY KEY,
    Title NVARCHAR(100) NOT NULL,
    Author NVARCHAR(100) NULL,
    ISBN NVARCHAR(50) NULL,
    PublishedDate DATE NULL,
    IsAvailable BIT NOT NULL DEFAULT 1
);

CREATE TABLE BorrowRecords13 (
    BorrowRecordId INT IDENTITY(1,1) PRIMARY KEY,
    BookId INT NOT NULL,
    BorrowerName NVARCHAR(100) NULL,
    BorrowerEmail NVARCHAR(100) NULL,
    Phone NVARCHAR(20) NULL,
    BorrowDate DATETIME NOT NULL,
    ReturnDate DATETIME NULL,
    CONSTRAINT FK_Borrow_Book FOREIGN KEY (BookId) REFERENCES Books13(BookId) ON DELETE CASCADE
);

CREATE TABLE Publications (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Title NVARCHAR(100) NOT NULL,
    Publisher NVARCHAR(50) NOT NULL,
    PublishedDate DATE NOT NULL,
    Type INT NOT NULL,
    IsAvailable BIT NOT NULL DEFAULT 1
);

CREATE TABLE Students (
    StudentId INT IDENTITY(1,1) PRIMARY KEY,
    Student_Name NVARCHAR(200) NULL,
    Email NVARCHAR(200) NULL,
    Phone_Number NVARCHAR(50) NULL
);

CREATE TABLE Librarians (
    LibrarianId INT IDENTITY(1,1) PRIMARY KEY,
    Name NVARCHAR(200) NULL,
    Age INT NULL,
    Phone NVARCHAR(50) NULL
);

CREATE TABLE logintab (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Username NVARCHAR(100) NULL,
    Password NVARCHAR(100) NULL
);

-- Seed sample data
INSERT INTO Books13 (Title, Author, ISBN, PublishedDate, IsAvailable)
VALUES
('The Hobbit', 'J.R.R. Tolkien', '978-0000000001', '1937-09-21', 1),
('War and Peace', 'Leo Tolstoy', '978-0000000002', '1869-01-01', 1),
('Sample Book', 'Author Test', '978-0000000003', '2020-01-01', 1);

INSERT INTO Publications (Title, Publisher, PublishedDate, Type, IsAvailable)
VALUES
('Daily News', 'Daily Press', '2026-01-01', 0, 1),
('Monthly Times', 'Times Publishing', '2026-02-01', 1, 1);

INSERT INTO Students (Student_Name, Email, Phone_Number)
VALUES
('Alice Smith', 'alice@example.com', '123-456-7890'),
('Bob Johnson', 'bob@example.com', '234-567-8901');

INSERT INTO Librarians (Name, Age, Phone)
VALUES
('Eve Librarian', 42, '555-000-1111'),
('John Keeper', 35, '555-000-2222');

INSERT INTO logintab (Username, Password)
VALUES
('admin', '12345'),
('mycodingproject', 'myc546'),
('my', 'myc');
