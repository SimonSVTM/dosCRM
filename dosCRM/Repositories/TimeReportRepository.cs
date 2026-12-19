using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using Microsoft.Data.SqlClient;
using dosCRM.Core.Interfaces;
using dosCRM.Core.Models;

namespace dosCRM.Core.Repositories
{
    // Adgang til timerrapporten i databasen (UC-C1)
    public class TimeReportRepository : ITimeReportRepository
    {
        private readonly string _connectionString;

        public TimeReportRepository(string connectionString) => _connectionString = connectionString;

        // Alle registreringer på opgaven i perioden, også de fakturerede, sorteret efter dato
        public List<TimeReportLine> GetReport(int assignmentId, DateOnly fromDate, DateOnly toDate)
        {
            var result = new List<TimeReportLine>();

            try
            {
                using var connection = new SqlConnection(_connectionString);
                using var command = new SqlCommand("app.usp_TimeReport_Get", connection)
                {
                    CommandType = CommandType.StoredProcedure
                };

                command.Parameters.Add("@AssignmentId", SqlDbType.Int).Value = assignmentId;
                command.Parameters.Add("@FromDate", SqlDbType.Date).Value = fromDate.ToDateTime(TimeOnly.MinValue);
                command.Parameters.Add("@ToDate", SqlDbType.Date).Value = toDate.ToDateTime(TimeOnly.MinValue);

                connection.Open();
                using var reader = command.ExecuteReader();
                while (reader.Read())
                {
                    result.Add(new TimeReportLine
                    {
                        CustomerName = reader.GetString(0),
                        AssignmentId = reader.GetInt32(1),
                        AssignmentTitle = reader.GetString(2),
                        TimeRegistrationId = reader.GetInt32(3),
                        RegistrationDate = DateOnly.FromDateTime(reader.GetDateTime(4)),
                        ServiceType = reader.GetString(5),
                        DurationHours = reader.GetDecimal(6),
                        Description = reader.IsDBNull(7) ? null : reader.GetString(7),
                        InvoiceId = reader.IsDBNull(8) ? null : reader.GetInt32(8)
                    });
                }
            }
            catch (SqlException ex)
            {
                Debug.WriteLine($"[LOG] SQL-fejl {ex.Number}: {ex.Message}");
                throw new InvalidOperationException("Rapporten kunne ikke hentes. Prøv igen senere.", ex);
            }

            return result;
        }
    }
}