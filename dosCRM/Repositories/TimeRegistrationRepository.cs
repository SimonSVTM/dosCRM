using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using Microsoft.Data.SqlClient;
using dosCRM.Core.Interfaces;
using dosCRM.Core.Models;

namespace dosCRM.Core.Repositories
{
    public class TimeRegistrationRepository : ITimeRegistrationRepository
    {
        private readonly string _connectionString;

        public TimeRegistrationRepository(string connectionString) => _connectionString = connectionString;

        public List<TimeRegistration> GetByAssignment(int assignmentId)
        {
            var result = new List<TimeRegistration>();

            try
            {
                using var connection = new SqlConnection(_connectionString);
                using var command = new SqlCommand("app.usp_TimeRegistration_GetByAssignment", connection)
                {
                    CommandType = CommandType.StoredProcedure
                };

                command.Parameters.Add("@AssignmentId", SqlDbType.Int).Value = assignmentId;

                connection.Open();
                using var reader = command.ExecuteReader();
                while (reader.Read())
                {
                    result.Add(new TimeRegistration
                    {
                        TimeRegistrationId = reader.GetInt32(0),
                        AssignmentId = reader.GetInt32(1),
                        CalendarEventId = reader.IsDBNull(2) ? null : reader.GetInt32(2),
                        InvoiceId = reader.IsDBNull(3) ? null : reader.GetInt32(3),
                        WorkDate = DateOnly.FromDateTime(reader.GetDateTime(4)),
                        ServiceType = Enum.Parse<ServiceType>(reader.GetString(5)),
                        DurationHours = reader.GetDecimal(6),
                        Description = reader.IsDBNull(7) ? null : reader.GetString(7)
                    });
                }
            }
            catch (SqlException ex)
            {
                Debug.WriteLine($"[LOG] SQL-fejl {ex.Number}: {ex.Message}");
                throw new InvalidOperationException("Der opstod en fejl ved hentning af tidsregistreringer. Prøv igen senere.", ex);
            }

            return result;
        }

        public void Add(TimeRegistration registration)
        {
            try
            {
                using var connection = new SqlConnection(_connectionString);
                using var command = new SqlCommand("app.usp_TimeRegistration_Create", connection)
                {
                    CommandType = CommandType.StoredProcedure
                };

                command.Parameters.Add("@AssignmentId", SqlDbType.Int).Value = registration.AssignmentId;
                command.Parameters.Add("@CalendarEventId", SqlDbType.Int).Value = (object?)registration.CalendarEventId ?? DBNull.Value;
                command.Parameters.Add("@RegistrationDate", SqlDbType.Date).Value = registration.WorkDate.ToDateTime(TimeOnly.MinValue);
                command.Parameters.Add("@ServiceType", SqlDbType.NVarChar, 20).Value = registration.ServiceType.ToString();
                AddDuration(command, registration.DurationHours);
                command.Parameters.Add("@Description", SqlDbType.NVarChar, 500).Value = (object?)registration.Description ?? DBNull.Value;

                var outputId = new SqlParameter("@TimeRegistrationId", SqlDbType.Int)
                {
                    Direction = ParameterDirection.Output
                };
                command.Parameters.Add(outputId);

                connection.Open();
                command.ExecuteNonQuery();

                registration.TimeRegistrationId = (int)outputId.Value;
            }
            catch (SqlException ex)
            {
                Debug.WriteLine($"[LOG] SQL-fejl {ex.Number}: {ex.Message}");
                throw new InvalidOperationException(
                    UserMessage(ex, "Der opstod en fejl ved gemning af tidsregistreringen. Prøv igen senere."), ex);
            }
        }

        public void Update(TimeRegistration registration)
        {
            try
            {
                using var connection = new SqlConnection(_connectionString);
                using var command = new SqlCommand("app.usp_TimeRegistration_Update", connection)
                {
                    CommandType = CommandType.StoredProcedure
                };

                command.Parameters.Add("@TimeRegistrationId", SqlDbType.Int).Value = registration.TimeRegistrationId;
                command.Parameters.Add("@RegistrationDate", SqlDbType.Date).Value = registration.WorkDate.ToDateTime(TimeOnly.MinValue);
                command.Parameters.Add("@ServiceType", SqlDbType.NVarChar, 20).Value = registration.ServiceType.ToString();
                AddDuration(command, registration.DurationHours);
                command.Parameters.Add("@Description", SqlDbType.NVarChar, 500).Value = (object?)registration.Description ?? DBNull.Value;

                connection.Open();
                command.ExecuteNonQuery();
            }
            catch (SqlException ex)
            {
                Debug.WriteLine($"[LOG] SQL-fejl {ex.Number}: {ex.Message}");
                throw new InvalidOperationException(
                    UserMessage(ex, "Der opstod en fejl ved opdatering af tidsregistreringen. Prøv igen senere."), ex);
            }
        }

        public void Delete(int timeRegistrationId)
        {
            try
            {
                using var connection = new SqlConnection(_connectionString);
                using var command = new SqlCommand("app.usp_TimeRegistration_Delete", connection)
                {
                    CommandType = CommandType.StoredProcedure
                };

                command.Parameters.Add("@TimeRegistrationId", SqlDbType.Int).Value = timeRegistrationId;

                connection.Open();
                command.ExecuteNonQuery();
            }
            catch (SqlException ex)
            {
                Debug.WriteLine($"[LOG] SQL-fejl {ex.Number}: {ex.Message}");
                throw new InvalidOperationException(
                    UserMessage(ex, "Der opstod en fejl ved sletning af tidsregistreringen. Prøv igen senere."), ex);
            }
        }


        
        // Registreringer på opgaven i perioden, som endnu ikke er faktureret (UC-C2)
        public List<TimeRegistration> GetUninvoiced(int assignmentId, DateOnly fromDate, DateOnly toDate)
        {
            var result = new List<TimeRegistration>();

            try
            {
                using var connection = new SqlConnection(_connectionString);
                using var command = new SqlCommand("app.usp_TimeRegistration_GetUninvoiced", connection)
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
                    result.Add(new TimeRegistration
                    {
                        TimeRegistrationId = reader.GetInt32(0),
                        AssignmentId = reader.GetInt32(1),
                        CalendarEventId = reader.IsDBNull(2) ? null : reader.GetInt32(2),
                        InvoiceId = reader.IsDBNull(3) ? null : reader.GetInt32(3),
                        WorkDate = DateOnly.FromDateTime(reader.GetDateTime(4)),
                        ServiceType = Enum.Parse<ServiceType>(reader.GetString(5)),
                        DurationHours = reader.GetDecimal(6),
                        Description = reader.IsDBNull(7) ? null : reader.GetString(7)
                    });
                }
            }
            catch (SqlException ex)
            {
                Debug.WriteLine($"[LOG] SQL-fejl {ex.Number}: {ex.Message}");
                throw new InvalidOperationException("Der opstod en fejl ved hentning af ufakturerede registreringer. Prøv igen senere.", ex);
            }

            return result;
        }

        // Registreringerne i ét fakturagrundlag (UC-C3)
        public List<TimeRegistration> GetByInvoice(int invoiceId)
        {
            var result = new List<TimeRegistration>();

            try
            {
                using var connection = new SqlConnection(_connectionString);
                using var command = new SqlCommand("app.usp_TimeRegistration_GetByInvoice", connection)
                {
                    CommandType = CommandType.StoredProcedure
                };

                command.Parameters.Add("@InvoiceId", SqlDbType.Int).Value = invoiceId;

                connection.Open();
                using var reader = command.ExecuteReader();
                while (reader.Read())
                {
                    result.Add(new TimeRegistration
                    {
                        TimeRegistrationId = reader.GetInt32(0),
                        AssignmentId = reader.GetInt32(1),
                        CalendarEventId = reader.IsDBNull(2) ? null : reader.GetInt32(2),
                        InvoiceId = reader.IsDBNull(3) ? null : reader.GetInt32(3),
                        WorkDate = DateOnly.FromDateTime(reader.GetDateTime(4)),
                        ServiceType = Enum.Parse<ServiceType>(reader.GetString(5)),
                        DurationHours = reader.GetDecimal(6),
                        Description = reader.IsDBNull(7) ? null : reader.GetString(7)
                    });
                }
            }
            catch (SqlException ex)
            {
                Debug.WriteLine($"[LOG] SQL-fejl {ex.Number}: {ex.Message}");
                throw new InvalidOperationException("Der opstod en fejl ved hentning af fakturagrundlagets registreringer. Prøv igen senere.", ex);
            }

            return result;
        }

        // Antal registreringer på opgaven i perioden, der allerede er faktureret (UC-C2)
        public int CountInvoiced(int assignmentId, DateOnly fromDate, DateOnly toDate)
        {
            try
            {
                using var connection = new SqlConnection(_connectionString);
                using var command = new SqlCommand("app.usp_TimeRegistration_CountInvoiced", connection)
                {
                    CommandType = CommandType.StoredProcedure
                };

                command.Parameters.Add("@AssignmentId", SqlDbType.Int).Value = assignmentId;
                command.Parameters.Add("@FromDate", SqlDbType.Date).Value = fromDate.ToDateTime(TimeOnly.MinValue);
                command.Parameters.Add("@ToDate", SqlDbType.Date).Value = toDate.ToDateTime(TimeOnly.MinValue);

                connection.Open();

                // Proceduren returnerer ét tal (COUNT), derfor ExecuteScalar
                return (int)command.ExecuteScalar();
            }
            catch (SqlException ex)
            {
                Debug.WriteLine($"[LOG] SQL-fejl {ex.Number}: {ex.Message}");
                throw new InvalidOperationException("Der opstod en fejl ved optælling af fakturerede registreringer. Prøv igen senere.", ex);
            }
        }

        // Varigheden gemmes som DECIMAL(5,2), så parameteren får samme præcision og antal decimaler
        private static void AddDuration(SqlCommand command, decimal durationHours)
        {
            command.Parameters.Add(new SqlParameter("@DurationHours", SqlDbType.Decimal)
            {
                Precision = 5,
                Scale = 2,
                Value = durationHours
            });
        }

        // Fejl 50008 og 50014-50019 er vores egne, danske beskeder fra procedurerne og kan vises til brugeren.
        private static string UserMessage(SqlException ex, string fallback) =>
            ex.Number is 50008 or (>= 50014 and <= 50019) ? ex.Message : fallback;
    }
}