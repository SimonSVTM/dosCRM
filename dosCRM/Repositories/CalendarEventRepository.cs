using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using Microsoft.Data.SqlClient;
using dosCRM.Core.Interfaces;
using dosCRM.Core.Models;

namespace dosCRM.Core.Repositories
{
    public class CalendarEventRepository : ICalendarEventRepository
    {
        private readonly string _connectionString;

        public CalendarEventRepository(string connectionString) => _connectionString = connectionString;

        public List<CalendarEventOverview> GetByPeriod(DateOnly fromDate, DateOnly toDate)
        {
            var result = new List<CalendarEventOverview>();

            try
            {
                using var connection = new SqlConnection(_connectionString);
                using var command = new SqlCommand("app.usp_CalendarEvent_GetByPeriod", connection)
                {
                    CommandType = CommandType.StoredProcedure
                };

                command.Parameters.Add("@FromDate", SqlDbType.Date).Value = fromDate.ToDateTime(TimeOnly.MinValue);
                command.Parameters.Add("@ToDate", SqlDbType.Date).Value = toDate.ToDateTime(TimeOnly.MinValue);

                connection.Open();
                using var reader = command.ExecuteReader();
                while (reader.Read())
                {
                    result.Add(ReadOverview(reader));
                }
            }
            catch (SqlException ex)
            {
                Debug.WriteLine($"[LOG] SQL-fejl {ex.Number}: {ex.Message}");
                throw new InvalidOperationException("Der opstod en fejl ved hentning af kalenderen. Prøv igen senere.", ex);
            }

            return result;
        }

        public CalendarEventOverview? GetById(int calendarEventId)
        {
            try
            {
                using var connection = new SqlConnection(_connectionString);
                using var command = new SqlCommand("app.usp_CalendarEvent_GetById", connection)
                {
                    CommandType = CommandType.StoredProcedure
                };

                command.Parameters.Add("@CalendarEventId", SqlDbType.Int).Value = calendarEventId;

                connection.Open();
                using var reader = command.ExecuteReader();

                // Ingen række betyder, at begivenheden ikke findes (fx slettet i mellemtiden)
                return reader.Read() ? ReadOverview(reader) : null;
            }
            catch (SqlException ex)
            {
                Debug.WriteLine($"[LOG] SQL-fejl {ex.Number}: {ex.Message}");
                throw new InvalidOperationException("Der opstod en fejl ved hentning af kalenderbegivenheden. Prøv igen senere.", ex);
            }
        }

        public void Add(CalendarEvent calendarEvent)
        {
            try
            {
                using var connection = new SqlConnection(_connectionString);
                using var command = new SqlCommand("app.usp_CalendarEvent_Create", connection)
                {
                    CommandType = CommandType.StoredProcedure
                };

                command.Parameters.Add("@AssignmentId", SqlDbType.Int).Value = calendarEvent.AssignmentId;
                command.Parameters.Add("@EventDate", SqlDbType.Date).Value = calendarEvent.EventDate.ToDateTime(TimeOnly.MinValue);
                command.Parameters.Add("@StartTime", SqlDbType.Time).Value = calendarEvent.StartTime.ToTimeSpan();
                command.Parameters.Add("@EndTime", SqlDbType.Time).Value = calendarEvent.EndTime.ToTimeSpan();
                command.Parameters.Add("@Description", SqlDbType.NVarChar, 500).Value = (object?)calendarEvent.Description ?? DBNull.Value;

                var outputId = new SqlParameter("@CalendarEventId", SqlDbType.Int)
                {
                    Direction = ParameterDirection.Output
                };
                command.Parameters.Add(outputId);

                connection.Open();
                command.ExecuteNonQuery();

                calendarEvent.CalendarEventId = (int)outputId.Value;
            }
            catch (SqlException ex)
            {
                Debug.WriteLine($"[LOG] SQL-fejl {ex.Number}: {ex.Message}");
                throw new InvalidOperationException(
                    UserMessage(ex, "Der opstod en fejl ved gemning af kalenderbegivenheden. Prøv igen senere."), ex);
            }
        }

        public void Update(CalendarEvent calendarEvent)
        {
            try
            {
                using var connection = new SqlConnection(_connectionString);
                using var command = new SqlCommand("app.usp_CalendarEvent_Update", connection)
                {
                    CommandType = CommandType.StoredProcedure
                };

                command.Parameters.Add("@CalendarEventId", SqlDbType.Int).Value = calendarEvent.CalendarEventId;
                command.Parameters.Add("@EventDate", SqlDbType.Date).Value = calendarEvent.EventDate.ToDateTime(TimeOnly.MinValue);
                command.Parameters.Add("@StartTime", SqlDbType.Time).Value = calendarEvent.StartTime.ToTimeSpan();
                command.Parameters.Add("@EndTime", SqlDbType.Time).Value = calendarEvent.EndTime.ToTimeSpan();
                command.Parameters.Add("@Description", SqlDbType.NVarChar, 500).Value = (object?)calendarEvent.Description ?? DBNull.Value;

                connection.Open();
                command.ExecuteNonQuery();
            }
            catch (SqlException ex)
            {
                Debug.WriteLine($"[LOG] SQL-fejl {ex.Number}: {ex.Message}");
                throw new InvalidOperationException(
                    UserMessage(ex, "Der opstod en fejl ved opdatering af kalenderbegivenheden. Prøv igen senere."), ex);
            }
        }

        public void Delete(int calendarEventId)
        {
            try
            {
                using var connection = new SqlConnection(_connectionString);
                using var command = new SqlCommand("app.usp_CalendarEvent_Delete", connection)
                {
                    CommandType = CommandType.StoredProcedure
                };

                command.Parameters.Add("@CalendarEventId", SqlDbType.Int).Value = calendarEventId;

                connection.Open();
                command.ExecuteNonQuery();
            }
            catch (SqlException ex)
            {
                Debug.WriteLine($"[LOG] SQL-fejl {ex.Number}: {ex.Message}");
                throw new InvalidOperationException(
                    UserMessage(ex, "Der opstod en fejl ved sletning af kalenderbegivenheden. Prøv igen senere."), ex);
            }
        }

        // Kolonnerne står i samme rækkefølge i usp_CalendarEvent_GetByPeriod og usp_CalendarEvent_GetById
        private static CalendarEventOverview ReadOverview(SqlDataReader reader) => new CalendarEventOverview
        {
            CalendarEventId = reader.GetInt32(0),
            AssignmentId = reader.GetInt32(1),
            CustomerName = reader.GetString(2),
            Title = reader.GetString(3),
            EventDate = DateOnly.FromDateTime(reader.GetDateTime(4)),
            StartTime = TimeOnly.FromTimeSpan(reader.GetTimeSpan(5)),
            EndTime = TimeOnly.FromTimeSpan(reader.GetTimeSpan(6)),
            Description = reader.IsDBNull(7) ? null : reader.GetString(7),
            RegistrationCount = reader.GetInt32(8)
        };

        // Fejl 50008 og 50013-50015 er vores egne, danske beskeder fra procedurerne og kan vises til brugeren.
        private static string UserMessage(SqlException ex, string fallback) =>
            ex.Number is 50008 or (>= 50013 and <= 50015) ? ex.Message : fallback;
    }
}