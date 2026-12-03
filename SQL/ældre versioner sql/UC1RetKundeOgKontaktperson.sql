USE DOSConsult;
GO

-- ============================================================
-- UC-A1 og UC-A4: ret Kunde og Kontaktperson til konsulentens svar
--   Kunde:         Name, Address, PostalCode (+ by via PostalCode-tabellen)
--   Kontaktperson: Name, Phone, Email
-- Scriptet kan koeres flere gange.
-- ADVARSEL: Cvr, Email, Phone og Country slettes fra Customer, og
-- JobTitle slettes fra ContactPerson. Data i de kolonner er vaek bagefter.
-- ============================================================

-- 1) Postnummer-tabel (et postnummer har én by)
IF OBJECT_ID(N'dbo.PostalCode', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.PostalCode (
        PostalCode CHAR(4)      NOT NULL CONSTRAINT PK_PostalCode PRIMARY KEY,
        City       NVARCHAR(50) NOT NULL,
        CONSTRAINT CK_PostalCode_Format CHECK (PostalCode LIKE '[0-9][0-9][0-9][0-9]')
    );
END;
GO

-- 2) Flyt eksisterende postnummer og by fra Customer over i PostalCode
IF COL_LENGTH(N'dbo.Customer', N'City') IS NOT NULL
BEGIN
    EXEC(N'
        UPDATE dbo.Customer SET PostalCode = NULLIF(LTRIM(RTRIM(PostalCode)), N'''');

        UPDATE dbo.Customer SET PostalCode = NULL
        WHERE PostalCode IS NOT NULL AND PostalCode NOT LIKE N''[0-9][0-9][0-9][0-9]'';

        INSERT INTO dbo.PostalCode (PostalCode, City)
        SELECT c.PostalCode, MIN(LTRIM(RTRIM(c.City)))
        FROM dbo.Customer AS c
        WHERE c.PostalCode IS NOT NULL
          AND NULLIF(LTRIM(RTRIM(c.City)), N'''') IS NOT NULL
          AND NOT EXISTS (SELECT 1 FROM dbo.PostalCode AS p WHERE p.PostalCode = c.PostalCode)
        GROUP BY c.PostalCode;

        UPDATE c SET PostalCode = NULL
        FROM dbo.Customer AS c
        WHERE c.PostalCode IS NOT NULL
          AND NOT EXISTS (SELECT 1 FROM dbo.PostalCode AS p WHERE p.PostalCode = c.PostalCode);
    ');
END;
GO

-- 3) Fjern constraints, der hoerer til de kolonner, vi sletter
IF EXISTS (SELECT 1 FROM sys.key_constraints WHERE name = N'UQ_Customer_Email')
    ALTER TABLE dbo.Customer DROP CONSTRAINT UQ_Customer_Email;
GO
IF EXISTS (SELECT 1 FROM sys.default_constraints WHERE name = N'DF_Customer_Country')
    ALTER TABLE dbo.Customer DROP CONSTRAINT DF_Customer_Country;
GO

-- 4) Slet kolonnerne, konsulenten ikke har brug for paa kunden
IF COL_LENGTH(N'dbo.Customer', N'Cvr') IS NOT NULL
    ALTER TABLE dbo.Customer DROP COLUMN Cvr;
GO
IF COL_LENGTH(N'dbo.Customer', N'Email') IS NOT NULL
    ALTER TABLE dbo.Customer DROP COLUMN Email;
GO
IF COL_LENGTH(N'dbo.Customer', N'Phone') IS NOT NULL
    ALTER TABLE dbo.Customer DROP COLUMN Phone;
GO
IF COL_LENGTH(N'dbo.Customer', N'City') IS NOT NULL
    ALTER TABLE dbo.Customer DROP COLUMN City;
GO
IF COL_LENGTH(N'dbo.Customer', N'Country') IS NOT NULL
    ALTER TABLE dbo.Customer DROP COLUMN Country;
GO

-- 5) PostalCode paa kunden bliver CHAR(4) og peger paa PostalCode-tabellen
IF EXISTS (SELECT 1 FROM sys.columns
           WHERE object_id = OBJECT_ID(N'dbo.Customer') AND name = N'PostalCode'
             AND TYPE_NAME(system_type_id) <> N'char')
    ALTER TABLE dbo.Customer ALTER COLUMN PostalCode CHAR(4) NULL;
GO
IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_Customer_PostalCode')
    ALTER TABLE dbo.Customer ADD CONSTRAINT FK_Customer_PostalCode
        FOREIGN KEY (PostalCode) REFERENCES dbo.PostalCode(PostalCode);
GO
IF NOT EXISTS (SELECT 1 FROM sys.check_constraints WHERE name = N'CK_Customer_Name')
    ALTER TABLE dbo.Customer ADD CONSTRAINT CK_Customer_Name CHECK (LEN(LTRIM(RTRIM(Name))) > 0);
GO

-- 6) Kontaktperson: ingen jobtitel
IF COL_LENGTH(N'dbo.ContactPerson', N'JobTitle') IS NOT NULL
    ALTER TABLE dbo.ContactPerson DROP COLUMN JobTitle;
GO

-- 7) Kunde-procedurer
CREATE OR ALTER PROCEDURE app.usp_Customer_Create
    @Name       NVARCHAR(100),
    @Address    NVARCHAR(100) = NULL,
    @PostalCode NVARCHAR(10)  = NULL,
    @City       NVARCHAR(50)  = NULL,
    @CustomerId INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    SET @PostalCode = NULLIF(LTRIM(RTRIM(@PostalCode)), N'');
    SET @City       = NULLIF(LTRIM(RTRIM(@City)), N'');

    BEGIN TRY
        IF NULLIF(LTRIM(RTRIM(@Name)), N'') IS NULL
            THROW 50001, N'Kundenavn skal udfyldes.', 1;

        IF @PostalCode IS NOT NULL AND @PostalCode NOT LIKE N'[0-9][0-9][0-9][0-9]'
            THROW 50006, N'Postnummer skal være 4 cifre.', 1;

        BEGIN TRANSACTION;

        -- Nyt postnummer kraever, at byen er angivet (UC-A1, extension 3c)
        IF @PostalCode IS NOT NULL
           AND NOT EXISTS (SELECT 1 FROM dbo.PostalCode WHERE PostalCode = @PostalCode)
        BEGIN
            IF @City IS NULL
                THROW 50002, N'Byen skal angives for et nyt postnummer.', 1;

            INSERT INTO dbo.PostalCode (PostalCode, City) VALUES (@PostalCode, @City);
        END;

        INSERT INTO dbo.Customer (Name, Address, PostalCode)
        VALUES (LTRIM(RTRIM(@Name)), NULLIF(LTRIM(RTRIM(@Address)), N''), @PostalCode);

        SET @CustomerId = CONVERT(INT, SCOPE_IDENTITY());

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END;
GO

CREATE OR ALTER PROCEDURE app.usp_Customer_Update
    @CustomerId INT,
    @Name       NVARCHAR(100),
    @Address    NVARCHAR(100) = NULL,
    @PostalCode NVARCHAR(10)  = NULL,
    @City       NVARCHAR(50)  = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    SET @PostalCode = NULLIF(LTRIM(RTRIM(@PostalCode)), N'');
    SET @City       = NULLIF(LTRIM(RTRIM(@City)), N'');

    BEGIN TRY
        IF NULLIF(LTRIM(RTRIM(@Name)), N'') IS NULL
            THROW 50001, N'Kundenavn skal udfyldes.', 1;

        IF @PostalCode IS NOT NULL AND @PostalCode NOT LIKE N'[0-9][0-9][0-9][0-9]'
            THROW 50006, N'Postnummer skal være 4 cifre.', 1;

        BEGIN TRANSACTION;

        IF @PostalCode IS NOT NULL
           AND NOT EXISTS (SELECT 1 FROM dbo.PostalCode WHERE PostalCode = @PostalCode)
        BEGIN
            IF @City IS NULL
                THROW 50002, N'Byen skal angives for et nyt postnummer.', 1;

            INSERT INTO dbo.PostalCode (PostalCode, City) VALUES (@PostalCode, @City);
        END;

        UPDATE dbo.Customer
        SET Name       = LTRIM(RTRIM(@Name)),
            Address    = NULLIF(LTRIM(RTRIM(@Address)), N''),
            PostalCode = @PostalCode
        WHERE CustomerId = @CustomerId;

        IF @@ROWCOUNT = 0
            THROW 50007, N'Kunden blev ikke fundet.', 1;

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END;
GO

CREATE OR ALTER PROCEDURE app.usp_Customer_GetAll
AS
BEGIN
    SET NOCOUNT ON;
    SELECT c.CustomerId, c.Name, c.Address, c.PostalCode, p.City
    FROM dbo.Customer AS c
    LEFT JOIN dbo.PostalCode AS p ON p.PostalCode = c.PostalCode
    ORDER BY c.Name;
END;
GO

CREATE OR ALTER PROCEDURE app.usp_Customer_GetById
    @CustomerId INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT c.CustomerId, c.Name, c.Address, c.PostalCode, p.City
    FROM dbo.Customer AS c
    LEFT JOIN dbo.PostalCode AS p ON p.PostalCode = c.PostalCode
    WHERE c.CustomerId = @CustomerId;
END;
GO

-- 8) Kontaktperson-procedurer
CREATE OR ALTER PROCEDURE app.usp_ContactPerson_GetByCustomer
    @CustomerId INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT ContactPersonId, CustomerId, Name, Phone, Email
    FROM dbo.ContactPerson
    WHERE CustomerId = @CustomerId
    ORDER BY ContactPersonId DESC;
END;
GO

CREATE OR ALTER PROCEDURE app.usp_ContactPerson_Create
    @CustomerId      INT,
    @Name            NVARCHAR(100),
    @Phone           NVARCHAR(20)  = NULL,
    @Email           NVARCHAR(100) = NULL,
    @ContactPersonId INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    IF NULLIF(LTRIM(RTRIM(@Name)), N'') IS NULL
        THROW 50003, N'Kontaktpersonens navn skal udfyldes.', 1;

    INSERT INTO dbo.ContactPerson (CustomerId, Name, Phone, Email)
    VALUES (
        @CustomerId,
        LTRIM(RTRIM(@Name)),
        NULLIF(LTRIM(RTRIM(@Phone)), N''),
        NULLIF(LTRIM(RTRIM(@Email)), N'')
    );

    SET @ContactPersonId = CONVERT(INT, SCOPE_IDENTITY());
END;
GO

CREATE OR ALTER PROCEDURE app.usp_ContactPerson_Update
    @ContactPersonId INT,
    @CustomerId      INT,
    @Name            NVARCHAR(100),
    @Phone           NVARCHAR(20)  = NULL,
    @Email           NVARCHAR(100) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    IF NULLIF(LTRIM(RTRIM(@Name)), N'') IS NULL
        THROW 50003, N'Kontaktpersonens navn skal udfyldes.', 1;

    UPDATE dbo.ContactPerson
    SET Name  = LTRIM(RTRIM(@Name)),
        Phone = NULLIF(LTRIM(RTRIM(@Phone)), N''),
        Email = NULLIF(LTRIM(RTRIM(@Email)), N'')
    WHERE ContactPersonId = @ContactPersonId
      AND CustomerId      = @CustomerId;

    IF @@ROWCOUNT = 0
        THROW 50005, N'Kontaktpersonen blev ikke fundet.', 1;
END;
GO

-- 9) Fjern de gamle projekt-procedurer (erstattet af usp_Assignment_*)
DROP PROCEDURE IF EXISTS app.usp_Project_Create;
GO
DROP PROCEDURE IF EXISTS app.usp_Project_GetByCustomer;
GO
