using System;

namespace ScoutingHelper.Models
{
    // DTO for leaderboard entries bound to DataGrid
    public class LeaderboardEntry
    {
        public int TeamNumber { get; set; }
        public double AvgAuto1 { get; set; }
        public double AvgAuto2 { get; set; }
        public double AvgTele1 { get; set; }
        public double AvgTele2 { get; set; }
        public double AvgClimb { get; set; }
        public double TotalScore { get; set; }

        // for UI: convenience to format or indicate sort direction if needed
        public string TotalScoreText => Math.Round(TotalScore, 2).ToString("F2");
    }
}