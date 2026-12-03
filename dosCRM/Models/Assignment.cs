using System;

namespace dosCRM.Core.Models
{
    public class Assignment
    {
        public const int MaxTitleLength = 120;
        public const int MaxDescriptionLength = 1000;

        public int AssignmentId { get; set; }
        public int CustomerId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public bool IsActive { get; set; } = true;

        // Opgavens aftale (hentes sammen med opgaven)
        public Agreement? Agreement { get; set; }

        public Assignment() { }

        public static Assignment CreateNew(int customerId, string title, string? description = null)
        {
            if (string.IsNullOrWhiteSpace(title))
                throw new ArgumentException("Opgavens titel skal udfyldes.", nameof(title));

            var cleanTitle = title.Trim();
            if (cleanTitle.Length > MaxTitleLength)
                throw new ArgumentException($"Opgavens titel må højst være {MaxTitleLength} tegn.", nameof(title));

            var cleanDescription = string.IsNullOrWhiteSpace(description) ? null : description.Trim();
            if (cleanDescription is not null && cleanDescription.Length > MaxDescriptionLength)
                throw new ArgumentException($"Beskrivelsen må højst være {MaxDescriptionLength} tegn.", nameof(description));

            return new Assignment
            {
                CustomerId = customerId,
                Title = cleanTitle,
                Description = cleanDescription,
                IsActive = true
            };
        }
    }
}