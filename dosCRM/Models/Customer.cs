using System;
using System.Linq;

namespace dosCRM.Core.Models
{
    public class Customer
    {
        public int CustomerId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Address { get; set; }
        public string? PostalCode { get; set; }
        public string? City { get; set; }

        public Customer() { }

        public static Customer CreateNew(
            string name,
            string? address = null,
            string? postalCode = null,
            string? city = null)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Kundenavn skal udfyldes.", nameof(name));

            var cleanPostalCode = string.IsNullOrWhiteSpace(postalCode) ? null : postalCode.Trim();
            if (cleanPostalCode is not null && !IsValidPostalCode(cleanPostalCode))
                throw new ArgumentException("Postnummer skal være 4 cifre.", nameof(postalCode));

            return new Customer
            {
                Name = name.Trim(),
                Address = string.IsNullOrWhiteSpace(address) ? null : address.Trim(),
                PostalCode = cleanPostalCode,
                City = string.IsNullOrWhiteSpace(city) ? null : city.Trim()
            };
        }

        public static bool IsValidPostalCode(string postalCode) =>
            postalCode.Length == 4 && postalCode.All(c => c is >= '0' and <= '9');
    }
}