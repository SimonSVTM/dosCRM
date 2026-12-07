using System;
using System.Linq;

namespace dosCRM.Core.Models
{
    public class Customer
    {
        public const int MaxNameLength = 100;
        public const int MaxAddressLength = 100;
        public const int MaxCityLength = 50;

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

            var cleanName = name.Trim();
            if (cleanName.Length > MaxNameLength)
                throw new ArgumentException($"Kundenavn må højst være {MaxNameLength} tegn.", nameof(name));

            var cleanAddress = string.IsNullOrWhiteSpace(address) ? null : address.Trim();
            if (cleanAddress is not null && cleanAddress.Length > MaxAddressLength)
                throw new ArgumentException($"Adresse må højst være {MaxAddressLength} tegn.", nameof(address));

            var cleanPostalCode = string.IsNullOrWhiteSpace(postalCode) ? null : postalCode.Trim();
            if (cleanPostalCode is not null && !IsValidPostalCode(cleanPostalCode))
                throw new ArgumentException("Postnummer skal være 4 cifre.", nameof(postalCode));

            var cleanCity = string.IsNullOrWhiteSpace(city) ? null : city.Trim();
            if (cleanCity is not null && cleanCity.Length > MaxCityLength)
                throw new ArgumentException($"By må højst være {MaxCityLength} tegn.", nameof(city));

            // Byen gemmes sammen med postnummeret, så en by uden postnummer ville forsvinde
            if (cleanCity is not null && cleanPostalCode is null)
                throw new ArgumentException("By kan kun angives sammen med et postnummer.", nameof(city));

            return new Customer
            {
                Name = cleanName,
                Address = cleanAddress,
                PostalCode = cleanPostalCode,
                City = cleanCity
            };
        }

        public static bool IsValidPostalCode(string postalCode) =>
            postalCode.Length == 4 && postalCode.All(c => c is >= '0' and <= '9');
    }
}