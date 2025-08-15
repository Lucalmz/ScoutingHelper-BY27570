using System.ComponentModel.DataAnnotations;

namespace ScoutingHelper.Models
{
    public class JoinRequest
    {
        [Key]
        public int Id { get; set; }
        public int MatchId { get; set; }
        public int ApplicantUserId { get; set; }
        public string Status { get; set; } = "Pending"; // Pending/Approved/Rejected
        public string? Note { get; set; }
    }
}