using System;

namespace dosCRM.Core.Models
{
    public class ContactPerson
    {
        public const int MaxNameLength = 100;
        public const int MaxPhoneLength = 20;
        public const int MaxEmailLength = 100;

        public int ContactPersonId { get; set; }
        public int CustomerId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Phone { get; set; }
        public string? Email { get; set; }

        public ContactPerson() { }

        public static ContactPerson CreateNew(
            int customerId,
            string name,
            string? phone = null,
            string? email = null)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Kontaktpersonens navn skal udfyldes.", nameof(name));

            var cleanName = name.Trim();
            if (cleanName.Length > MaxNameLength)
                throw new ArgumentException($"Kontaktpersonens navn må højst være {MaxNameLength} tegn.", nameof(name));

            var cleanPhone = string.IsNullOrWhiteSpace(phone) ? null : phone.Trim();
            if (cleanPhone is not null && cleanPhone.Length > MaxPhoneLength)
                throw new ArgumentException($"Telefonnummer må højst være {MaxPhoneLength} tegn.", nameof(phone));

            var cleanEmail = string.IsNullOrWhiteSpace(email) ? null : email.Trim();
            if (cleanEmail is not null && cleanEmail.Length > MaxEmailLength)
                throw new ArgumentException($"E-mail må højst være {MaxEmailLength} tegn.", nameof(email));

            return new ContactPerson
            {
                CustomerId = customerId,
                Name = cleanName,
                Phone = cleanPhone,
                Email = cleanEmail
            };
        }
    }
}