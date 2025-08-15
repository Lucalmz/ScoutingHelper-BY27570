using System.ComponentModel.DataAnnotations;

namespace ScoutingHelper.Models
{
    public class MatchRecord
    {
        [Key]
        public int Id { get; set; }
        public int MatchId { get; set; }
        public int Round { get; set; }
        public string Alliance { get; set; } // "Red" or "Blue"
        public int TeamNumber { get; set; }
        public int MainAutoTask { get; set; } // 1 or 2
        public int MainTeleOpTask { get; set; } // 1 or 2
        public int AutoTask1 { get; set; }
        public int AutoTask2 { get; set; }
        public int TeleOpTask1 { get; set; }
        public int TeleOpTask2 { get; set; }
        public int ClimbLevel { get; set; }
        public string? Notes { get; set; }
        public int RecorderUserId { get; set; }
    }
}