-- DOSConsult: login til appen, som KUN maa koere stored procedures.
-- AENDR adgangskoden, foer scriptet koeres. Koeres som administrator.
USE master;
GO
IF NOT EXISTS (SELECT 1 FROM sys.server_principals WHERE name = N'DOSConsultApp')
    CREATE LOGIN DOSConsultApp WITH PASSWORD = N'SkiftMig-Foer-Koersel-1!', CHECK_POLICY = ON;
GO
USE DOSConsult;
GO
IF NOT EXISTS (SELECT 1 FROM sys.database_principals WHERE name = N'DOSConsultApp')
    CREATE USER DOSConsultApp FOR LOGIN DOSConsultApp;
GO
-- Kun EXECUTE: ingen SELECT, INSERT, UPDATE eller DELETE direkte paa tabeller
GRANT EXECUTE ON SCHEMA::dbo TO DOSConsultApp;
GO
