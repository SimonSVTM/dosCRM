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

IF OBJECT_ID(N'dbo.Assignment', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Assignment (
        AssignmentId   INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Assignment PRIMARY KEY,
        CustomerId  INT NOT NULL CONSTRAINT FK_Assignment_Customer REFERENCES dbo.Customer(CustomerId),
        Title       NVARCHAR(120) NOT NULL,
        Description NVARCHAR(1000) NULL,
        Status      NVARCHAR(30)  NOT NULL CONSTRAINT DF_Assignment_Status DEFAULT N'Aktiv'
    );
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

CREATE OR ALTER PROCEDURE app.usp_Assignment_GetByCustomer
    @CustomerId INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT AssignmentId, CustomerId, Title, Description, Status
    FROM dbo.Assignment
    WHERE CustomerId = @CustomerId
    ORDER BY AssignmentId DESC;
END;
GO

CREATE OR ALTER PROCEDURE app.usp_Assignment_Create
    @CustomerId  INT,
    @Title       NVARCHAR(120),
    @Description NVARCHAR(1000) = NULL,
    @Status      NVARCHAR(30)   = N'Aktiv',
    @AssignmentId   INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    IF NULLIF(LTRIM(RTRIM(@Title)), N'') IS NULL
        THROW 50004, N'Projekttitel skal udfyldes.', 1;

    INSERT INTO dbo.Assignment (CustomerId, Title, Description, Status)
    VALUES (
        @CustomerId,
        LTRIM(RTRIM(@Title)),
        NULLIF(LTRIM(RTRIM(@Description)), N''),
        ISNULL(NULLIF(LTRIM(RTRIM(@Status)), N''), N'Aktiv')
    );

    SET @AssignmentId = CONVERT(INT, SCOPE_IDENTITY());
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