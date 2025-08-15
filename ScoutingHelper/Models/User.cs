using System.ComponentModel.DataAnnotations;

namespace ScoutingHelper.Models
{
    public class User
    {
        [Key]
        public int Id { get; set; }
        public string Username { get; set; }
        public string PasswordHash { get; set; }
        public string DisplayName { get; set; }
    }
}