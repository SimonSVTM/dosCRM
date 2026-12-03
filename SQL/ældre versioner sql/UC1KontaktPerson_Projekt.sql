USE DOSConsult;
GO

IF OBJECT_ID(N'dbo.ContactPerson', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.ContactPerson (
        ContactPersonId INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_ContactPerson PRIMARY KEY,
        CustomerId      INT NOT NULL CONSTRAINT FK_ContactPerson_Customer REFERENCES dbo.Customer(CustomerId),
        Name            NVARCHAR(100) NOT NULL,
        JobTitle        NVARCHAR(100) NULL,
        Email           NVARCHAR(100) NULL,
        Phone           NVARCHAR(20)  NULL
    );
END;
GO

IF OBJECT_ID(N'dbo.Project', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Project (
        ProjectId   INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Project PRIMARY KEY,
        CustomerId  INT NOT NULL CONSTRAINT FK_Project_Customer REFERENCES dbo.Customer(CustomerId),
        Title       NVARCHAR(120) NOT NULL,
        Description NVARCHAR(1000) NULL,
        Status      NVARCHAR(30)  NOT NULL CONSTRAINT DF_Project_Status DEFAULT N'Aktiv'
    );
END;
GO

CREATE OR ALTER PROCEDURE app.usp_Customer_GetById
    @CustomerId INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT CustomerId, Name, Cvr, Email, Phone, Address, PostalCode, City, Country
    FROM dbo.Customer
    WHERE CustomerId = @CustomerId;
END;
GO

CREATE OR ALTER PROCEDURE app.usp_ContactPerson_GetByCustomer
    @CustomerId INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT ContactPersonId, CustomerId, Name, JobTitle, Email, Phone
    FROM dbo.ContactPerson
    WHERE CustomerId = @CustomerId
    ORDER BY ContactPersonId DESC;
END;
GO

CREATE OR ALTER PROCEDURE app.usp_ContactPerson_Create
    @CustomerId      INT,
    @Name            NVARCHAR(100),
    @JobTitle        NVARCHAR(100) = NULL,
    @Email           NVARCHAR(100) = NULL,
    @Phone           NVARCHAR(20)  = NULL,
    @ContactPersonId INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    IF NULLIF(LTRIM(RTRIM(@Name)), N'') IS NULL
        THROW 50003, N'Kontaktpersonens navn skal udfyldes.', 1;

    INSERT INTO dbo.ContactPerson (CustomerId, Name, JobTitle, Email, Phone)
    VALUES (
        @CustomerId,
        LTRIM(RTRIM(@Name)),
        NULLIF(LTRIM(RTRIM(@JobTitle)), N''),
        NULLIF(LTRIM(RTRIM(@Email)), N''),
        NULLIF(LTRIM(RTRIM(@Phone)), N'')
    );

    SET @ContactPersonId = CONVERT(INT, SCOPE_IDENTITY());
END;
GO

CREATE OR ALTER PROCEDURE app.usp_Project_GetByCustomer
    @CustomerId INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT ProjectId, CustomerId, Title, Description, Status
    FROM dbo.Project
    WHERE CustomerId = @CustomerId
    ORDER BY ProjectId DESC;
END;
GO

CREATE OR ALTER PROCEDURE app.usp_Project_Create
    @CustomerId  INT,
    @Title       NVARCHAR(120),
    @Description NVARCHAR(1000) = NULL,
    @Status      NVARCHAR(30)   = N'Aktiv',
    @ProjectId   INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    IF NULLIF(LTRIM(RTRIM(@Title)), N'') IS NULL
        THROW 50004, N'Projekttitel skal udfyldes.', 1;

    INSERT INTO dbo.Project (CustomerId, Title, Description, Status)
    VALUES (
        @CustomerId,
        LTRIM(RTRIM(@Title)),
        NULLIF(LTRIM(RTRIM(@Description)), N''),
        ISNULL(NULLIF(LTRIM(RTRIM(@Status)), N''), N'Aktiv')
    );

    SET @ProjectId = CONVERT(INT, SCOPE_IDENTITY());
END;
GO

CREATE OR ALTER PROCEDURE app.usp_ContactPerson_Update
    @ContactPersonId INT,
    @CustomerId      INT,
    @Name            NVARCHAR(100),
    @JobTitle        NVARCHAR(100) = NULL,
    @Email           NVARCHAR(100) = NULL,
    @Phone           NVARCHAR(20)  = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    IF NULLIF(LTRIM(RTRIM(@Name)), N'') IS NULL
        THROW 50003, N'Kontaktpersonens navn skal udfyldes.', 1;

    UPDATE dbo.ContactPerson
    SET Name     = LTRIM(RTRIM(@Name)),
        JobTitle = NULLIF(LTRIM(RTRIM(@JobTitle)), N''),
        Email    = NULLIF(LTRIM(RTRIM(@Email)), N''),
        Phone    = NULLIF(LTRIM(RTRIM(@Phone)), N'')
    WHERE ContactPersonId = @ContactPersonId
      AND CustomerId      = @CustomerId;

    IF @@ROWCOUNT = 0
        THROW 50005, N'Kontaktpersonen blev ikke fundet.', 1;
END;
GO