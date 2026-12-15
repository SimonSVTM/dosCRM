-- Kun til en database, der allerede er bygget: opdaterer én procedure, så den sender InvoiceId med.
USE DOSConsult;
GO
ALTER PROCEDURE app.usp_TimeRegistration_GetByAssignment
    @AssignmentId INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT TimeRegistrationId, AssignmentId, CalendarEventId, InvoiceId,
           RegistrationDate, ServiceType, DurationHours, Description
    FROM dbo.TimeRegistration
    WHERE AssignmentId = @AssignmentId
    ORDER BY RegistrationDate DESC, TimeRegistrationId DESC;
END;
GO
