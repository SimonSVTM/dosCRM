-- DOSConsult: lille testkoersel af Epic A (koeres som administrator efter script 1-2)
USE DOSConsult;
GO
EXEC usp_Customer_Create @Name = N'Test Konsulenthus A/S', @Address = N'Testvej 1', @PostalCode = '8000', @City = N'Aarhus C';
EXEC usp_Customer_FindByName @Name = N'konsulenthus';   -- skal finde kunden (store/smaa bogstaver er ligegyldige)

DECLARE @CustId INT = (SELECT TOP 1 CustomerId FROM CUSTOMERS WHERE Name = N'Test Konsulenthus A/S');
EXEC usp_Assignment_Create @CustomerId = @CustId, @Title = N'Testopgave', @ValidFrom = '2026-01-01',
     @HourlyRate = 700, @TransportBillable = 1, @TransportHourlyRate = 350, @ReportingFrequency = N'Monthly';

-- Note paa hele kunden og note paa en opgave (skal lykkes)
DECLARE @AsgId INT = (SELECT TOP 1 AssignmentId FROM ASSIGNMENTS WHERE Title = N'Testopgave');
EXEC usp_CustomerNote_Create @CustomerId = @CustId, @NoteText = N'Foerste samtale';
EXEC usp_CustomerNote_Create @CustomerId = @CustId, @NoteText = N'Samtale om testopgaven', @AssignmentId = @AsgId;
-- Skal fejle (opgave 999999 findes ikke for kunden):
-- EXEC usp_CustomerNote_Create @CustomerId = @CustId, @NoteText = N'Fejl', @AssignmentId = 999999;

-- Skal fejle (negativ timepris) og IKKE efterlade en opgave:
-- EXEC usp_Assignment_Create @CustomerId = @CustId, @Title = N'Fejltest', @ValidFrom = '2026-01-01',
--      @HourlyRate = -1, @TransportBillable = 0, @ReportingFrequency = N'Monthly';
-- SELECT COUNT(*) FROM ASSIGNMENTS WHERE Title = N'Fejltest';   -- skal give 0

-- Oprydning: DELETE FROM CUSTOMER_NOTES; DELETE FROM AGREEMENTS; DELETE FROM ASSIGNMENTS; DELETE FROM CUSTOMERS; DELETE FROM POSTAL_CODES;
GO
