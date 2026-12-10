using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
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
                    var assignment = new Assignment
                    {
                        AssignmentId = reader.GetInt32(0),
                        CustomerId = reader.GetInt32(1),
                        Title = reader.GetString(2),
                        Description = reader.IsDBNull(3) ? null : reader.GetString(3),
                        IsActive = reader.GetBoolean(4)
                    };

                    // Aftalen er med, hvis opgaven har en (LEFT JOIN giver NULL ellers)
                    if (!reader.IsDBNull(5))
                    {
                        assignment.Agreement = new Agreement
                        {
                            AssignmentId = assignment.AssignmentId,
                            ValidFrom = DateOnly.FromDateTime(reader.GetDateTime(5)),
                            ValidTo = reader.IsDBNull(6) ? null : DateOnly.FromDateTime(reader.GetDateTime(6)),
                            HourlyRate = reader.GetDecimal(7),
                            TransportBillable = reader.GetBoolean(8),
                            TransportHourlyRate = reader.IsDBNull(9) ? null : reader.GetDecimal(9),
                            ReportingFrequency = reader.GetString(10),
                            AgreementDocumentPath = reader.IsDBNull(11) ? null : reader.GetString(11)
                        };
                    }

                    result.Add(assignment);
                }
            }
            catch (SqlException ex)
            {
                Debug.WriteLine($"[LOG] SQL-fejl {ex.Number}: {ex.Message}");
                throw new InvalidOperationException("Der opstod en fejl ved hentning af opgaver.", ex);
            }

            return result;
        }

        public List<AssignmentOverview> GetOverview()
        {
            var result = new List<AssignmentOverview>();

            try
            {
                using var connection = new SqlConnection(_connectionString);
                using var command = new SqlCommand("app.usp_Assignment_GetAll", connection)
                {
                    CommandType = CommandType.StoredProcedure
                };

                connection.Open();
                using var reader = command.ExecuteReader();
                while (reader.Read())
                {
                    result.Add(new AssignmentOverview
                    {
                        AssignmentId = reader.GetInt32(0),
                        CustomerId = reader.GetInt32(1),
                        CustomerName = reader.GetString(2),
                        Title = reader.GetString(3),
                        IsActive = reader.GetBoolean(4),
                        ValidFrom = DateOnly.FromDateTime(reader.GetDateTime(5)),
                        ValidTo = reader.IsDBNull(6) ? null : DateOnly.FromDateTime(reader.GetDateTime(6)),
                        HourlyRate = reader.GetDecimal(7),
                        TransportBillable = reader.GetBoolean(8),
                        TransportHourlyRate = reader.IsDBNull(9) ? null : reader.GetDecimal(9),
                        ReportingFrequency = reader.GetString(10)
                    });
                }
            }
            catch (SqlException ex)
            {
                Debug.WriteLine($"[LOG] SQL-fejl {ex.Number}: {ex.Message}");
                throw new InvalidOperationException("Der opstod en fejl ved hentning af aftaler.", ex);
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

                AddAgreementParameters(command, agreement);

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
                Debug.WriteLine($"[LOG] SQL-fejl {ex.Number}: {ex.Message}");
                throw new InvalidOperationException(
                    UserMessage(ex, "Der opstod en fejl ved oprettelse af opgave og aftale."), ex);
            }
        }

        // Retter aftalen. Databasen afgør, hvad der må ændres: før startdatoen alt,
        // fra startdatoen kun slutdato og filsti.
        public void UpdateAgreement(Agreement agreement)
        {
            try
            {
                using var connection = new SqlConnection(_connectionString);
                using var command = new SqlCommand("app.usp_Agreement_Update", connection)
                {
                    CommandType = CommandType.StoredProcedure
                };

                command.Parameters.Add("@AssignmentId", SqlDbType.Int).Value = agreement.AssignmentId;

                AddAgreementParameters(command, agreement);

                connection.Open();
                command.ExecuteNonQuery();
            }
            catch (SqlException ex)
            {
                Debug.WriteLine($"[LOG] SQL-fejl {ex.Number}: {ex.Message}");
                throw new InvalidOperationException(
                    UserMessage(ex, "Der opstod en fejl ved rettelse af aftalen."), ex);
            }
        }

        public void Delete(int assignmentId)
        {
            try
            {
                using var connection = new SqlConnection(_connectionString);
                using var command = new SqlCommand("app.usp_Assignment_Delete", connection)
                {
                    CommandType = CommandType.StoredProcedure
                };

                command.Parameters.Add("@AssignmentId", SqlDbType.Int).Value = assignmentId;

                connection.Open();
                command.ExecuteNonQuery();
            }
            catch (SqlException ex)
            {
                Debug.WriteLine($"[LOG] SQL-fejl {ex.Number}: {ex.Message}");
                throw new InvalidOperationException(
                    UserMessage(ex, "Der opstod en fejl ved sletning af opgaven."), ex);
            }
        }

        // Aftalens felter er de samme ved oprettelse og rettelse
        private static void AddAgreementParameters(SqlCommand command, Agreement agreement)
        {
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
            command.Parameters.Add("@AgreementDocumentPath", SqlDbType.NVarChar, 500).Value =
                (object?)agreement.AgreementDocumentPath ?? DBNull.Value;
        }

        // Fejl 50004, 50008, 50011, 50012 og 50021 er vores egne, danske beskeder fra procedurerne
        // og kan vises til brugeren.
        private static string UserMessage(SqlException ex, string fallback) =>
            ex.Number is 50004 or 50008 or 50011 or 50012 or 50021 ? ex.Message : fallback;
    }
}