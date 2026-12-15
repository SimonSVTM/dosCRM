-- ============================================================
-- TEST af Epic C (kør EFTER DOSConsult_OpbygV3.sql, i ét vindue)
-- Hver test skriver FORVENTET, og så ser du selv, om resultatet passer.
-- Scriptet opretter testdata (Kunde A / Raadgivning) og bruger dem.
-- ============================================================
USE DOSConsult;
GO
SET NOCOUNT ON;

DECLARE @CustomerId INT, @AssignmentId INT, @InvoiceId INT;

-- Testdata: samme tal som i objektmodellen (timeloen 900, transporttimeloen 450, transport fakturerbar)
INSERT INTO dbo.Customer (Name) VALUES (N'Kunde A');
SET @CustomerId = SCOPE_IDENTITY();
INSERT INTO dbo.Assignment (CustomerId, Title) VALUES (@CustomerId, N'Rådgivning');
SET @AssignmentId = SCOPE_IDENTITY();
INSERT INTO dbo.Agreement (AssignmentId, ValidFrom, ValidTo, HourlyRate, TransportBillable, TransportHourlyRate, ReportingFrequency)
VALUES (@AssignmentId, '20261101', '20270131', 900, 1, 450, N'Monthly');

INSERT INTO dbo.TimeRegistration (AssignmentId, RegistrationDate, ServiceType, DurationHours) VALUES
    (@AssignmentId, '20261202', N'Consulting', 3.00),
    (@AssignmentId, '20261202', N'Transport',  0.75),
    (@AssignmentId, '20261203', N'Consulting', 1.50),
    (@AssignmentId, '20261214', N'Consulting', 2.00);

PRINT N'--- Test 1: opret fakturagrundlag 01-12 til 10-12 med de rigtige tal';
PRINT N'FORVENTET: lykkes, 3 registreringer faktureret, beløb 4387.50';
EXEC app.usp_Invoice_Create @AssignmentId, '20261201', '20261210', 3, 4.50, 0.75, @InvoiceId OUTPUT;
SELECT @InvoiceId AS InvoiceId;
SELECT InvoiceId, ConsultingHours, TransportHours, HourlyRate, TransportHourlyRate, Amount FROM dbo.Invoice WHERE InvoiceId = @InvoiceId;
SELECT RegistrationDate, ServiceType, DurationHours, InvoiceId FROM dbo.TimeRegistration WHERE AssignmentId = @AssignmentId ORDER BY RegistrationDate, ServiceType;

PRINT N'--- Test 2: samme kald igen (dobbeltfakturering)';
PRINT N'FORVENTET: fejl 50024, intet nyt fakturagrundlag';
BEGIN TRY
    EXEC app.usp_Invoice_Create @AssignmentId, '20261201', '20261210', 3, 4.50, 0.75, @InvoiceId OUTPUT;
    PRINT N'FEJL I TESTEN: kaldet lykkedes';
END TRY
BEGIN CATCH
    PRINT N'Fik fejl ' + CAST(ERROR_NUMBER() AS NVARCHAR(10)) + N': ' + ERROR_MESSAGE();
END CATCH
SELECT COUNT(*) AS AntalFakturagrundlag FROM dbo.Invoice WHERE AssignmentId = @AssignmentId;

PRINT N'--- Test 3: konsulenten så 2 registreringer, men der er kun 1 (registrering ændret)';
PRINT N'FORVENTET: fejl 50025, og registreringen 14-12 har stadig InvoiceId = NULL (rullet tilbage)';
BEGIN TRY
    EXEC app.usp_Invoice_Create @AssignmentId, '20261211', '20261214', 2, 4.00, 0.00, @InvoiceId OUTPUT;
    PRINT N'FEJL I TESTEN: kaldet lykkedes';
END TRY
BEGIN CATCH
    PRINT N'Fik fejl ' + CAST(ERROR_NUMBER() AS NVARCHAR(10)) + N': ' + ERROR_MESSAGE();
END CATCH
SELECT RegistrationDate, InvoiceId FROM dbo.TimeRegistration WHERE AssignmentId = @AssignmentId AND RegistrationDate = '20261214';

PRINT N'--- Test 4: opret fakturagrundlag 11-12 til 14-12 med de rigtige tal';
PRINT N'FORVENTET: lykkes, 1 registrering, beløb 1800.00 (2,0 t x 900)';
EXEC app.usp_Invoice_Create @AssignmentId, '20261211', '20261214', 1, 2.00, 0.00, @InvoiceId OUTPUT;
SELECT InvoiceId, ConsultingHours, TransportHours, Amount FROM dbo.Invoice WHERE InvoiceId = @InvoiceId;

PRINT N'--- Test 5: til-dato før fra-dato';
PRINT N'FORVENTET: fejl 50023';
BEGIN TRY
    EXEC app.usp_Invoice_Create @AssignmentId, '20261210', '20261201', 0, 0, 0, @InvoiceId OUTPUT;
    PRINT N'FEJL I TESTEN: kaldet lykkedes';
END TRY
BEGIN CATCH
    PRINT N'Fik fejl ' + CAST(ERROR_NUMBER() AS NVARCHAR(10)) + N': ' + ERROR_MESSAGE();
END CATCH

PRINT N'--- Test 6: opgave findes ikke';
PRINT N'FORVENTET: fejl 50022';
BEGIN TRY
    EXEC app.usp_Invoice_Create 999999, '20261201', '20261210', 0, 0, 0, @InvoiceId OUTPUT;
    PRINT N'FEJL I TESTEN: kaldet lykkedes';
END TRY
BEGIN CATCH
    PRINT N'Fik fejl ' + CAST(ERROR_NUMBER() AS NVARCHAR(10)) + N': ' + ERROR_MESSAGE();
END CATCH

PRINT N'--- Test 7: læseprocedurer';
PRINT N'FORVENTET: rapport med 4 linjer; 2 fakturagrundlag, nyeste først; 3 registreringer i det første fakturagrundlag';
EXEC app.usp_TimeReport_Get @AssignmentId, '20261201', '20261231';
EXEC app.usp_Invoice_GetAll;
DECLARE @First INT = (SELECT MIN(InvoiceId) FROM dbo.Invoice WHERE AssignmentId = @AssignmentId);
EXEC app.usp_TimeRegistration_GetByInvoice @First;
EXEC app.usp_TimeRegistration_CountInvoiced @AssignmentId, '20261201', '20261231';   -- forventet 4
EXEC app.usp_Overview_UninvoicedHours;                                                 -- forventet: ingen rækker for Kunde A
GO
