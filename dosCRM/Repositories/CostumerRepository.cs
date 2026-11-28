using System;
using System.Collections.Generic;
using System.Data;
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
                command.Parameters.Add("@Cvr", SqlDbType.NVarChar, 20).Value = (object?)customer.Cvr ?? DBNull.Value;
                command.Parameters.Add("@Email", SqlDbType.NVarChar, 100).Value = customer.Email;
                command.Parameters.Add("@Phone", SqlDbType.NVarChar, 20).Value = (object?)customer.Phone ?? DBNull.Value;
                command.Parameters.Add("@Address", SqlDbType.NVarChar, 100).Value = (object?)customer.Address ?? DBNull.Value;
                command.Parameters.Add("@PostalCode", SqlDbType.NVarChar, 10).Value = (object?)customer.PostalCode ?? DBNull.Value;
                command.Parameters.Add("@City", SqlDbType.NVarChar, 50).Value = (object?)customer.City ?? DBNull.Value;
                command.Parameters.Add("@Country", SqlDbType.NVarChar, 50).Value = customer.Country;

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
                Console.Error.WriteLine($"[LOG] SQL-fejl {ex.Number}: {ex.Message}");
                throw new InvalidOperationException("Der opstod en fejl ved gemning af kunden. Prøv igen senere.");
            }
        }

        public void Update(Customer customer)
        {
            using var connection = new SqlConnection(_connectionString);
            using var command = new SqlCommand("app.usp_Customer_Update", connection)
            {
                CommandType = CommandType.StoredProcedure
            };

            command.Parameters.Add("@CustomerId", SqlDbType.Int).Value = customer.CustomerId;
            command.Parameters.Add("@Name", SqlDbType.NVarChar, 100).Value = customer.Name;
            command.Parameters.Add("@Cvr", SqlDbType.NVarChar, 20).Value = (object?)customer.Cvr ?? DBNull.Value;
            command.Parameters.Add("@Email", SqlDbType.NVarChar, 100).Value = customer.Email;
            command.Parameters.Add("@Phone", SqlDbType.NVarChar, 20).Value = (object?)customer.Phone ?? DBNull.Value;
            command.Parameters.Add("@Address", SqlDbType.NVarChar, 100).Value = (object?)customer.Address ?? DBNull.Value;
            command.Parameters.Add("@PostalCode", SqlDbType.NVarChar, 10).Value = (object?)customer.PostalCode ?? DBNull.Value;
            command.Parameters.Add("@City", SqlDbType.NVarChar, 50).Value = (object?)customer.City ?? DBNull.Value;
            command.Parameters.Add("@Country", SqlDbType.NVarChar, 50).Value = customer.Country;

            connection.Open();
            command.ExecuteNonQuery();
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
                        Cvr = reader.IsDBNull(2) ? null : reader.GetString(2),
                        Email = reader.GetString(3),
                        Phone = reader.IsDBNull(4) ? null : reader.GetString(4),
                        Address = reader.IsDBNull(5) ? null : reader.GetString(5),
                        PostalCode = reader.IsDBNull(6) ? null : reader.GetString(6),
                        City = reader.IsDBNull(7) ? null : reader.GetString(7),
                        Country = reader.GetString(8)
                    });
                }
            }
            catch (SqlException ex)
            {
                Console.Error.WriteLine($"[LOG] SQL-fejl {ex.Number}: {ex.Message}");
                throw new InvalidOperationException("Der opstod en fejl ved hentning af kunder. Prøv igen senere.");
            }

            return result;
        }
    }
}