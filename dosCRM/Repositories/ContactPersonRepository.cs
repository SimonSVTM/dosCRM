using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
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
                        Phone = reader.IsDBNull(3) ? null : reader.GetString(3),
                        Email = reader.IsDBNull(4) ? null : reader.GetString(4)
                    });
                }
            }
            catch (SqlException ex)
            {
                Debug.WriteLine($"[LOG] SQL-fejl {ex.Number}: {ex.Message}");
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
                command.Parameters.Add("@Phone", SqlDbType.NVarChar, 20).Value = (object?)contactPerson.Phone ?? DBNull.Value;
                command.Parameters.Add("@Email", SqlDbType.NVarChar, 100).Value = (object?)contactPerson.Email ?? DBNull.Value;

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
                Debug.WriteLine($"[LOG] SQL-fejl {ex.Number}: {ex.Message}");
                throw new InvalidOperationException(
                    UserMessage(ex, "Der opstod en fejl ved gemning af kontaktperson."), ex);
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
                command.Parameters.Add("@Phone", SqlDbType.NVarChar, 20).Value = (object?)contactPerson.Phone ?? DBNull.Value;
                command.Parameters.Add("@Email", SqlDbType.NVarChar, 100).Value = (object?)contactPerson.Email ?? DBNull.Value;

                connection.Open();
                command.ExecuteNonQuery();
            }
            catch (SqlException ex)
            {
                Debug.WriteLine($"[LOG] SQL-fejl {ex.Number}: {ex.Message}");
                throw new InvalidOperationException(
                    UserMessage(ex, "Der opstod en fejl ved opdatering af kontaktperson."), ex);
            }
        }

        // ContactPersonRepository.cs (tilføj i klassen)
        public void Delete(int contactPersonId, int customerId)
        {
            try
            {
                using var connection = new SqlConnection(_connectionString);
                using var command = new SqlCommand("app.usp_ContactPerson_Delete", connection)
                {
                    CommandType = CommandType.StoredProcedure
                };

                command.Parameters.Add("@ContactPersonId", SqlDbType.Int).Value = contactPersonId;
                command.Parameters.Add("@CustomerId", SqlDbType.Int).Value = customerId;

                connection.Open();
                command.ExecuteNonQuery();
            }
            catch (SqlException ex)
            {
                Debug.WriteLine($"[LOG] SQL-fejl {ex.Number}: {ex.Message}");
                throw new InvalidOperationException(
                    UserMessage(ex, "Der opstod en fejl ved sletning af kontaktpersonen."), ex);
            }
        }



        // Fejl 50003 og 50005 er vores egne, danske beskeder fra procedurerne og kan vises til brugeren.
        private static string UserMessage(SqlException ex, string fallback) =>
            ex.Number is 50003 or 50005 ? ex.Message : fallback;
    }
}