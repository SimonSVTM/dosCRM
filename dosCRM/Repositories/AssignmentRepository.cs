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
                using var command = new SqlCommand("app.usp_Assigment_GetByCustomer", connection)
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
                        Status = reader.GetString(4)
                    });
                }
            }
            catch (SqlException ex)
            {
                Console.Error.WriteLine($"[LOG] SQL-fejl {ex.Number}: {ex.Message}");
                throw new InvalidOperationException("Der opstod en fejl ved hentning af projekter.", ex);
            }

            return result;
        }

        public void Add(Assignment project)
        {
            try
            {
                using var connection = new SqlConnection(_connectionString);
                using var command = new SqlCommand("app.usp_Assigment_Create", connection)
                {
                    CommandType = CommandType.StoredProcedure
                };

                command.Parameters.Add("@CustomerId", SqlDbType.Int).Value = project.CustomerId;
                command.Parameters.Add("@Title", SqlDbType.NVarChar, 120).Value = project.Title;
                command.Parameters.Add("@Description", SqlDbType.NVarChar, 1000).Value = (object?)project.Description ?? DBNull.Value;
                command.Parameters.Add("@Status", SqlDbType.NVarChar, 30).Value = project.Status;

                var outputId = new SqlParameter("@AssigmentId", SqlDbType.Int)
                {
                    Direction = ParameterDirection.Output
                };
                command.Parameters.Add(outputId);

                connection.Open();
                command.ExecuteNonQuery();
                project.AssignmentId = (int)outputId.Value;
            }
            catch (SqlException ex)
            {
                Console.Error.WriteLine($"[LOG] SQL-fejl {ex.Number}: {ex.Message}");
                throw new InvalidOperationException("Der opstod en fejl ved oprettelse af projekt.", ex);
            }
        }
    }
}