using System.ComponentModel.DataAnnotations;

namespace ScoutingHelper.Models
{
    public class Match
    {
        [Key]
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public int TotalRounds { get; set; }
        public int CreatorUserId { get; set; }

        // New: About text for this match (team info / notes)
        public string? About { get; set; }
    }
}