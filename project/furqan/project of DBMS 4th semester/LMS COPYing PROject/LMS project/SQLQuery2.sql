
CREATE TABLE [Administration] (
  [Administration id] int identity(1,1),
  [Member id] int,
  [Librarian id] int,
  PRIMARY KEY ([Administration id])
);

Go

CREATE TABLE [Librarian] (
  [Librarian id] int identity(1,1),
  [First Name] nchar(20),
  [Last Name]  nchar(20),
  [Phone] int,
  [Address] nvarchar(20),
  [Book id] int,
  [Reg Date] date,
  PRIMARY KEY ([Librarian id])
);

Go

CREATE TABLE [Genre] (
  [Genre id] int identity(1,1),
  [Genre Name] nchar(20),
  [Description] varchar(100),
  PRIMARY KEY ([Genre id])
);

Go

CREATE TABLE [Publisher] (
  [Publisher id] int identity(1,1),
  [Publisher Name] nchar(50),
  PRIMARY KEY ([Publisher id])
);

Go

CREATE TABLE [Author] (
  [Author id] int identity(1,1),
  [Author Name] nchar(20),
  [Nationality] nchar(20),
  PRIMARY KEY ([Author id])
);

Go

CREATE TABLE [Book] (
  [Book id] int identity(1,1),
  [Book Name] nchar(20),
  [Author id] int,
  [Publisher id] int,
  [Genre id] int,
  [Total copies] int,
  [Book Pic] image,
  [Avaliable] bit,
  [ISBN] nchar(20),
  PRIMARY KEY ([Book id]),
 
);

Go

CREATE TABLE [Member] (
  [Member id] int identity(1,1),
  [First Name] nchar(20),
  [Last Name] nchar(20),
  [Address] nchar(20),
  [Phone] int,
  [Reg Date] date,
  PRIMARY KEY ([Member id])
);

Go

CREATE TABLE [Login] (
 
  [username] nchar(20),
  [password] varchar(64),
  [role]      varchar(10),
  [Member id] int,
  [Librarian id] int,
  [Administration id] int,
  primary key ([username])
  );

Go

CREATE TABLE [Fine] (
  [Member id] int,
  [Amount] int,
  [Reason] varchar(200),
  [Day Assessed] date,
  [borrowing id] int,
  [Book id] int,
);

Go

CREATE TABLE [BORROWING](
  [Borrowing id] int identity(1,1),
  [Member id]  int,
  [Book id] int,
  [Borrow Date]  date,
  [Return Date] date,
  primary key ([borrowing id])
  );

Go

CREATE TABLE [RETURNBOOK](
    [Return id]   int identity(1,1),
	[Book id]  int,
	[Member id] int,
	[Borrowing id] int,
	[Return date]  date,
	primary key ([Return id])
	);

--FOREIGN KEYS

Go

alter table Administration
add constraint FK_MemberID
foreign key ([Member id])
references Member

 Go

alter table Administration
add constraint FK_LibrarianID
foreign key ([Librarian id])
references LIbrarian
  
Go

alter table librarian
add constraint Book_ID
foreign key ([Book id])
references Book
  
Go
  
alter table Book
add constraint Author_ID
foreign key ([Author id])
references Author
  
Go
       
alter table Book
add constraint Publisher_ID
foreign key ([Publisher id])
references Publisher
 
Go
       
alter table Book
add constraint Genre_ID
foreign key ([Genre id])
references Genre
 
 GO

alter table login
add constraint Member_ID
foreign key ([Member id])
references member

GO

alter table login
add constraint Librarian_ID
foreign key ([Librarian id])
references librarian

GO

alter table login
add constraint FK_Adiministratio_ID
foreign key ([Administration id])
references Administration

GO

alter table Fine
add constraint Member__ID
foreign key ([Member id])
references Member
  
Go

alter table Fine
add constraint Borrowing_ID
foreign key ([borrowing id])
references borrowing

GO

alter table borrowing
add constraint Member___ID
foreign key ([Member id])
references Member

GO

alter table returnbook
add constraint FK__Member___ID
foreign key ([Member id])
references Member

GO

alter table fine
add constraint book____ID
foreign key ([book id])
references book

Go
alter table borrowing
add constraint book______ID
foreign key ([book id])
references book


GO

alter table returnbook
add constraint book___ID
foreign key ([book id])
references book


--	PROCEDURES
GO

  CREATE PROCEDURE AddBook
    @BookName nchar(20),
    @AuthorName nchar(20),
    @ISBN nchar(20),
    @GenreName nchar(20),
    @PublisherName nchar(50),
    @TotalCopies int,
    @BookPic image
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @AuthorID int;
    DECLARE @PublisherID int;
    DECLARE @GenreID int;

    -- Check if the author exists, if not, insert a new author
    IF NOT EXISTS (SELECT 1 FROM Author WHERE ([Author Name]) = @AuthorName)
    BEGIN
        INSERT INTO Author ([Author Name])
        VALUES (@AuthorName);

        SET @AuthorID = SCOPE_IDENTITY();
    END
    ELSE
    BEGIN
        SELECT @AuthorID = [Author id] FROM Author WHERE [Author Name] = @AuthorName;
    END

    -- Check if the publisher exists, if not, insert a new publisher
    IF NOT EXISTS (SELECT 1 FROM Publisher WHERE [Publisher Name] = @PublisherName)
    BEGIN
        INSERT INTO Publisher ([Publisher Name])
        VALUES (@PublisherName);

        SET @PublisherID = SCOPE_IDENTITY();
    END
    ELSE
    BEGIN
        SELECT @PublisherID = [Publisher id] FROM Publisher WHERE ([Publisher Name]) = @PublisherName;
    END

    -- Check if the genre exists, if not, insert a new genre
    IF NOT EXISTS (SELECT 1 FROM Genre WHERE [Genre Name] = @GenreName)
    BEGIN
        INSERT INTO Genre ([Genre Name])
        VALUES (@GenreName);

        SET @GenreID = SCOPE_IDENTITY();
    END
    ELSE
    BEGIN
        SELECT @GenreID = [Genre id] FROM Genre WHERE [Genre Name] = @GenreName;
    END

    -- Insert the book without the [Publish Year] column
    INSERT INTO Book ([Book Name], [Author id] ,ISBN, [Genre id], [Publisher id], [Total copies], [Book Pic])
    VALUES (@BookName, @AuthorID, @ISBN, @GenreID, @PublisherID, @TotalCopies, @BookPic);
END

GO

CREATE PROCEDURE RemoveBook
    @BookID INT -- Assuming BookID is the primary key for your Books table
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @ResultMessage NVARCHAR(100);

    -- Check if the book exists
    IF EXISTS (SELECT 1 FROM Book WHERE [Book ID] = @BookID)
    BEGIN
        -- Perform the delete operation
        DELETE FROM Book WHERE [Book ID] = @BookID;
        SET @ResultMessage = 'Book removed successfully.';
    END
    ELSE
    BEGIN
        SET @ResultMessage = 'Book not found. Unable to remove.';
    END

    -- Return the result message
    SELECT @ResultMessage AS Result;
END

GO

CREATE PROCEDURE BorrowBook
    @FirstName nchar(20),
    @LastName nchar(20),
    @GenreName nchar(20),
    @AuthorName nchar(20),
    @MemberID int,
    @ISBN nchar(20),
    @BorrowDate date,
    @ReturnDate date
AS
BEGIN
    DECLARE @BookID int
    DECLARE @AuthorID int
    DECLARE @GenreID int

    -- Get Author ID
    SELECT @AuthorID = [Author ID]
    FROM Author
    WHERE [Author Name] = @AuthorName;

    -- Get Genre ID
    SELECT @GenreID = [Genre ID]
    FROM Genre
    WHERE [Genre Name] = @GenreName;

    -- Get Book ID
    SELECT @BookID = [Book ID]
    FROM Book
    WHERE ISBN = @ISBN
        AND [Author ID] = @AuthorID
        AND [Genre ID] = @GenreID;

    -- Check if the book is available for borrowing
    IF EXISTS (
            SELECT 1
            FROM Book
            WHERE [Book ID] = @BookID
                AND [Total copies] > 0
        )
    BEGIN
        -- Insert borrowing record
        INSERT INTO Borrowing ([Member ID], [Book ID], [Borrow date], [Return date])
        VALUES (@MemberID, @BookID, @BorrowDate, @ReturnDate);

        -- Decrement the total copies of the book
        UPDATE Book
        SET [Total copies] = [Total copies] - 1
        WHERE [Book id] = @BookID;

        -- Provide success message or any other necessary actions
        SELECT 'Book borrowed successfully.' AS Result;
    END
    ELSE
    BEGIN
        -- Provide a message indicating that the book is not available
        SELECT 'Book is not available for borrowing.' AS Result;
    END
END;

GO

CREATE PROCEDURE ViewBookDetails
    @BookID INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        B.[Book id],
        B.[Book Name],
        A.[Author Name],
        P.[Publisher Name],
        B.ISBN,
        G.[Genre Name]
    FROM
        Book AS B
    JOIN
        Author AS A ON B.[Author ID] = A.[Author ID]
    JOIN
        Publisher AS P ON B.[Publisher ID] = P.[Publisher ID]
    JOIN
        Genre AS G ON B.[Genre ID] = G.[Genre ID]
    WHERE
        B.[Book id] = @BookID;
END

insert into login(username, password, role) values('Bilal','12345678','admin')
