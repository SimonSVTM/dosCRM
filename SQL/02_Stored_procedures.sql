-- DOSConsult, Epic A: stored procedures
-- Appen kalder kun disse procedurer. Alle aendringer sker i transaktioner.
USE DOSConsult;
GO

CREATE OR ALTER PROCEDURE usp_Customer_Create
    @Name       NVARCHAR(100),
    @Address    NVARCHAR(100) = NULL,
    @PostalCode CHAR(4)       = NULL,
    @City       NVARCHAR(50)  = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    BEGIN TRY
        IF @Name IS NULL OR LEN(LTRIM(RTRIM(@Name))) = 0
            THROW 50001, N'Kundens navn skal angives.', 1;

        BEGIN TRANSACTION;

        -- Nyt postnummer kraever, at byen er angivet (UC-A1, extension 3c)
        IF @PostalCode IS NOT NULL AND NOT EXISTS (SELECT 1 FROM POSTAL_CODES WHERE PostalCode = @PostalCode)
        BEGIN
            IF @City IS NULL OR LEN(LTRIM(RTRIM(@City))) = 0
                THROW 50002, N'Byen skal angives for et nyt postnummer.', 1;
            INSERT INTO POSTAL_CODES (PostalCode, City) VALUES (@PostalCode, LTRIM(RTRIM(@City)));
        END

        INSERT INTO CUSTOMERS (Name, Address, PostalCode)
        VALUES (LTRIM(RTRIM(@Name)), @Address, @PostalCode);

        DECLARE @CustomerId INT = SCOPE_IDENTITY();
        COMMIT TRANSACTION;

        SELECT @CustomerId AS CustomerId;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END
GO

CREATE OR ALTER PROCEDURE usp_Customer_FindByName
    @Name NVARCHAR(100)
AS
BEGIN
    SET NOCOUNT ON;
    -- Standard-collation i SQL Server skelner ikke mellem store og smaa bogstaver (CI)
    SELECT c.CustomerId, c.Name, c.Address, c.PostalCode, p.City
    FROM CUSTOMERS AS c
    LEFT JOIN POSTAL_CODES AS p ON p.PostalCode = c.PostalCode
    WHERE c.Name LIKE N'%' + @Name + N'%'
    ORDER BY c.Name;
END
GO

CREATE OR ALTER PROCEDURE usp_Assignment_Create
    @CustomerId            INT,
    @Title                 NVARCHAR(150),
    @Description           NVARCHAR(MAX) = NULL,
    @ValidFrom             DATE,
    @ValidTo               DATE          = NULL,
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
        -- Opgave og aftale oprettes sammen eller slet ikke
        BEGIN TRANSACTION;

        INSERT INTO ASSIGNMENTS (CustomerId, Title, Description)
        VALUES (@CustomerId, LTRIM(RTRIM(@Title)), @Description);

        DECLARE @AssignmentId INT = SCOPE_IDENTITY();

        INSERT INTO AGREEMENTS (AssignmentId, ValidFrom, ValidTo, HourlyRate, TransportBillable,
                                TransportHourlyRate, ReportingFrequency, AgreementDocumentPath)
        VALUES (@AssignmentId, @ValidFrom, @ValidTo, @HourlyRate, @TransportBillable,
                @TransportHourlyRate, @ReportingFrequency, @AgreementDocumentPath);

        COMMIT TRANSACTION;

        SELECT @AssignmentId AS AssignmentId;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END
GO

CREATE OR ALTER PROCEDURE usp_ContactPerson_Create
    @CustomerId INT,
    @Name       NVARCHAR(100),
    @JobTitle   NVARCHAR(100) = NULL,
    @Email      NVARCHAR(150) = NULL,
    @Phone      NVARCHAR(20)  = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    BEGIN TRY
        BEGIN TRANSACTION;
        INSERT INTO CONTACT_PERSONS (CustomerId, Name, JobTitle, Email, Phone)
        VALUES (@CustomerId, LTRIM(RTRIM(@Name)), @JobTitle, @Email, @Phone);
        DECLARE @ContactPersonId INT = SCOPE_IDENTITY();
        COMMIT TRANSACTION;
        SELECT @ContactPersonId AS ContactPersonId;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END
GO

CREATE OR ALTER PROCEDURE usp_CustomerNote_Create
    @CustomerId   INT,
    @NoteText     NVARCHAR(MAX),
    @AssignmentId INT = NULL      -- valgfri: noten kan handle om hele kunden
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    BEGIN TRY
        -- Opgaven skal tilhoere samme kunde som noten
        IF @AssignmentId IS NOT NULL
           AND NOT EXISTS (SELECT 1 FROM ASSIGNMENTS WHERE AssignmentId = @AssignmentId AND CustomerId = @CustomerId)
            THROW 50010, N'Opgaven hoerer ikke til den valgte kunde.', 1;
        BEGIN TRANSACTION;
        -- NoteDate faar dagens dato via tabellens DEFAULT
        INSERT INTO CUSTOMER_NOTES (CustomerId, AssignmentId, NoteText) VALUES (@CustomerId, @AssignmentId, @NoteText);
        DECLARE @NoteId INT = SCOPE_IDENTITY();
        COMMIT TRANSACTION;
        SELECT @NoteId AS NoteId;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END
GO
