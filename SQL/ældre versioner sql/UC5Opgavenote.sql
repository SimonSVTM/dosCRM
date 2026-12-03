USE DOSConsult;
GO

-- ============================================================
-- UC-A5: Opgavenote
-- En note hoerer til praecis én opgave (en kunde kan have flere opgaver).
-- Scriptet kan koeres flere gange.
-- ============================================================

-- 1) Tabel
IF OBJECT_ID(N'dbo.AssignmentNote', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.AssignmentNote (
        NoteId       INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_AssignmentNote PRIMARY KEY,
        AssignmentId INT NOT NULL
            CONSTRAINT FK_AssignmentNote_Assignment REFERENCES dbo.Assignment(AssignmentId),
        NoteDate     DATE NOT NULL
            CONSTRAINT DF_AssignmentNote_NoteDate DEFAULT (CAST(GETDATE() AS DATE)),
        NoteText     NVARCHAR(MAX) NOT NULL,
        CONSTRAINT CK_AssignmentNote_Text CHECK (LEN(LTRIM(RTRIM(NoteText))) > 0)
    );
END;
GO

-- 2) Opret note (dato saettes automatisk til dags dato)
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

-- 3) Hent noter til en opgave (nyeste foerst)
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
