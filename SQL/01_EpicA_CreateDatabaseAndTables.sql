/*
DOSConsult Database
01_EpicA_CreateDatabaseAndTables
*/

USE master;
GO

/*Opret database hvis den ikke allerede findes*/
IF DB_ID(N'DOSConsult') IS NULL
BEGIN
    CREATE DATABASE DOSConsult;
END;
GO

/*Anvend Full Recovery Model*/
ALTER DATABASE DOSConsult SET RECOVERY FULL;
GO

USE DOSConsult;
GO

/*Opret schema til stored procedures*/
IF SCHEMA_ID(N'app') IS NULL
BEGIN
    EXEC(N'CREATE SCHEMA app AUTHORIZATION dbo;');
END;
GO

/*Customers - Kunder - Tabel*/
IF OBJECT_ID(N'dbo.Customers', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Customers (
        CustomerId  INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Customers PRIMARY KEY,
        Name        NVARCHAR(100) NOT NULL,
        Email       NVARCHAR(100) NULL,
        PhoneNumber NVARCHAR(20)  NULL,
        Address     NVARCHAR(100) NULL,
        PostalCode  NVARCHAR(10)  NULL
    );
END;
GO

/*ContactPersons - Kontaktpersoner - Tabel*/
IF OBJECT_ID(N'dbo.ContactPersons', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.ContactPersons (
        ContactPersonId INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_ContactPersons PRIMARY KEY,
        CustomerId      INT NOT NULL CONSTRAINT FK_ContactPersons_Customers REFERENCES dbo.Customers(CustomerId),
        Name            NVARCHAR(100) NOT NULL,
        JobTitle        NVARCHAR(100) NULL,
        Email           NVARCHAR(100) NULL,
        Phone           NVARCHAR(20)  NULL
    );
END;
GO

/*Assignments - Opgaver - Tabel*/
IF OBJECT_ID(N'dbo.Assignments', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Assignments (
        AssignmentId   INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Assignments PRIMARY KEY,
        CustomerId  INT NOT NULL CONSTRAINT FK_Assignments_Customers REFERENCES dbo.Customers(CustomerId),
        Title       NVARCHAR(120) NOT NULL,
        Description NVARCHAR(1000) NULL,
        Status      NVARCHAR(30)  NOT NULL CONSTRAINT DF_Assignments_Status DEFAULT N'Aktiv',

        /*Kun gyldige statusværdier tillades*/
        CONSTRAINT CK_Assignments_Status CHECK (Status IN (N'Aktiv',N'Afsluttet',N'Annulleret'))
    );
END;
GO

/*Agreements - Aftaler - Tabel*/
IF OBJECT_ID(N'dbo.Agreements',N'U') IS NULL
BEGIN
CREATE TABLE dbo.Agreements
(
AssignmentId INT NOT NULL,
ValidFrom DATE NOT NULL,
ValidTo DATE NULL,
HourlyRate DECIMAL (18,2) NOT NULL,
TransportBillable BIT NOT NULL CONSTRAINT DF_Agreements_TransportBillable DEFAULT 0,
TransportHourlyRate DECIMAL (18,2) NULL,
ReportingPeriod NVARCHAR (20) NOT NULL,

CONSTRAINT PK_Agreements
PRIMARY KEY (AssignmentId),

CONSTRAINT FK_Agreements_Assignments
FOREIGN KEY (AssignmentId)
REFERENCES dbo.Assignments(AssignmentId),

/*Beløb må ikke være negative*/
CONSTRAINT CK_Agreements_HourlyRate CHECK (HourlyRate >=0),
CONSTRAINT CK_Agreements_TransportHourlyRate CHECK (TransportHourlyRate IS NULL OR TransportHourlyRate >=0),

/*Rapporteringsfrekvenser*/
CONSTRAINT CK_Agreements_ReportingPeriod CHECK (ReportingPeriod IN (N'Ugentlig',N'Hver 2. uge',N'Månedlig')),

/*Startdatoen skal være før slutdatoen(hvis den er fastsat)*/
CONSTRAINT CK_Agreements_ValidDates CHECK (ValidTo IS NULL OR ValidTo >= ValidFrom),

/*Sikrer sammenhængen mellem transportfelterne*/
CONSTRAINT CK_Agreements_Transport 
CHECK ((TransportBillable = 0 AND TransportHourlyRate IS NULL) OR (TransportBillable = 1 AND TransportHourlyRate IS NOT NULL))
);
END;
GO

/*AssignmentNotes - Opgavenoter - Tabel*/
IF OBJECT_ID(N'dbo.AssignmentNotes',N'U') IS NULL
BEGIN
CREATE TABLE dbo.AssignmentNotes
(
NoteId INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_AssignmentNotes PRIMARY KEY,
AssignmentId INT NOT NULL CONSTRAINT FK_AssignmentNotes_Assignments FOREIGN KEY REFERENCES dbo.Assignments(AssignmentId),
Description NVARCHAR(MAX) NOT NULL,
CreatedDate DATETIME2 NOT NULL CONSTRAINT DF_AssignmentNotes_CreatedDate DEFAULT SYSUTCDATETIME()
);
END;
GO