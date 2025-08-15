using Microsoft.EntityFrameworkCore;
using ScoutingHelper.Models;

namespace ScoutingHelper.Data
{
    public class ScoutingContext : DbContext
    {
        public DbSet<User> Users => Set<User>();
        public DbSet<Team> Teams => Set<Team>();
        public DbSet<Match> Matches => Set<Match>();
        public DbSet<MatchRecord> MatchRecords => Set<MatchRecord>();
        public DbSet<MatchMember> MatchMembers => Set<MatchMember>();
        public DbSet<JoinRequest> JoinRequests => Set<JoinRequest>();

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(Secrets.ConnectionString);
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<MatchMember>()
                .HasIndex(m => new { m.MatchId, m.UserId })
                .IsUnique();

            modelBuilder.Entity<JoinRequest>()
                .HasIndex(r => new { r.MatchId, r.ApplicantUserId })
                .IsUnique();

            // optional: seed role owner on create via service
        }
    }
}