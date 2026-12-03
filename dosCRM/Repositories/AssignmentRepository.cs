using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
using dosCRM.Core.Interfaces;
using dosCRM.Core.Models;

namespace dosCRM.Core.Repositories
{
    public class AssignmentRepository : IAssignmentRepository
    {
        private readonly string _connectionString;

        public AssignmentRepository(string connectionString) => _connectionString = connectionString;

        public List<Assignment> GetByCustomer(int customerId)
        {
            var result = new List<Assignment>();

            try
            {
                using var connection = new SqlConnection(_connectionString);
                using var command = new SqlCommand("app.usp_Assignment_GetByCustomer", connection)
                {
                    CommandType = CommandType.StoredProcedure
                };
                command.Parameters.Add("@CustomerId", SqlDbType.Int).Value = customerId;

                connection.Open();
                using var reader = command.ExecuteReader();
                while (reader.Read())
                {
                    result.Add(new Assignment
                    {
                        AssignmentId = reader.GetInt32(0),
                        CustomerId = reader.GetInt32(1),
                        Title = reader.GetString(2),
                        Description = reader.IsDBNull(3) ? null : reader.GetString(3),
                        IsActive = reader.GetBoolean(4)
                    });
                }
            }
            catch (SqlException ex)
            {
                Console.Error.WriteLine($"[LOG] SQL-fejl {ex.Number}: {ex.Message}");
                throw new InvalidOperationException("Der opstod en fejl ved hentning af opgaver.", ex);
            }

            return result;
        }

        public void Add(Assignment assignment, Agreement agreement)
        {
            try
            {
                using var connection = new SqlConnection(_connectionString);
                using var command = new SqlCommand("app.usp_Assignment_Create", connection)
                {
                    CommandType = CommandType.StoredProcedure
                };

                command.Parameters.Add("@CustomerId", SqlDbType.Int).Value = assignment.CustomerId;
                command.Parameters.Add("@Title", SqlDbType.NVarChar, 120).Value = assignment.Title;
                command.Parameters.Add("@Description", SqlDbType.NVarChar, 1000).Value = (object?)assignment.Description ?? DBNull.Value;

                command.Parameters.Add("@ValidFrom", SqlDbType.Date).Value = agreement.ValidFrom.ToDateTime(TimeOnly.MinValue);
                command.Parameters.Add("@ValidTo", SqlDbType.Date).Value =
                    agreement.ValidTo.HasValue ? agreement.ValidTo.Value.ToDateTime(TimeOnly.MinValue) : DBNull.Value;

                var hourlyRate = command.Parameters.Add("@HourlyRate", SqlDbType.Decimal);
                hourlyRate.Precision = 18;
                hourlyRate.Scale = 2;
                hourlyRate.Value = agreement.HourlyRate;

                command.Parameters.Add("@TransportBillable", SqlDbType.Bit).Value = agreement.TransportBillable;

                var transportRate = command.Parameters.Add("@TransportHourlyRate", SqlDbType.Decimal);
                transportRate.Precision = 18;
                transportRate.Scale = 2;
                transportRate.Value = (object?)agreement.TransportHourlyRate ?? DBNull.Value;

                command.Parameters.Add("@ReportingFrequency", SqlDbType.NVarChar, 20).Value = agreement.ReportingFrequency;
                command.Parameters.Add("@AgreementDocumentPath", SqlDbType.NVarChar, 500).Value = (object?)agreement.AgreementDocumentPath ?? DBNull.Value;

                var outputId = new SqlParameter("@AssignmentId", SqlDbType.Int)
                {
                    Direction = ParameterDirection.Output
                };
                command.Parameters.Add(outputId);

                connection.Open();
                command.ExecuteNonQuery();

                assignment.AssignmentId = (int)outputId.Value;
                agreement.AssignmentId = assignment.AssignmentId;
            }
            catch (SqlException ex)
            {
                Console.Error.WriteLine($"[LOG] SQL-fejl {ex.Number}: {ex.Message}");
                throw new InvalidOperationException("Der opstod en fejl ved oprettelse af opgave og aftale.", ex);
            }
        }
    }
}