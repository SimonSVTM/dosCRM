/*
DOSConsult Database
02_EpicA_StoredProcedures
*/

USE DOSConsult
GO

/*================================================CUSTOMER STORED PROCEDURES======================================*/
/* Create Customer */
CREATE OR ALTER PROCEDURE app.usp_Customer_Create
    @Name       NVARCHAR(100),
    @Email      NVARCHAR(100) = NULL,
    @PhoneNumber NVARCHAR(20)  = NULL,
    @Address    NVARCHAR(100) = NULL,
    @PostalCode NVARCHAR(10) = NULL,
    @CustomerId INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    --Kundenavn er obligatorisk
    IF NULLIF(LTRIM(RTRIM(@Name)), N'') IS NULL
        THROW 50001, N'Kundenavn skal udfyldes.', 1;

    BEGIN TRY
        BEGIN TRANSACTION;

        INSERT INTO dbo.Customers (Name, Email, PhoneNumber, Address, PostalCode)
        VALUES (
            LTRIM(RTRIM(@Name)),
            NULLIF(LTRIM(RTRIM(@Email)),N''),
            NULLIF(LTRIM(RTRIM(@PhoneNumber)), N''),
            NULLIF(LTRIM(RTRIM(@Address)), N''),
            NULLIF(LTRIM(RTRIM(@PostalCode)), N'')
        );

        --Returnér det nye Id
        SET @CustomerId = CONVERT(INT, SCOPE_IDENTITY());

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END;
GO

/* Get Customer By Id  */
CREATE OR ALTER PROCEDURE app.usp_Customer_GetById
(@CustomerId INT)
AS
BEGIN
    SET NOCOUNT ON;
    SELECT CustomerId, Name, Email, PhoneNumber, Address, PostalCode
    FROM dbo.Customers
    WHERE CustomerId = @CustomerId;
END;
GO

/* Get All Customer*/
CREATE OR ALTER PROCEDURE app.usp_Customer_GetAll
AS
BEGIN
    SET NOCOUNT ON;
    SELECT CustomerId, Name, Email, PhoneNumber, Address, PostalCode
    FROM dbo.Customers
    ORDER BY Name;
END;
GO

/* Update Customer */
CREATE OR ALTER PROCEDURE app.usp_Customer_Update
    @CustomerId INT,
    @Name       NVARCHAR(100),
    @Email      NVARCHAR(100) = NULL,
    @PhoneNumber NVARCHAR(20)  = NULL,
    @Address    NVARCHAR(100) = NULL,
    @PostalCode NVARCHAR(10)  = NULL

AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    IF NULLIF(LTRIM(RTRIM(@Name)), N'') IS NULL
        THROW 50001, N'Kundenavn skal udfyldes.', 1;

    BEGIN TRY
        BEGIN TRANSACTION;

        UPDATE dbo.Customers
        SET Name       = LTRIM(RTRIM(@Name)),
            Email      = NULLIF(LTRIM(RTRIM(@Email)),N''),
            PhoneNumber = NULLIF(LTRIM(RTRIM(@PhoneNumber)), N''),
            Address    = NULLIF(LTRIM(RTRIM(@Address)), N''),
            PostalCode = NULLIF(LTRIM(RTRIM(@PostalCode)), N'')

        WHERE CustomerId = @CustomerId;
        IF @@ROWCOUNT = 0
        THROW 50002, N'Kunden blev ikke fundet.', 1;

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END;
GO

/*Delete Customer*/
CREATE OR ALTER PROCEDURE app.usp_Customer_Delete
    @CustomerId INT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    BEGIN TRY
        BEGIN TRANSACTION;

        DELETE n
        FROM dbo.AssignmentNote AS n
        INNER JOIN dbo.Assignment AS a ON a.AssignmentId = n.AssignmentId
        WHERE a.CustomerId = @CustomerId;

        DELETE g
        FROM dbo.Agreement AS g
        INNER JOIN dbo.Assignment AS a ON a.AssignmentId = g.AssignmentId
        WHERE a.CustomerId = @CustomerId;

        DELETE FROM dbo.Assignment
        WHERE CustomerId = @CustomerId;

        DELETE FROM dbo.ContactPerson
        WHERE CustomerId = @CustomerId;

        DELETE FROM dbo.Customer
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

/*================================================CONTACTPERSON STORED PROCEDURES======================================*/
/* Create ContactPerson */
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
        THROW 50010, N'Kontaktpersonens navn skal udfyldes.', 1;

    BEGIN TRY
    BEGIN TRANSACTION;
        INSERT INTO dbo.ContactPersons (CustomerId, Name, JobTitle, Email, Phone)
        VALUES (
            @CustomerId,
            LTRIM(RTRIM(@Name)),
            NULLIF(LTRIM(RTRIM(@JobTitle)), N''),
            NULLIF(LTRIM(RTRIM(@Email)), N''),
            NULLIF(LTRIM(RTRIM(@Phone)), N'')
            );

        SET @ContactPersonId = CONVERT(INT, SCOPE_IDENTITY());
        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
        ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END;
GO

/* Get ContactPerson by Customer */
CREATE OR ALTER PROCEDURE app.usp_ContactPerson_GetByCustomer
    @CustomerId INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT ContactPersonId, CustomerId, Name, JobTitle, Email, Phone
    FROM dbo.ContactPersons
    WHERE CustomerId = @CustomerId
    ORDER BY ContactPersonId DESC;
END;
GO

/* Get ContactPerson by Id  */
CREATE OR ALTER PROCEDURE app.usp_ContactPerson_GetById
(@ContactPersonId INT)
AS
BEGIN
    SET NOCOUNT ON;
    SELECT ContactPersonId, CustomerId, Name, JobTitle, Email, Phone
    FROM dbo.ContactPersons
    WHERE ContactPersonId = @ContactPersonId;
END;
GO


/* Update ContactPerson */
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
        THROW 50011, N'Kontaktpersonens navn skal udfyldes.', 1;

    BEGIN TRY
        BEGIN TRANSACTION;
            UPDATE dbo.ContactPersons
            SET 
            Name = LTRIM(RTRIM(@Name)),
            JobTitle = NULLIF(LTRIM(RTRIM(@JobTitle)), N''),
            Email    = NULLIF(LTRIM(RTRIM(@Email)), N''),
            Phone    = NULLIF(LTRIM(RTRIM(@Phone)), N'')
            WHERE ContactPersonId = @ContactPersonId
            AND CustomerId      = @CustomerId;

            IF @@ROWCOUNT = 0
                THROW 50012, N'Kontaktpersonen blev ikke fundet.', 1;
        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;
            THROW;
    END CATCH
END;
GO

/* Delete ContactPerson */
CREATE OR ALTER PROCEDURE app.usp_ContactPerson_Delete
    @ContactPersonId INT,
    @CustomerId      INT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    DELETE FROM dbo.ContactPerson
    WHERE ContactPersonId = @ContactPersonId
      AND CustomerId      = @CustomerId;

    IF @@ROWCOUNT = 0
        THROW 50005, N'Kontaktpersonen blev ikke fundet.', 1;
END;
GO

/*================================================ASSIGNMENT STORED PROCEDURES======================================*/
/* Create Assignment */
CREATE OR ALTER PROCEDURE app.usp_Assignment_Create
    @CustomerId  INT,
    @Title       NVARCHAR(120),
    @Description NVARCHAR(1000) = NULL,
    @Status      NVARCHAR(30)   = N'Aktiv',
    @AssignmentId INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    IF NULLIF(LTRIM(RTRIM(@Title)), N'') IS NULL
        THROW 50020, N'Projekttitel skal udfyldes.', 1;
BEGIN TRY
    BEGIN TRANSACTION;
        INSERT INTO dbo.Assignments (CustomerId, Title, Description, Status)
        VALUES (
        @CustomerId,
        LTRIM(RTRIM(@Title)),
        NULLIF(LTRIM(RTRIM(@Description)), N''),
        ISNULL(NULLIF(LTRIM(RTRIM(@Status)), N''), N'Aktiv')
        );

        SET @AssignmentId = CONVERT(INT, SCOPE_IDENTITY());
        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
        ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END;
GO

/* Get Assignment by Customer */
CREATE OR ALTER PROCEDURE app.usp_Assignment_GetByCustomer
    @CustomerId INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT AssignmentId, CustomerId, Title, Description, Status
    FROM dbo.Assignments
    WHERE CustomerId = @CustomerId
    ORDER BY AssignmentId DESC;
END;
GO

/* Get Assignment by Id */
CREATE OR ALTER PROCEDURE app.usp_Assignment_GetById
    @AssignmentId INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT AssignmentId, CustomerId, Title, Description, Status
    FROM dbo.Assignments
    WHERE AssignmentId = @AssignmentId;
END;
GO

/* Update Assignment */
CREATE OR ALTER PROCEDURE app.usp_Assignment_Update
    @CustomerId  INT,
    @AssignmentId INT,
    @Title       NVARCHAR(120),
    @Description NVARCHAR(1000) = NULL,
    @Status      NVARCHAR(30)   = N'Aktiv'
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    IF NULLIF(LTRIM(RTRIM(@Title)), N'') IS NULL
        THROW 50021, N'Opgavens titel skal udfyldes.', 1;

    BEGIN TRY
        BEGIN TRANSACTION;
            UPDATE dbo.Assignments
            SET 
            Title = LTRIM(RTRIM(@Title)),
            Description = NULLIF(LTRIM(RTRIM(@Description)), N''),
            Status = ISNULL(NULLIF(LTRIM(RTRIM(@Status)), N''), N'Aktiv')
            WHERE AssignmentId = @AssignmentId
            AND CustomerId      = @CustomerId;

            IF @@ROWCOUNT = 0
                THROW 50022, N'Opgaven blev ikke fundet.', 1;

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END;
GO


/* Delete Assignment */

CREATE OR ALTER PROCEDURE app.usp_Assignment_Delete
    @AssignmentId INT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    BEGIN TRY
        BEGIN TRANSACTION;

        DELETE FROM dbo.AssignmentNote WHERE AssignmentId = @AssignmentId;
        DELETE FROM dbo.Agreement      WHERE AssignmentId = @AssignmentId;
        DELETE FROM dbo.Assignment     WHERE AssignmentId = @AssignmentId;

        IF @@ROWCOUNT = 0
            THROW 50008, N'Opgaven blev ikke fundet.', 1;

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END;
GO


/*================================================AGREEMENT STORED PROCEDURES======================================*/
/* Create Agreement  */
CREATE OR ALTER PROCEDURE app.usp_Agreement_Create
    @AssignmentId INT,
    @ValidFrom DATE,
    @ValidTo DATE = NULL,
    @HourlyRate DECIMAL(18,2),
    @TransportBillable BIT,
    @TransportHourlyRate DECIMAL(18,2) = NULL,
    @ReportingPeriod NVARCHAR(20)
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    IF @HourlyRate < 0
        THROW 50030, N'Timetakst må ikke være negativ.', 1;
    IF @TransportBillable = 1 AND @TransportHourlyRate IS NULL
        THROW 50031, N'Transporttimepris skal angives.', 1;

    BEGIN TRY
        BEGIN TRANSACTION;
            INSERT INTO dbo.Agreements(
            AssignmentId, ValidFrom, ValidTo, HourlyRate, TransportBillable, TransportHourlyRate, ReportingPeriod
            )
            VALUES (
            @AssignmentId,
            @ValidFrom,
            @ValidTo,
            @HourlyRate,
            @TransportBillable,
            @TransportHourlyRate,
            @ReportingPeriod
            );
        COMMIT TRANSACTION;
    END TRY

    BEGIN CATCH
        IF @@TRANCOUNT > 0
        ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END;
GO

/* Get Agreement by Assignment */
CREATE OR ALTER PROCEDURE app.usp_Agreement_GetByAssignment
    @AssignmentId INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT AssignmentId, ValidFrom, ValidTo, HourlyRate, TransportBillable, TransportHourlyRate, ReportingPeriod
    FROM dbo.Agreements
    WHERE AssignmentId = @AssignmentId;
END;
GO


/* Update Agreement */
CREATE OR ALTER PROCEDURE app.usp_Agreement_Update
    @AssignmentId INT,
    @ValidFrom DATE,
    @ValidTo DATE = NULL,
    @HourlyRate DECIMAL(18,2),
    @TransportBillable BIT,
    @TransportHourlyRate DECIMAL(18,2) = NULL,
    @ReportingPeriod NVARCHAR(20)
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    IF @HourlyRate < 0
        THROW 50032, N'Timetakst må ikke være negativ.', 1;
    IF @TransportBillable = 1 AND @TransportHourlyRate IS NULL
        THROW 50033, N'Transporttimepris skal angives.', 1;

    BEGIN TRY
        BEGIN TRANSACTION;
            UPDATE dbo.Agreements
            SET 
            ValidFrom = @ValidFrom,
            ValidTo = @ValidTo,
            HourlyRate = @HourlyRate,
            TransportBillable = @TransportBillable,
            TransportHourlyRate = @TransportHourlyRate,
            ReportingPeriod = @ReportingPeriod
            WHERE AssignmentId = @AssignmentId;

            IF @@ROWCOUNT = 0
                THROW 50034, N'Aftalen blev ikke fundet.', 1;

        COMMIT TRANSACTION;
     END TRY
     
     BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;
        THROW;
    END CATCH
  
END;
GO

/* Delete Agreement */
CREATE OR ALTER PROCEDURE app.usp_Agreement_Delete
(@AssignmentId INT)

AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    BEGIN TRY
        BEGIN TRANSACTION;
        DELETE 
        FROM dbo.Agreements
        WHERE AssignmentId = @AssignmentId;

        IF @@ROWCOUNT = 0
            THROW 50035, N'Aftalen blev ikke fundet.', 1;
        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;
            THROW;
    END CATCH
END;
GO




/*================================================ASSIGNMENTNOTE STORED PROCEDURES======================================*/
/* Create AssignmentNote */
CREATE OR ALTER PROCEDURE app.usp_AssignmentNote_Create
    @AssignmentId  INT,
    @Description NVARCHAR(MAX),
    @NoteId INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    IF NULLIF(LTRIM(RTRIM(@Description)), N'') IS NULL
        THROW 50040, N'Notebeskrivelsen skal udfyldes.', 1;

BEGIN TRY
    BEGIN TRANSACTION;
        INSERT INTO dbo.AssignmentNotes (AssignmentId, Description)
        VALUES (
            @AssignmentId,
            LTRIM(RTRIM(@Description))
            );

        SET @NoteId = CONVERT(INT, SCOPE_IDENTITY());
    COMMIT TRANSACTION;

    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END;
GO


/* Get AssignmentNote by Assignment  */
CREATE OR ALTER PROCEDURE app.usp_AssignmentNote_GetByAssignment
    @AssignmentId INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT NoteId, AssignmentId, Description, CreatedDate
    FROM dbo.AssignmentNotes
    WHERE AssignmentId = @AssignmentId
    ORDER BY CreatedDate DESC;
END;
GO

/* Get AssignmentNote by Id  */
CREATE OR ALTER PROCEDURE app.usp_AssignmentNote_GetById
(@NoteId INT)
AS
BEGIN
    SET NOCOUNT ON;
    SELECT NoteId, AssignmentId, Description, CreatedDate
    FROM dbo.AssignmentNotes
    WHERE NoteId = @NoteId;
END;
GO


/* Update AssignmentNote */
CREATE OR ALTER PROCEDURE app.usp_AssignmentNote_Update
    @NoteId  INT,
    @Description NVARCHAR(MAX)
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    IF NULLIF(LTRIM(RTRIM(@Description)), N'') IS NULL
        THROW 50041, N'Notebeskrivelsen skal udfyldes.', 1;

    BEGIN TRY
        BEGIN TRANSACTION;
            UPDATE dbo.AssignmentNotes
            SET 
            Description = LTRIM(RTRIM(@Description))
            WHERE NoteId = @NoteId;

            IF @@ROWCOUNT = 0
                THROW 50042, N'Noten blev ikke fundet.', 1;
        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;
            THROW;
    END CATCH
END;
GO

/* Delete AssignmentNote */
CREATE OR ALTER PROCEDURE app.usp_AssignmentNote_Delete
(@NoteId INT)

AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    BEGIN TRY
        BEGIN TRANSACTION;
            DELETE 
            FROM dbo.AssignmentNotes
            WHERE NoteId = @NoteId;

            IF @@ROWCOUNT = 0
                THROW 50043, N'Noten blev ikke fundet.', 1;
        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;
            THROW;
    END CATCH
END;
GO
