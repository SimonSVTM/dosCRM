using System;

namespace dosCRM.Core.Models
{
    public class ContactPerson
    {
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

            return new ContactPerson
            {
                CustomerId = customerId,
                Name = name.Trim(),
                Phone = string.IsNullOrWhiteSpace(phone) ? null : phone.Trim(),
                Email = string.IsNullOrWhiteSpace(email) ? null : email.Trim()
            };
        }
    }
}