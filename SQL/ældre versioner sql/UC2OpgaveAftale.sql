USE DOSConsult;
GO

-- 1) Project -> Assignment (kun hvis det ikke allerede er gjort)
IF OBJECT_ID(N'dbo.Project', N'U') IS NOT NULL
   AND OBJECT_ID(N'dbo.Assignment', N'U') IS NULL
BEGIN
    EXEC sp_rename N'dbo.Project', N'Assignment';
    EXEC sp_rename N'dbo.Assignment.ProjectId', N'AssignmentId', N'COLUMN';
END;
GO

-- 2) Status (tekst) -> IsActive (bit)
IF COL_LENGTH(N'dbo.Assignment', N'IsActive') IS NULL
    ALTER TABLE dbo.Assignment ADD IsActive BIT NOT NULL
        CONSTRAINT DF_Assignment_IsActive DEFAULT 1;
GO

IF COL_LENGTH(N'dbo.Assignment', N'Status') IS NOT NULL
BEGIN
    UPDATE dbo.Assignment
    SET IsActive = CASE WHEN Status = N'Aktiv' THEN 1 ELSE 0 END;

    ALTER TABLE dbo.Assignment DROP CONSTRAINT DF_Project_Status;
    ALTER TABLE dbo.Assignment DROP COLUMN Status;
END;
GO

-- 3) Aftale-tabellen. UNIQUE paa AssignmentId goer forholdet 1-1
IF OBJECT_ID(N'dbo.Agreement', N'U') IS NULL
BEGIN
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
END;
GO

-- 4) Hent opgaver (erstatter usp_Project_GetByCustomer)
CREATE OR ALTER PROCEDURE app.usp_Assignment_GetByCustomer
    @CustomerId INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT AssignmentId, CustomerId, Title, Description, IsActive
    FROM dbo.Assignment
    WHERE CustomerId = @CustomerId
    ORDER BY AssignmentId DESC;
END;
GO

-- 5) Opret opgave OG aftale i én transaktion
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
