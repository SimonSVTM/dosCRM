using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
using dosCRM.Core.Interfaces;
using dosCRM.Core.Models;

namespace dosCRM.Core.Repositories
{
    public class ContactPersonRepository : IContactPersonRepository
    {
        private readonly string _connectionString;

        public ContactPersonRepository(string connectionString) => _connectionString = connectionString;

        public List<ContactPerson> GetByCustomer(int customerId)
        {
            var result = new List<ContactPerson>();

            try
            {
                using var connection = new SqlConnection(_connectionString);
                using var command = new SqlCommand("app.usp_ContactPerson_GetByCustomer", connection)
                {
                    CommandType = CommandType.StoredProcedure
                };
                command.Parameters.Add("@CustomerId", SqlDbType.Int).Value = customerId;

                connection.Open();
                using var reader = command.ExecuteReader();
                while (reader.Read())
                {
                    result.Add(new ContactPerson
                    {
                        ContactPersonId = reader.GetInt32(0),
                        CustomerId = reader.GetInt32(1),
                        Name = reader.GetString(2),
                        JobTitle = reader.IsDBNull(3) ? null : reader.GetString(3),
                        Email = reader.IsDBNull(4) ? null : reader.GetString(4),
                        Phone = reader.IsDBNull(5) ? null : reader.GetString(5)
                    });
                }
            }
            catch (SqlException ex)
            {
                Console.Error.WriteLine($"[LOG] SQL-fejl {ex.Number}: {ex.Message}");
                throw new InvalidOperationException("Der opstod en fejl ved hentning af kontaktpersoner.", ex);
            }

            return result;
        }

        public void Add(ContactPerson contactPerson)
        {
            try
            {
                using var connection = new SqlConnection(_connectionString);
                using var command = new SqlCommand("app.usp_ContactPerson_Create", connection)
                {
                    CommandType = CommandType.StoredProcedure
                };

                command.Parameters.Add("@CustomerId", SqlDbType.Int).Value = contactPerson.CustomerId;
                command.Parameters.Add("@Name", SqlDbType.NVarChar, 100).Value = contactPerson.Name;
                command.Parameters.Add("@JobTitle", SqlDbType.NVarChar, 100).Value = (object?)contactPerson.JobTitle ?? DBNull.Value;
                command.Parameters.Add("@Email", SqlDbType.NVarChar, 100).Value = (object?)contactPerson.Email ?? DBNull.Value;
                command.Parameters.Add("@Phone", SqlDbType.NVarChar, 20).Value = (object?)contactPerson.Phone ?? DBNull.Value;

                var outputId = new SqlParameter("@ContactPersonId", SqlDbType.Int)
                {
                    Direction = ParameterDirection.Output
                };
                command.Parameters.Add(outputId);

                connection.Open();
                command.ExecuteNonQuery();
                contactPerson.ContactPersonId = (int)outputId.Value;
            }
            catch (SqlException ex)
            {
                Console.Error.WriteLine($"[LOG] SQL-fejl {ex.Number}: {ex.Message}");
                throw new InvalidOperationException("Der opstod en fejl ved gemning af kontaktperson.", ex);
            }
        }

        public void Update(ContactPerson contactPerson)
        {
            try
            {
                using var connection = new SqlConnection(_connectionString);
                using var command = new SqlCommand("app.usp_ContactPerson_Update", connection)
                {
                    CommandType = CommandType.StoredProcedure
                };

                command.Parameters.Add("@ContactPersonId", SqlDbType.Int).Value = contactPerson.ContactPersonId;
                command.Parameters.Add("@CustomerId", SqlDbType.Int).Value = contactPerson.CustomerId;
                command.Parameters.Add("@Name", SqlDbType.NVarChar, 100).Value = contactPerson.Name;
                command.Parameters.Add("@JobTitle", SqlDbType.NVarChar, 100).Value = (object?)contactPerson.JobTitle ?? DBNull.Value;
                command.Parameters.Add("@Email", SqlDbType.NVarChar, 100).Value = (object?)contactPerson.Email ?? DBNull.Value;
                command.Parameters.Add("@Phone", SqlDbType.NVarChar, 20).Value = (object?)contactPerson.Phone ?? DBNull.Value;

                connection.Open();
                command.ExecuteNonQuery();
            }
            catch (SqlException ex)
            {
                Console.Error.WriteLine($"[LOG] SQL-fejl {ex.Number}: {ex.Message}");
                throw new InvalidOperationException("Der opstod en fejl ved opdatering af kontaktperson.", ex);
            }
        }
    }
}