-- DOSConsult, Epic A: database og tabeller
-- Koeres som administrator (fx sa eller din egen Windows-bruger).
IF DB_ID(N'DOSConsult') IS NULL
    CREATE DATABASE DOSConsult;
GO
USE DOSConsult;
GO

-- Postnummer og by (ét postnummer har én by)
CREATE TABLE POSTAL_CODES (
    PostalCode CHAR(4)      NOT NULL CONSTRAINT PK_POSTAL_CODES PRIMARY KEY,
    City       NVARCHAR(50) NOT NULL
);

-- Kunde = den, der faar fakturaen (konsulenthus eller slutkunde ved direkte opgave)
CREATE TABLE CUSTOMERS (
    CustomerId INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_CUSTOMERS PRIMARY KEY,
    Name       NVARCHAR(100)     NOT NULL,
    Address    NVARCHAR(100)     NULL,
    PostalCode CHAR(4)           NULL
        CONSTRAINT FK_CUSTOMERS_POSTAL_CODES REFERENCES POSTAL_CODES(PostalCode),
    CONSTRAINT CK_CUSTOMERS_Name CHECK (LEN(LTRIM(RTRIM(Name))) > 0)
);

CREATE TABLE CONTACT_PERSONS (
    ContactPersonId INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_CONTACT_PERSONS PRIMARY KEY,
    CustomerId      INT           NOT NULL
        CONSTRAINT FK_CONTACT_PERSONS_CUSTOMERS REFERENCES CUSTOMERS(CustomerId),
    Name            NVARCHAR(100) NOT NULL,
    JobTitle        NVARCHAR(100) NULL,
    Email           NVARCHAR(150) NULL,
    Phone           NVARCHAR(20)  NULL,
    CONSTRAINT CK_CONTACT_PERSONS_Name CHECK (LEN(LTRIM(RTRIM(Name))) > 0)
);

CREATE TABLE ASSIGNMENTS (
    AssignmentId INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_ASSIGNMENTS PRIMARY KEY,
    CustomerId   INT           NOT NULL
        CONSTRAINT FK_ASSIGNMENTS_CUSTOMERS REFERENCES CUSTOMERS(CustomerId),
    Title        NVARCHAR(150) NOT NULL,
    Description  NVARCHAR(MAX) NULL,
    IsActive     BIT           NOT NULL CONSTRAINT DF_ASSIGNMENTS_IsActive DEFAULT (1),
    CONSTRAINT CK_ASSIGNMENTS_Title CHECK (LEN(LTRIM(RTRIM(Title))) > 0)
);

CREATE TABLE CUSTOMER_NOTES (
    NoteId     INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_CUSTOMER_NOTES PRIMARY KEY,
    CustomerId INT           NOT NULL
        CONSTRAINT FK_CUSTOMER_NOTES_CUSTOMERS REFERENCES CUSTOMERS(CustomerId),
    AssignmentId INT         NULL
        CONSTRAINT FK_CUSTOMER_NOTES_ASSIGNMENTS REFERENCES ASSIGNMENTS(AssignmentId),
    NoteDate   DATE          NOT NULL CONSTRAINT DF_CUSTOMER_NOTES_NoteDate DEFAULT (CAST(GETDATE() AS DATE)),
    NoteText   NVARCHAR(MAX) NOT NULL,
    CONSTRAINT CK_CUSTOMER_NOTES_Text CHECK (LEN(LTRIM(RTRIM(NoteText))) > 0)
);

-- UNIQUE paa AssignmentId goer, at en opgave hoejst har én aftale (1-1)
CREATE TABLE AGREEMENTS (
    AgreementId           INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_AGREEMENTS PRIMARY KEY,
    AssignmentId          INT           NOT NULL
        CONSTRAINT FK_AGREEMENTS_ASSIGNMENTS REFERENCES ASSIGNMENTS(AssignmentId)
        CONSTRAINT UQ_AGREEMENTS_AssignmentId UNIQUE,
    ValidFrom             DATE          NOT NULL,
    ValidTo               DATE          NULL,
    HourlyRate            DECIMAL(18,2) NOT NULL,
    TransportBillable     BIT           NOT NULL,
    TransportHourlyRate   DECIMAL(18,2) NULL,
    ReportingFrequency    NVARCHAR(20)  NOT NULL,
    AgreementDocumentPath NVARCHAR(500) NULL,
    CONSTRAINT CK_AGREEMENTS_Dates CHECK (ValidTo IS NULL OR ValidTo >= ValidFrom),
    CONSTRAINT CK_AGREEMENTS_HourlyRate CHECK (HourlyRate >= 0),
    CONSTRAINT CK_AGREEMENTS_TransportRate CHECK (
        (TransportBillable = 0 AND TransportHourlyRate IS NULL)
        OR (TransportBillable = 1 AND TransportHourlyRate IS NOT NULL AND TransportHourlyRate >= 0)),
    CONSTRAINT CK_AGREEMENTS_Frequency CHECK (ReportingFrequency IN (N'Weekly', N'Biweekly', N'Monthly'))
);
GO
