-- ============================================================
-- DOSConsult - samlet opbygning af databasen (Epic A)
-- Koer HELE scriptet i SSMS (Ctrl+A, Execute). Det erstatter de fem
-- gamle filer: UC1Kunde, UC1KontaktPerson_Projekt, UC2OpgaveAftale,
-- UC1RetKundeOgKontaktperson og UC5Opgavenote.
--
-- Scriptet kan koeres flere gange og aendrer ikke eksisterende data.
-- Vil du starte helt forfra, saa koer FoerstNulstil først (se bunden af filen).
-- ============================================================

USE master;
GO

IF DB_ID(N'DOSConsult') IS NULL
    CREATE DATABASE DOSConsult;
GO

USE DOSConsult;
GO

IF SCHEMA_ID(N'app') IS NULL
    EXEC(N'CREATE SCHEMA app AUTHORIZATION dbo;');
GO

-- ------------------------------------------------------------
-- TABELLER
-- ------------------------------------------------------------

-- Postnummer -> by (et postnummer har én by)
IF OBJECT_ID(N'dbo.PostalCode', N'U') IS NULL
    CREATE TABLE dbo.PostalCode (
        PostalCode CHAR(4)      NOT NULL CONSTRAINT PK_PostalCode PRIMARY KEY,
        City       NVARCHAR(50) NOT NULL,
        CONSTRAINT CK_PostalCode_Format CHECK (PostalCode LIKE '[0-9][0-9][0-9][0-9]')
    );
GO

-- Kunde: navn (paakraevet), adresse og postnummer
IF OBJECT_ID(N'dbo.Customer', N'U') IS NULL
    CREATE TABLE dbo.Customer (
        CustomerId INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Customer PRIMARY KEY,
        Name       NVARCHAR(100) NOT NULL,
        Address    NVARCHAR(100) NULL,
        PostalCode CHAR(4)       NULL CONSTRAINT FK_Customer_PostalCode REFERENCES dbo.PostalCode(PostalCode),
        CONSTRAINT CK_Customer_Name CHECK (LEN(LTRIM(RTRIM(Name))) > 0)
    );
GO

-- Kontaktperson: navn (paakraevet), telefon og e-mail
IF OBJECT_ID(N'dbo.ContactPerson', N'U') IS NULL
    CREATE TABLE dbo.ContactPerson (
        ContactPersonId INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_ContactPerson PRIMARY KEY,
        CustomerId      INT NOT NULL CONSTRAINT FK_ContactPerson_Customer REFERENCES dbo.Customer(CustomerId),
        Name            NVARCHAR(100) NOT NULL,
        Phone           NVARCHAR(20)  NULL,
        Email           NVARCHAR(100) NULL
    );
GO

-- Opgave: hoerer til én kunde
IF OBJECT_ID(N'dbo.Assignment', N'U') IS NULL
    CREATE TABLE dbo.Assignment (
        AssignmentId INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Assignment PRIMARY KEY,
        CustomerId   INT NOT NULL CONSTRAINT FK_Assignment_Customer REFERENCES dbo.Customer(CustomerId),
        Title        NVARCHAR(120)  NOT NULL,
        Description  NVARCHAR(1000) NULL,
        IsActive     BIT NOT NULL CONSTRAINT DF_Assignment_IsActive DEFAULT 1
    );
GO

-- Aftale: præcis én pr. opgave (UNIQUE paa AssignmentId goer forholdet 1-1)
IF OBJECT_ID(N'dbo.Agreement', N'U') IS NULL
    CREATE TABLE dbo.Agreement (
        AgreementId           INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Agreement PRIMARY KEY,
        AssignmentId          INT NOT NULL
            CONSTRAINT FK_Agreement_Assignment REFERENCES dbo.Assignment(AssignmentId)
            CONSTRAINT UQ_Agreement_AssignmentId UNIQUE,
        ValidFrom             DATE          NOT NULL,
        ValidTo               DATE          NULL,
        HourlyRate            DECIMAL(18,2) NOT NULL,
        TransportBillable     BIT           NOT NULL,
        TransportHourlyRate   DECIMAL(18,2) NULL,
        ReportingFrequency    NVARCHAR(20)  NOT NULL,
        AgreementDocumentPath NVARCHAR(500) NULL,
        CONSTRAINT CK_Agreement_Dates CHECK (ValidTo IS NULL OR ValidTo >= ValidFrom),
        CONSTRAINT CK_Agreement_HourlyRate CHECK (HourlyRate >= 0),
        CONSTRAINT CK_Agreement_TransportRate CHECK (
            (TransportBillable = 0 AND TransportHourlyRate IS NULL)
            OR (TransportBillable = 1 AND TransportHourlyRate IS NOT NULL AND TransportHourlyRate >= 0)),
        CONSTRAINT CK_Agreement_Frequency CHECK (ReportingFrequency IN (N'Weekly', N'Biweekly', N'Monthly'))
    );
GO

-- Opgavenote: hoerer til præcis én opgave
IF OBJECT_ID(N'dbo.AssignmentNote', N'U') IS NULL
    CREATE TABLE dbo.AssignmentNote (
        NoteId       INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_AssignmentNote PRIMARY KEY,
        AssignmentId INT NOT NULL
            CONSTRAINT FK_AssignmentNote_Assignment REFERENCES dbo.Assignment(AssignmentId),
        NoteDate     DATE NOT NULL
            CONSTRAINT DF_AssignmentNote_NoteDate DEFAULT (CAST(GETDATE() AS DATE)),
        NoteText     NVARCHAR(MAX) NOT NULL,
        CONSTRAINT CK_AssignmentNote_Text CHECK (LEN(LTRIM(RTRIM(NoteText))) > 0)
    );
GO

-- ------------------------------------------------------------
-- PROCEDURER: KUNDE
-- ------------------------------------------------------------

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

    DECLARE @ExistingCity NVARCHAR(50);

    BEGIN TRY
        IF NULLIF(LTRIM(RTRIM(@Name)), N'') IS NULL
            THROW 50001, N'Kundenavn skal udfyldes.', 1;

        IF @PostalCode IS NOT NULL AND @PostalCode NOT LIKE N'[0-9][0-9][0-9][0-9]'
            THROW 50006, N'Postnummer skal være 4 cifre.', 1;

        BEGIN TRANSACTION;

        IF @PostalCode IS NOT NULL
        BEGIN
            SELECT @ExistingCity = City FROM dbo.PostalCode WHERE PostalCode = @PostalCode;

            IF @ExistingCity IS NULL
            BEGIN
                -- Nyt postnummer kraever, at byen er angivet (UC-A1, extension 3c)
                IF @City IS NULL
                    THROW 50002, N'Byen skal angives for et nyt postnummer.', 1;

                INSERT INTO dbo.PostalCode (PostalCode, City) VALUES (@PostalCode, @City);
            END
            ELSE IF @City IS NOT NULL AND @City <> @ExistingCity
            BEGIN
                -- Postnummeret findes allerede med en anden by
                DECLARE @CityMessage NVARCHAR(200) = CONCAT(N'Postnummer ', @PostalCode,
                    N' hører til ', @ExistingCity, N'. Ret byen, eller lad den stå tom.');
                THROW 50010, @CityMessage, 1;
            END;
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

    DECLARE @ExistingCity NVARCHAR(50);

    BEGIN TRY
        IF NULLIF(LTRIM(RTRIM(@Name)), N'') IS NULL
            THROW 50001, N'Kundenavn skal udfyldes.', 1;

        IF @PostalCode IS NOT NULL AND @PostalCode NOT LIKE N'[0-9][0-9][0-9][0-9]'
            THROW 50006, N'Postnummer skal være 4 cifre.', 1;

        BEGIN TRANSACTION;

        IF @PostalCode IS NOT NULL
        BEGIN
            SELECT @ExistingCity = City FROM dbo.PostalCode WHERE PostalCode = @PostalCode;

            IF @ExistingCity IS NULL
            BEGIN
                -- Nyt postnummer kraever, at byen er angivet (UC-A1, extension 3c)
                IF @City IS NULL
                    THROW 50002, N'Byen skal angives for et nyt postnummer.', 1;

                INSERT INTO dbo.PostalCode (PostalCode, City) VALUES (@PostalCode, @City);
            END
            ELSE IF @City IS NOT NULL AND @City <> @ExistingCity
            BEGIN
                -- Postnummeret findes allerede med en anden by
                DECLARE @CityMessage NVARCHAR(200) = CONCAT(N'Postnummer ', @PostalCode,
                    N' hører til ', @ExistingCity, N'. Ret byen, eller lad den stå tom.');
                THROW 50010, @CityMessage, 1;
            END;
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

-- ------------------------------------------------------------
-- PROCEDURER: KONTAKTPERSON
-- ------------------------------------------------------------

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

-- ------------------------------------------------------------
-- PROCEDURER: OPGAVE OG AFTALE
-- ------------------------------------------------------------

-- Opgaver for én kunde, med aftalens datoer og priser (til kundesiden)
CREATE OR ALTER PROCEDURE app.usp_Assignment_GetByCustomer
    @CustomerId INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT a.AssignmentId, a.CustomerId, a.Title, a.Description, a.IsActive,
           g.ValidFrom, g.ValidTo, g.HourlyRate,
           g.TransportBillable, g.TransportHourlyRate, g.ReportingFrequency,
           g.AgreementDocumentPath
    FROM dbo.Assignment AS a
    LEFT JOIN dbo.Agreement AS g ON g.AssignmentId = a.AssignmentId
    WHERE a.CustomerId = @CustomerId
    ORDER BY a.AssignmentId DESC;
END;
GO

-- Alle opgaver med aftale paa tvaers af kunder (til siden Kontrakter)
CREATE OR ALTER PROCEDURE app.usp_Assignment_GetAll
AS
BEGIN
    SET NOCOUNT ON;
    SELECT a.AssignmentId, a.CustomerId, c.Name, a.Title, a.IsActive,
           g.ValidFrom, g.ValidTo, g.HourlyRate,
           g.TransportBillable, g.TransportHourlyRate, g.ReportingFrequency
    FROM dbo.Assignment AS a
    JOIN dbo.Customer   AS c ON c.CustomerId   = a.CustomerId
    JOIN dbo.Agreement  AS g ON g.AssignmentId = a.AssignmentId
    ORDER BY c.Name, a.AssignmentId DESC;
END;
GO

-- Opretter opgave OG aftale i én transaktion
CREATE OR ALTER PROCEDURE app.usp_Assignment_Create
    @CustomerId            INT,
    @Title                 NVARCHAR(120),
    @Description           NVARCHAR(1000) = NULL,
    @ValidFrom             DATE,
    @ValidTo               DATE = NULL,
    @HourlyRate            DECIMAL(18,2),
    @TransportBillable     BIT,
    @TransportHourlyRate   DECIMAL(18,2) = NULL,
    @ReportingFrequency    NVARCHAR(20),
    @AgreementDocumentPath NVARCHAR(500) = NULL,
    @AssignmentId          INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    BEGIN TRY
        IF NULLIF(LTRIM(RTRIM(@Title)), N'') IS NULL
            THROW 50004, N'Opgavens titel skal udfyldes.', 1;

        BEGIN TRANSACTION;

        INSERT INTO dbo.Assignment (CustomerId, Title, Description)
        VALUES (@CustomerId, LTRIM(RTRIM(@Title)), NULLIF(LTRIM(RTRIM(@Description)), N''));

        SET @AssignmentId = CONVERT(INT, SCOPE_IDENTITY());

        INSERT INTO dbo.Agreement (AssignmentId, ValidFrom, ValidTo, HourlyRate,
                                   TransportBillable, TransportHourlyRate,
                                   ReportingFrequency, AgreementDocumentPath)
        VALUES (@AssignmentId, @ValidFrom, @ValidTo, @HourlyRate,
                @TransportBillable, @TransportHourlyRate,
                @ReportingFrequency, NULLIF(LTRIM(RTRIM(@AgreementDocumentPath)), N''));

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END;
GO

-- Retter opgave OG aftale i én transaktion (IsActive roeres ikke)
CREATE OR ALTER PROCEDURE app.usp_Assignment_Update
    @AssignmentId          INT,
    @Title                 NVARCHAR(120),
    @Description           NVARCHAR(1000) = NULL,
    @ValidFrom             DATE,
    @ValidTo               DATE = NULL,
    @HourlyRate            DECIMAL(18,2),
    @TransportBillable     BIT,
    @TransportHourlyRate   DECIMAL(18,2) = NULL,
    @ReportingFrequency    NVARCHAR(20),
    @AgreementDocumentPath NVARCHAR(500) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    BEGIN TRY
        IF NULLIF(LTRIM(RTRIM(@Title)), N'') IS NULL
            THROW 50004, N'Opgavens titel skal udfyldes.', 1;

        BEGIN TRANSACTION;

        UPDATE dbo.Assignment
        SET Title       = LTRIM(RTRIM(@Title)),
            Description = NULLIF(LTRIM(RTRIM(@Description)), N'')
        WHERE AssignmentId = @AssignmentId;

        IF @@ROWCOUNT = 0
            THROW 50008, N'Opgaven findes ikke.', 1;

        UPDATE dbo.Agreement
        SET ValidFrom             = @ValidFrom,
            ValidTo               = @ValidTo,
            HourlyRate            = @HourlyRate,
            TransportBillable     = @TransportBillable,
            TransportHourlyRate   = @TransportHourlyRate,
            ReportingFrequency    = @ReportingFrequency,
            AgreementDocumentPath = NULLIF(LTRIM(RTRIM(@AgreementDocumentPath)), N'')
        WHERE AssignmentId = @AssignmentId;

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END;
GO

-- ------------------------------------------------------------
-- PROCEDURER: OPGAVENOTE
-- ------------------------------------------------------------

-- Dato saettes automatisk til dags dato
CREATE OR ALTER PROCEDURE app.usp_AssignmentNote_Create
    @AssignmentId INT,
    @NoteText     NVARCHAR(MAX),
    @NoteId       INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    BEGIN TRY
        IF NULLIF(LTRIM(RTRIM(@NoteText)), N'') IS NULL
            THROW 50009, N'Notens tekst skal udfyldes.', 1;

        IF NOT EXISTS (SELECT 1 FROM dbo.Assignment WHERE AssignmentId = @AssignmentId)
            THROW 50008, N'Opgaven findes ikke.', 1;

        BEGIN TRANSACTION;

        INSERT INTO dbo.AssignmentNote (AssignmentId, NoteText)
        VALUES (@AssignmentId, LTRIM(RTRIM(@NoteText)));

        SET @NoteId = CONVERT(INT, SCOPE_IDENTITY());

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END;
GO

CREATE OR ALTER PROCEDURE app.usp_AssignmentNote_GetByAssignment
    @AssignmentId INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT NoteId, AssignmentId, NoteDate, NoteText
    FROM dbo.AssignmentNote
    WHERE AssignmentId = @AssignmentId
    ORDER BY NoteId DESC;
END;
GO

-- ------------------------------------------------------------
-- RYD OP: procedurer, der ikke bruges laengere
-- ------------------------------------------------------------
DROP PROCEDURE IF EXISTS app.usp_Customer_GetById;
GO
DROP PROCEDURE IF EXISTS app.usp_Project_Create;
GO
DROP PROCEDURE IF EXISTS app.usp_Project_GetByCustomer;
GO

-- ------------------------------------------------------------
-- RETTIGHEDER (kun hvis login findes, ellers springes det over)
-- ------------------------------------------------------------
IF EXISTS (SELECT 1 FROM sys.server_principals WHERE name = N'login_doscrm_app')
BEGIN
    IF USER_ID(N'login_doscrm_app') IS NULL
        CREATE USER login_doscrm_app FOR LOGIN login_doscrm_app;
    GRANT EXECUTE ON SCHEMA::app TO login_doscrm_app;
END;
GO

PRINT N'DOSConsult er bygget.';
GO

/* ============================================================
   FoerstNulstil - KUN hvis du vil slette ALT og starte forfra.
   Marker blokken, fjern kommentartegnene, og koer den FOER resten.
   Al data i databasen forsvinder.

   USE master;
   ALTER DATABASE DOSConsult SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
   DROP DATABASE DOSConsult;
   GO
   ============================================================ */
