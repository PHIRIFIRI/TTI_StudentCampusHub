namespace TTI_StudentCampusHub.Models
{
    /// This class page should help us with recording every important admin action with who did it and when.
    /// Stored in SQLite — gives organisation a full tampering evident trail.
    public class AuditLog
    {
        public int Id { get; set; }

        // Who performed the action (username or "System" for automated events)
        public string PerformedBy { get; set; } = "System";

        // Short description: e.g. "Application TTI-2026-AB12CD approved"
        public string Action { get; set; } = string.Empty;

        // The reference or ID of the affected record (no personal data here)
        public string RecordReference { get; set; } = string.Empty;

        public DateTime Timestamp { get; set; } = DateTime.UtcNow;
    }
}
