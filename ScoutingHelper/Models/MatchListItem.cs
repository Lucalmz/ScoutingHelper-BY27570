namespace ScoutingHelper.Models
{
    // DTO for list presentation: a match and current user's relation to it
    public class MatchListItem
    {
        public Match Match { get; set; } = null!;
        public bool IsMember { get; set; }
        public bool IsOwner { get; set; }
        public string? RequestStatus { get; set; } // null, "Pending", "Approved", "Rejected"
    }
}