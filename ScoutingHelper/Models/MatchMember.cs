using System.ComponentModel.DataAnnotations;

namespace ScoutingHelper.Models
{
    public class MatchMember
    {
        [Key]
        public int Id { get; set; }
        public int MatchId { get; set; }
        public int UserId { get; set; }
        public string Role { get; set; } = "Member"; // "Owner" or "Member"
    }
}