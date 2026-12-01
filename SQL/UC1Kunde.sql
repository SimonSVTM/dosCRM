USE master;
GO

IF DB_ID(N'DOSConsult') IS NULL
BEGIN
    CREATE DATABASE DOSConsult;
END;
GO

ALTER DATABASE DOSConsult SET RECOVERY FULL;
GO

USE DOSConsult;
GO

IF SCHEMA_ID(N'app') IS NULL
BEGIN
    EXEC(N'CREATE SCHEMA app AUTHORIZATION dbo;');
END;
GO

IF OBJECT_ID(N'dbo.Customer', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Customer (
        CustomerId  INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Customer PRIMARY KEY,
        Name        NVARCHAR(100) NOT NULL,
        Cvr         NVARCHAR(20)  NULL,
        Email       NVARCHAR(100) NOT NULL CONSTRAINT UQ_Customer_Email UNIQUE,
        Phone       NVARCHAR(20)  NULL,
        Address     NVARCHAR(100) NULL,
        PostalCode  NVARCHAR(10)  NULL,
        City        NVARCHAR(50)  NULL,
        Country     NVARCHAR(50)  NOT NULL CONSTRAINT DF_Customer_Country DEFAULT N'Danmark'
    );
END;
GO

CREATE OR ALTER PROCEDURE app.usp_Customer_Create
    @Name       NVARCHAR(100),
    @Cvr        NVARCHAR(20)  = NULL,
    @Email      NVARCHAR(100),
    @Phone      NVARCHAR(20)  = NULL,
    @Address    NVARCHAR(100) = NULL,
    @PostalCode NVARCHAR(10)  = NULL,
    @City       NVARCHAR(50)  = NULL,
    @Country    NVARCHAR(50)  = N'Danmark',
    @CustomerId INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    IF NULLIF(LTRIM(RTRIM(@Name)), N'') IS NULL
        THROW 50001, N'Kundenavn skal udfyldes.', 1;

    IF NULLIF(LTRIM(RTRIM(@Email)), N'') IS NULL
        THROW 50002, N'E-mailadresse skal udfyldes.', 1;

    BEGIN TRY
        BEGIN TRANSACTION;

        INSERT INTO dbo.Customer (Name, Cvr, Email, Phone, Address, PostalCode, City, Country)
        VALUES (
            LTRIM(RTRIM(@Name)),
            NULLIF(LTRIM(RTRIM(@Cvr)), N''),
            LTRIM(RTRIM(@Email)),
            NULLIF(LTRIM(RTRIM(@Phone)), N''),
            NULLIF(LTRIM(RTRIM(@Address)), N''),
            NULLIF(LTRIM(RTRIM(@PostalCode)), N''),
            NULLIF(LTRIM(RTRIM(@City)), N''),
            ISNULL(NULLIF(LTRIM(RTRIM(@Country)), N''), N'Danmark')
        );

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

CREATE OR ALTER PROCEDURE app.usp_Customer_GetAll
AS
BEGIN
    SET NOCOUNT ON;
    SELECT CustomerId, Name, Cvr, Email, Phone, Address, PostalCode, City, Country
    FROM dbo.Customer
    ORDER BY Name;
END;
GO

CREATE OR ALTER PROCEDURE app.usp_Customer_Update
    @CustomerId INT,
    @Name       NVARCHAR(100),
    @Cvr        NVARCHAR(20)  = NULL,
    @Email      NVARCHAR(100),
    @Phone      NVARCHAR(20)  = NULL,
    @Address    NVARCHAR(100) = NULL,
    @PostalCode NVARCHAR(10)  = NULL,
    @City       NVARCHAR(50)  = NULL,
    @Country    NVARCHAR(50)  = N'Danmark'
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    IF NULLIF(LTRIM(RTRIM(@Name)), N'') IS NULL
        THROW 50001, N'Kundenavn skal udfyldes.', 1;

    IF NULLIF(LTRIM(RTRIM(@Email)), N'') IS NULL
        THROW 50002, N'E-mailadresse skal udfyldes.', 1;

    BEGIN TRY
        BEGIN TRANSACTION;

        UPDATE dbo.Customer
        SET Name       = LTRIM(RTRIM(@Name)),
            Cvr        = NULLIF(LTRIM(RTRIM(@Cvr)), N''),
            Email      = LTRIM(RTRIM(@Email)),
            Phone      = NULLIF(LTRIM(RTRIM(@Phone)), N''),
            Address    = NULLIF(LTRIM(RTRIM(@Address)), N''),
            PostalCode = NULLIF(LTRIM(RTRIM(@PostalCode)), N''),
            City       = NULLIF(LTRIM(RTRIM(@City)), N''),
            Country    = ISNULL(NULLIF(LTRIM(RTRIM(@Country)), N''), N'Danmark')
        WHERE CustomerId = @CustomerId;

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END;
GO

USE DOSConsult;
GO

IF USER_ID(N'login_doscrm_app') IS NULL
    CREATE USER login_doscrm_app FOR LOGIN login_doscrm_app;
GO

GRANT EXECUTE ON SCHEMA::app TO login_doscrm_app;
GO