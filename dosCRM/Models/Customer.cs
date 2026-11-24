using System;

namespace dosCRM.Core.Models
{
    public class Customer
    {
        public int CustomerId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Cvr { get; set; }
        public string Email { get; set; } = string.Empty;
        public string? Phone { get; set; }
        public string? Address { get; set; }
        public string? PostalCode { get; set; }
        public string? City { get; set; }
        public string Country { get; set; } = "Danmark";

        public Customer() { }

        public static Customer CreateNew(
            string name,
            string email,
            string? cvr = null,
            string? phone = null,
            string? address = null,
            string? postalCode = null,
            string? city = null,
            string? country = "Danmark")
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Kundenavn skal udfyldes.", nameof(name));

            if (string.IsNullOrWhiteSpace(email) || !email.Contains('@'))
                throw new ArgumentException("Gyldig e-mailadresse skal udfyldes.", nameof(email));

            return new Customer
            {
                Name = name.Trim(),
                Email = email.Trim(),
                Cvr = string.IsNullOrWhiteSpace(cvr) ? null : cvr.Trim(),
                Phone = string.IsNullOrWhiteSpace(phone) ? null : phone.Trim(),
                Address = string.IsNullOrWhiteSpace(address) ? null : address.Trim(),
                PostalCode = string.IsNullOrWhiteSpace(postalCode) ? null : postalCode.Trim(),
                City = string.IsNullOrWhiteSpace(city) ? null : city.Trim(),
                Country = string.IsNullOrWhiteSpace(country) ? "Danmark" : country.Trim()
            };
        }
    }
}