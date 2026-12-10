using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using Microsoft.Data.SqlClient;
using dosCRM.Core.Interfaces;
using dosCRM.Core.Models;

namespace dosCRM.Core.Repositories
{
    public class CustomerRepository : ICustomerRepository
    {
        private readonly string _connectionString;

        public CustomerRepository(string connectionString) => _connectionString = connectionString;

        public void Add(Customer customer)
        {
            try
            {
                using var connection = new SqlConnection(_connectionString);
                using var command = new SqlCommand("app.usp_Customer_Create", connection)
                {
                    CommandType = CommandType.StoredProcedure
                };

                command.Parameters.Add("@Name", SqlDbType.NVarChar, 100).Value = customer.Name;
                command.Parameters.Add("@Address", SqlDbType.NVarChar, 100).Value = (object?)customer.Address ?? DBNull.Value;
                command.Parameters.Add("@PostalCode", SqlDbType.NVarChar, 10).Value = (object?)customer.PostalCode ?? DBNull.Value;
                command.Parameters.Add("@City", SqlDbType.NVarChar, 50).Value = (object?)customer.City ?? DBNull.Value;

                var outputId = new SqlParameter("@CustomerId", SqlDbType.Int)
                {
                    Direction = ParameterDirection.Output
                };
                command.Parameters.Add(outputId);

                connection.Open();
                command.ExecuteNonQuery();

                customer.CustomerId = (int)outputId.Value;
            }
            catch (SqlException ex)
            {
                Debug.WriteLine($"[LOG] SQL-fejl {ex.Number}: {ex.Message}");
                throw new InvalidOperationException(
                    UserMessage(ex, "Der opstod en fejl ved gemning af kunden. Prøv igen senere."), ex);
            }
        }

        public void Update(Customer customer)
        {
            try
            {
                using var connection = new SqlConnection(_connectionString);
                using var command = new SqlCommand("app.usp_Customer_Update", connection)
                {
                    CommandType = CommandType.StoredProcedure
                };

                command.Parameters.Add("@CustomerId", SqlDbType.Int).Value = customer.CustomerId;
                command.Parameters.Add("@Name", SqlDbType.NVarChar, 100).Value = customer.Name;
                command.Parameters.Add("@Address", SqlDbType.NVarChar, 100).Value = (object?)customer.Address ?? DBNull.Value;
                command.Parameters.Add("@PostalCode", SqlDbType.NVarChar, 10).Value = (object?)customer.PostalCode ?? DBNull.Value;
                command.Parameters.Add("@City", SqlDbType.NVarChar, 50).Value = (object?)customer.City ?? DBNull.Value;

                connection.Open();
                command.ExecuteNonQuery();
            }
            catch (SqlException ex)
            {
                Debug.WriteLine($"[LOG] SQL-fejl {ex.Number}: {ex.Message}");
                throw new InvalidOperationException(
                    UserMessage(ex, "Der opstod en fejl ved opdatering af kunden. Prøv igen senere."), ex);
            }
        }

        public List<Customer> GetAll()
        {
            var result = new List<Customer>();

            try
            {
                using var connection = new SqlConnection(_connectionString);
                using var command = new SqlCommand("app.usp_Customer_GetAll", connection)
                {
                    CommandType = CommandType.StoredProcedure
                };

                connection.Open();
                using var reader = command.ExecuteReader();
                while (reader.Read())
                {
                    result.Add(new Customer
                    {
                        CustomerId = reader.GetInt32(0),
                        Name = reader.GetString(1),
                        Address = reader.IsDBNull(2) ? null : reader.GetString(2),
                        PostalCode = reader.IsDBNull(3) ? null : reader.GetString(3),
                        City = reader.IsDBNull(4) ? null : reader.GetString(4)
                    });
                }
            }
            catch (SqlException ex)
            {
                Debug.WriteLine($"[LOG] SQL-fejl {ex.Number}: {ex.Message}");
                throw new InvalidOperationException("Der opstod en fejl ved hentning af kunder. Prøv igen senere.", ex);
            }

            return result;
        }

        public string? GetCityByPostalCode(string postalCode)
        {
            try
            {
                using var connection = new SqlConnection(_connectionString);
                using var command = new SqlCommand("app.usp_PostalCode_GetCity", connection)
                {
                    CommandType = CommandType.StoredProcedure
                };

                command.Parameters.Add("@PostalCode", SqlDbType.Char, 4).Value = postalCode;

                connection.Open();

                // Ingen række giver null, og så findes postnummeret ikke
                return command.ExecuteScalar() as string;
            }
            catch (SqlException ex)
            {
                Debug.WriteLine($"[LOG] SQL-fejl {ex.Number}: {ex.Message}");
                throw new InvalidOperationException("Der opstod en fejl ved opslag af postnummer. Prøv igen senere.", ex);
            }
        }

        public void Delete(int customerId)
        {
            try
            {
                using var connection = new SqlConnection(_connectionString);
                using var command = new SqlCommand("app.usp_Customer_Delete", connection)
                {
                    CommandType = CommandType.StoredProcedure
                };

                command.Parameters.Add("@CustomerId", SqlDbType.Int).Value = customerId;

                connection.Open();
                command.ExecuteNonQuery();
            }
            catch (SqlException ex)
            {
                Debug.WriteLine($"[LOG] SQL-fejl {ex.Number}: {ex.Message}");
                throw new InvalidOperationException(
                    UserMessage(ex, "Der opstod en fejl ved sletning af kunden. Prøv igen senere."), ex);
            }
        }

        // Fejl 50001-50007, 50010 og 50020 er vores egne, danske beskeder fra procedurerne og kan vises til brugeren.
        private static string UserMessage(SqlException ex, string fallback) =>
            ex.Number is (>= 50001 and <= 50007) or 50010 or 50020 ? ex.Message : fallback;
    }
}