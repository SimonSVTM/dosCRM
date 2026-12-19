using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using Microsoft.Data.SqlClient;
using dosCRM.Core.Interfaces;
using dosCRM.Core.Models;

namespace dosCRM.Core.Repositories
{
    // Adgang til fakturagrundlag i databasen (UC-C2 og UC-C3)
    public class InvoiceRepository : IInvoiceRepository
    {
        private readonly string _connectionString;

        public InvoiceRepository(string connectionString) => _connectionString = connectionString;

        // Alle fakturagrundlag, nyeste først (UC-C3)
        public List<InvoiceOverview> GetAll()
        {
            var result = new List<InvoiceOverview>();

            try
            {
                using var connection = new SqlConnection(_connectionString);
                using var command = new SqlCommand("app.usp_Invoice_GetAll", connection)
                {
                    CommandType = CommandType.StoredProcedure
                };

                connection.Open();
                using var reader = command.ExecuteReader();
                while (reader.Read())
                {
                    result.Add(new InvoiceOverview
                    {
                        InvoiceId = reader.GetInt32(0),
                        AssignmentId = reader.GetInt32(1),
                        CustomerName = reader.GetString(2),
                        AssignmentTitle = reader.GetString(3),
                        CreatedDate = DateOnly.FromDateTime(reader.GetDateTime(4)),
                        PeriodFrom = DateOnly.FromDateTime(reader.GetDateTime(5)),
                        PeriodTo = DateOnly.FromDateTime(reader.GetDateTime(6)),
                        ConsultingHours = reader.GetDecimal(7),
                        TransportHours = reader.GetDecimal(8),
                        HourlyRate = reader.GetDecimal(9),
                        TransportHourlyRate = reader.IsDBNull(10) ? null : reader.GetDecimal(10),
                        Amount = reader.GetDecimal(11)
                    });
                }
            }
            catch (SqlException ex)
            {
                Debug.WriteLine($"[LOG] SQL-fejl {ex.Number}: {ex.Message}");
                throw new InvalidOperationException("Der opstod en fejl ved hentning af fakturagrundlag. Prøv igen senere.", ex);
            }

            return result;
        }

        // Opretter fakturagrundlaget og returnerer det nye id (UC-C2)
        public int Create(int assignmentId, DateOnly periodFrom, DateOnly periodTo, UninvoicedSummary summary)
        {
            try
            {
                using var connection = new SqlConnection(_connectionString);
                using var command = new SqlCommand("app.usp_Invoice_Create", connection)
                {
                    CommandType = CommandType.StoredProcedure
                };

                command.Parameters.Add("@AssignmentId", SqlDbType.Int).Value = assignmentId;
                command.Parameters.Add("@PeriodFrom", SqlDbType.Date).Value = periodFrom.ToDateTime(TimeOnly.MinValue);
                command.Parameters.Add("@PeriodTo", SqlDbType.Date).Value = periodTo.ToDateTime(TimeOnly.MinValue);

                // De tal, konsulenten så. Databasen tjekker, at de stadig passer.
                command.Parameters.Add("@ExpectedCount", SqlDbType.Int).Value = summary.Count;
                command.Parameters.Add("@ExpectedConsultingHours", SqlDbType.Decimal).Value = summary.ConsultingHours;
                command.Parameters.Add("@ExpectedTransportHours", SqlDbType.Decimal).Value = summary.TransportHours;

                // Databasen sender det nye id tilbage i denne parameter
                var outputId = new SqlParameter("@InvoiceId", SqlDbType.Int)
                {
                    Direction = ParameterDirection.Output
                };
                command.Parameters.Add(outputId);

                connection.Open();
                command.ExecuteNonQuery();

                return (int)outputId.Value;
            }
            catch (SqlException ex)
            {
                Debug.WriteLine($"[LOG] SQL-fejl {ex.Number}: {ex.Message}");

                // Fejl 50022-50025 er vores egne danske beskeder fra proceduren. Dem viser vi til konsulenten.
                if (ex.Number >= 50022 && ex.Number <= 50025)
                    throw new InvalidOperationException(ex.Message, ex);

                throw new InvalidOperationException("Fakturagrundlaget kunne ikke oprettes. Prøv igen senere.", ex);
            }
        }
    }
}