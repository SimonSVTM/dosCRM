using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using Microsoft.Data.SqlClient;
using dosCRM.Core.Interfaces;
using dosCRM.Core.Models;

namespace dosCRM.Core.Repositories
{
    // Adgang til Overblik i databasen (UC-C4). Én metode pr. gruppe på skærmen. Ændrer ingen data.
    public class OverviewRepository : IOverviewRepository
    {
        private readonly string _connectionString;

        public OverviewRepository(string connectionString) => _connectionString = connectionString;

        // Afholdte kalenderbegivenheder uden registreret tid
        public List<EventWithoutTimeItem> GetEventsWithoutTime()
        {
            var result = new List<EventWithoutTimeItem>();

            try
            {
                using var connection = new SqlConnection(_connectionString);
                using var command = new SqlCommand("app.usp_Overview_EventsWithoutTime", connection)
                {
                    CommandType = CommandType.StoredProcedure
                };

                connection.Open();
                using var reader = command.ExecuteReader();
                while (reader.Read())
                {
                    result.Add(new EventWithoutTimeItem
                    {
                        CalendarEventId = reader.GetInt32(0),
                        AssignmentId = reader.GetInt32(1),
                        CustomerName = reader.GetString(2),
                        AssignmentTitle = reader.GetString(3),
                        EventDate = DateOnly.FromDateTime(reader.GetDateTime(4)),
                        StartTime = TimeOnly.FromTimeSpan(reader.GetTimeSpan(5)),
                        EndTime = TimeOnly.FromTimeSpan(reader.GetTimeSpan(6))
                    });
                }
            }
            catch (SqlException ex)
            {
                Debug.WriteLine($"[LOG] SQL-fejl {ex.Number}: {ex.Message}");
                throw new InvalidOperationException("Overblikket kunne ikke hentes. Prøv igen senere.", ex);
            }

            return result;
        }

        // Aftaler, der udløber inden for days dage
        public List<ExpiringAgreementItem> GetExpiringAgreements(int days)
        {
            var result = new List<ExpiringAgreementItem>();

            try
            {
                using var connection = new SqlConnection(_connectionString);
                using var command = new SqlCommand("app.usp_Overview_ExpiringAgreements", connection)
                {
                    CommandType = CommandType.StoredProcedure
                };

                command.Parameters.Add("@Days", SqlDbType.Int).Value = days;

                connection.Open();
                using var reader = command.ExecuteReader();
                while (reader.Read())
                {
                    result.Add(new ExpiringAgreementItem
                    {
                        AgreementId = reader.GetInt32(0),
                        AssignmentId = reader.GetInt32(1),
                        CustomerName = reader.GetString(2),
                        AssignmentTitle = reader.GetString(3),
                        ValidTo = DateOnly.FromDateTime(reader.GetDateTime(4))
                    });
                }
            }
            catch (SqlException ex)
            {
                Debug.WriteLine($"[LOG] SQL-fejl {ex.Number}: {ex.Message}");
                throw new InvalidOperationException("Overblikket kunne ikke hentes. Prøv igen senere.", ex);
            }

            return result;
        }

        // Opgaver uden aftale
        public List<AssignmentWithoutAgreementItem> GetAssignmentsWithoutAgreement()
        {
            var result = new List<AssignmentWithoutAgreementItem>();

            try
            {
                using var connection = new SqlConnection(_connectionString);
                using var command = new SqlCommand("app.usp_Overview_AssignmentsWithoutAgreement", connection)
                {
                    CommandType = CommandType.StoredProcedure
                };

                connection.Open();
                using var reader = command.ExecuteReader();
                while (reader.Read())
                {
                    result.Add(new AssignmentWithoutAgreementItem
                    {
                        AssignmentId = reader.GetInt32(0),
                        CustomerName = reader.GetString(1),
                        AssignmentTitle = reader.GetString(2)
                    });
                }
            }
            catch (SqlException ex)
            {
                Debug.WriteLine($"[LOG] SQL-fejl {ex.Number}: {ex.Message}");
                throw new InvalidOperationException("Overblikket kunne ikke hentes. Prøv igen senere.", ex);
            }

            return result;
        }

        // Ufaktureret tid pr. opgave
        public List<UninvoicedHoursItem> GetUninvoicedHours()
        {
            var result = new List<UninvoicedHoursItem>();

            try
            {
                using var connection = new SqlConnection(_connectionString);
                using var command = new SqlCommand("app.usp_Overview_UninvoicedHours", connection)
                {
                    CommandType = CommandType.StoredProcedure
                };

                connection.Open();
                using var reader = command.ExecuteReader();
                while (reader.Read())
                {
                    result.Add(new UninvoicedHoursItem
                    {
                        AssignmentId = reader.GetInt32(0),
                        CustomerName = reader.GetString(1),
                        AssignmentTitle = reader.GetString(2),
                        ConsultingHours = reader.GetDecimal(3),
                        TransportHours = reader.GetDecimal(4)
                    });
                }
            }
            catch (SqlException ex)
            {
                Debug.WriteLine($"[LOG] SQL-fejl {ex.Number}: {ex.Message}");
                throw new InvalidOperationException("Overblikket kunne ikke hentes. Prøv igen senere.", ex);
            }

            return result;
        }

        // Kunder med kontaktpersoner, hvis sidste aftale sluttede for mere end years år siden (GDPR)
        public List<PersonalDataItem> GetPersonalData(int years)
        {
            var result = new List<PersonalDataItem>();

            try
            {
                using var connection = new SqlConnection(_connectionString);
                using var command = new SqlCommand("app.usp_Overview_PersonalData", connection)
                {
                    CommandType = CommandType.StoredProcedure
                };

                command.Parameters.Add("@Years", SqlDbType.Int).Value = years;

                connection.Open();
                using var reader = command.ExecuteReader();
                while (reader.Read())
                {
                    result.Add(new PersonalDataItem
                    {
                        CustomerId = reader.GetInt32(0),
                        CustomerName = reader.GetString(1),
                        LastAgreementEnd = DateOnly.FromDateTime(reader.GetDateTime(2)),
                        ContactPersonCount = reader.GetInt32(3)
                    });
                }
            }
            catch (SqlException ex)
            {
                Debug.WriteLine($"[LOG] SQL-fejl {ex.Number}: {ex.Message}");
                throw new InvalidOperationException("Overblikket kunne ikke hentes. Prøv igen senere.", ex);
            }

            return result;
        }
    }
}