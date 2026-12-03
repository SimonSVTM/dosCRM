using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using Microsoft.Data.SqlClient;
using dosCRM.Core.Interfaces;
using dosCRM.Core.Models;

namespace dosCRM.Core.Repositories
{
    public class AssignmentNoteRepository : IAssignmentNoteRepository
    {
        private readonly string _connectionString;

        public AssignmentNoteRepository(string connectionString) => _connectionString = connectionString;

        public List<AssignmentNote> GetByAssignment(int assignmentId)
        {
            var result = new List<AssignmentNote>();

            try
            {
                using var connection = new SqlConnection(_connectionString);
                using var command = new SqlCommand("app.usp_AssignmentNote_GetByAssignment", connection)
                {
                    CommandType = CommandType.StoredProcedure
                };
                command.Parameters.Add("@AssignmentId", SqlDbType.Int).Value = assignmentId;

                connection.Open();
                using var reader = command.ExecuteReader();
                while (reader.Read())
                {
                    result.Add(new AssignmentNote
                    {
                        NoteId = reader.GetInt32(0),
                        AssignmentId = reader.GetInt32(1),
                        NoteDate = DateOnly.FromDateTime(reader.GetDateTime(2)),
                        NoteText = reader.GetString(3)
                    });
                }
            }
            catch (SqlException ex)
            {
                Debug.WriteLine($"[LOG] SQL-fejl {ex.Number}: {ex.Message}");
                throw new InvalidOperationException("Der opstod en fejl ved hentning af noter.", ex);
            }

            return result;
        }

        public void Add(AssignmentNote note)
        {
            try
            {
                using var connection = new SqlConnection(_connectionString);
                using var command = new SqlCommand("app.usp_AssignmentNote_Create", connection)
                {
                    CommandType = CommandType.StoredProcedure
                };

                command.Parameters.Add("@AssignmentId", SqlDbType.Int).Value = note.AssignmentId;
                command.Parameters.Add("@NoteText", SqlDbType.NVarChar, -1).Value = note.NoteText;

                var outputId = new SqlParameter("@NoteId", SqlDbType.Int)
                {
                    Direction = ParameterDirection.Output
                };
                command.Parameters.Add(outputId);

                connection.Open();
                command.ExecuteNonQuery();

                note.NoteId = (int)outputId.Value;
            }
            catch (SqlException ex)
            {
                Debug.WriteLine($"[LOG] SQL-fejl {ex.Number}: {ex.Message}");
                throw new InvalidOperationException(
                    UserMessage(ex, "Der opstod en fejl ved gemning af noten. Prøv igen senere."), ex);
            }
        }

        // Fejl 50008 og 50009 er vores egne, danske beskeder fra proceduren og kan vises til brugeren.
        private static string UserMessage(SqlException ex, string fallback) =>
            ex.Number is 50008 or 50009 ? ex.Message : fallback;
    }
}