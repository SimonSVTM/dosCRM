using System;

namespace dosCRM.Core.Models
{
    public class AssignmentNote
    {
        public int NoteId { get; set; }
        public int AssignmentId { get; set; }
        public DateOnly NoteDate { get; set; }
        public string NoteText { get; set; } = string.Empty;

        public AssignmentNote() { }

        public static AssignmentNote CreateNew(int assignmentId, string noteText)
        {
            if (assignmentId <= 0)
                throw new ArgumentException("Vælg en opgave, før du skriver en note.", nameof(assignmentId));

            if (string.IsNullOrWhiteSpace(noteText))
                throw new ArgumentException("Notens tekst skal udfyldes.", nameof(noteText));

            return new AssignmentNote
            {
                AssignmentId = assignmentId,
                NoteText = noteText.Trim(),
                NoteDate = DateOnly.FromDateTime(DateTime.Today)
            };
        }
    }
}