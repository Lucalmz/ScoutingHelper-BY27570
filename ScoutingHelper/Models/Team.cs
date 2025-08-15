using System.ComponentModel.DataAnnotations;

namespace ScoutingHelper.Models
{
    public class Team
    {
        [Key]
        public int TeamNumber { get; set; }
        public string? TeamName { get; set; }
    }
}