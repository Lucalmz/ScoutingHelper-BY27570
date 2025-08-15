namespace ScoutingHelper.Models
{
    public class JoinRequestView
    {
        public int Id { get; set; }
        public int MatchId { get; set; }
        public int ApplicantUserId { get; set; }
        public string ApplicantUsername { get; set; } = "";
        public string Status { get; set; } = "";
        public string? Note { get; set; }
    }
}