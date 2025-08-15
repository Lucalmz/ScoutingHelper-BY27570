namespace ScoutingHelper.Models
{
    // DTO for presenting a match record with recorder username and permission flag
    public class RecordView
    {
        public int Id { get; set; }
        public int MatchId { get; set; }
        public int Round { get; set; }
        public string Alliance { get; set; } = "";
        public int TeamNumber { get; set; }
        public int MainAutoTask { get; set; }
        public int MainTeleOpTask { get; set; }
        public int AutoTask1 { get; set; }
        public int AutoTask2 { get; set; }
        public int TeleOpTask1 { get; set; }
        public int TeleOpTask2 { get; set; }
        public int ClimbLevel { get; set; }
        public string? Notes { get; set; }
        public int RecorderUserId { get; set; }
        public string RecorderUsername { get; set; } = "";

        // New: indicate whether the currently-logged-in user may edit this record
        public bool CanEdit { get; set; } = false;
    }
}