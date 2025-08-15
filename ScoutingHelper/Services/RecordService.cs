using ScoutingHelper.Data;
using ScoutingHelper.Models;
using System.Collections.Generic;
using System.Linq;

namespace ScoutingHelper.Services
{
    public class RecordService
    {
        public void SaveRecord(MatchRecord record)
        {
            using var db = new ScoutingContext();
            db.MatchRecords.Add(record);
            // Ensure Team exists
            if (!db.Teams.Any(t => t.TeamNumber == record.TeamNumber))
                db.Teams.Add(new Team { TeamNumber = record.TeamNumber });
            db.SaveChanges();
        }

        /// <summary>
        /// Get leaderboard entries for a match.
        /// sortBy: "Total" (default), "AvgAuto1", "AvgAuto2", "AvgTele1", "AvgTele2", "AvgClimb"
        /// descending: true by default (most leaderboard sorts are descending)
        /// </summary>
        public List<LeaderboardEntry> GetLeaderboard(int matchId, string sortBy = "Total", bool descending = true)
        {
            using var db = new ScoutingContext();
            var records = db.MatchRecords.Where(r => r.MatchId == matchId).ToList();

            // group by team number
            var grouped = records.GroupBy(r => r.TeamNumber).Select(g =>
            {
                // conditional averages: only include AutoTask1 when MainAutoTask==1, etc.
                var avgAuto1 = g.Where(r => r.MainAutoTask == 1).Select(r => (double?)r.AutoTask1)
                    .Where(v => v.HasValue).DefaultIfEmpty(0).Average() ?? 0;
                var avgAuto2 = g.Where(r => r.MainAutoTask == 2).Select(r => (double?)r.AutoTask2)
                    .Where(v => v.HasValue).DefaultIfEmpty(0).Average() ?? 0;
                var avgTele1 = g.Where(r => r.MainTeleOpTask == 1).Select(r => (double?)r.TeleOpTask1)
                    .Where(v => v.HasValue).DefaultIfEmpty(0).Average() ?? 0;
                var avgTele2 = g.Where(r => r.MainTeleOpTask == 2).Select(r => (double?)r.TeleOpTask2)
                    .Where(v => v.HasValue).DefaultIfEmpty(0).Average() ?? 0;
                var avgClimb =
                    g.Select(r => (double?)r.ClimbLevel).Where(v => v.HasValue).DefaultIfEmpty(0).Average() ?? 0;

                var total = Math.Max(avgAuto1, avgAuto2) * 2 + Math.Max(avgTele1, avgTele2) + avgClimb * 3;

                return new LeaderboardEntry
                {
                    TeamNumber = g.Key,
                    AvgAuto1 = System.Math.Round(avgAuto1, 2),
                    AvgAuto2 = System.Math.Round(avgAuto2, 2),
                    AvgTele1 = System.Math.Round(avgTele1, 2),
                    AvgTele2 = System.Math.Round(avgTele2, 2),
                    AvgClimb = System.Math.Round(avgClimb, 2),
                    TotalScore = System.Math.Round(total, 2)
                };
            }).ToList();

            // Sorting
            IEnumerable<LeaderboardEntry> ordered = grouped;
            switch (sortBy)
            {
                case "AvgAuto1":
                    ordered = descending
                        ? grouped.OrderByDescending(x => x.AvgAuto1)
                        : grouped.OrderBy(x => x.AvgAuto1);
                    break;
                case "AvgAuto2":
                    ordered = descending
                        ? grouped.OrderByDescending(x => x.AvgAuto2)
                        : grouped.OrderBy(x => x.AvgAuto2);
                    break;
                case "AvgTele1":
                    ordered = descending
                        ? grouped.OrderByDescending(x => x.AvgTele1)
                        : grouped.OrderBy(x => x.AvgTele1);
                    break;
                case "AvgTele2":
                    ordered = descending
                        ? grouped.OrderByDescending(x => x.AvgTele2)
                        : grouped.OrderBy(x => x.AvgTele2);
                    break;
                case "AvgClimb":
                    ordered = descending
                        ? grouped.OrderByDescending(x => x.AvgClimb)
                        : grouped.OrderBy(x => x.AvgClimb);
                    break;
                case "Total":
                default:
                    ordered = descending
                        ? grouped.OrderByDescending(x => x.TotalScore)
                        : grouped.OrderBy(x => x.TotalScore);
                    break;
            }

            return ordered.ToList();
        }

        public IEnumerable<MatchRecord> GetRecordsForMatch(int matchId)
        {
            using var db = new ScoutingContext();
            return db.MatchRecords.Where(r => r.MatchId == matchId).ToList();
        }

        // Get view models including recorder username and "CanEdit" flag (depends on current user)
        public List<RecordView> GetRecordViews(int matchId, int currentUserId)
        {
            using var db = new ScoutingContext();
            var q = from r in db.MatchRecords
                join u in db.Users on r.RecorderUserId equals u.Id into ur
                from uopt in ur.DefaultIfEmpty()
                where r.MatchId == matchId
                orderby r.Round, r.TeamNumber
                select new RecordView
                {
                    Id = r.Id,
                    MatchId = r.MatchId,
                    Round = r.Round,
                    Alliance = r.Alliance,
                    TeamNumber = r.TeamNumber,
                    MainAutoTask = r.MainAutoTask,
                    MainTeleOpTask = r.MainTeleOpTask,
                    AutoTask1 = r.AutoTask1,
                    AutoTask2 = r.AutoTask2,
                    TeleOpTask1 = r.TeleOpTask1,
                    TeleOpTask2 = r.TeleOpTask2,
                    ClimbLevel = r.ClimbLevel,
                    Notes = r.Notes,
                    RecorderUserId = r.RecorderUserId,
                    RecorderUsername = uopt != null ? uopt.Username : $"ID:{r.RecorderUserId}"
                };

            var list = q.ToList();

            // determine CanEdit per record (recorder or owner)
            var ms = new MatchService();
            foreach (var rv in list)
            {
                if (rv.RecorderUserId == currentUserId) rv.CanEdit = true;
                else rv.CanEdit = ms.IsOwner(rv.MatchId, currentUserId);
            }

            return list;
        }

        // Query with filters, returning RecordView and evaluating CanEdit
        public List<RecordView> QueryViews(int matchId, int? round, int? teamNumber, int currentUserId)
        {
            using var db = new ScoutingContext();
            var q = from r in db.MatchRecords
                join u in db.Users on r.RecorderUserId equals u.Id into ur
                from uopt in ur.DefaultIfEmpty()
                where r.MatchId == matchId
                select new RecordView
                {
                    Id = r.Id,
                    MatchId = r.MatchId,
                    Round = r.Round,
                    Alliance = r.Alliance,
                    TeamNumber = r.TeamNumber,
                    MainAutoTask = r.MainAutoTask,
                    MainTeleOpTask = r.MainTeleOpTask,
                    AutoTask1 = r.AutoTask1,
                    AutoTask2 = r.AutoTask2,
                    TeleOpTask1 = r.TeleOpTask1,
                    TeleOpTask2 = r.TeleOpTask2,
                    ClimbLevel = r.ClimbLevel,
                    Notes = r.Notes,
                    RecorderUserId = r.RecorderUserId,
                    RecorderUsername = uopt != null ? uopt.Username : $"ID:{r.RecorderUserId}"
                };

            if (round.HasValue) q = q.Where(x => x.Round == round.Value);
            if (teamNumber.HasValue) q = q.Where(x => x.TeamNumber == teamNumber.Value);

            var list = q.OrderBy(x => x.Round).ThenBy(x => x.TeamNumber).ToList();

            var ms = new MatchService();
            foreach (var rv in list)
            {
                if (rv.RecorderUserId == currentUserId) rv.CanEdit = true;
                else rv.CanEdit = ms.IsOwner(rv.MatchId, currentUserId);
            }

            return list;
        }

        public MatchRecord? GetRecordById(int id)
        {
            using var db = new ScoutingContext();
            return db.MatchRecords.FirstOrDefault(r => r.Id == id);
        }

        public User? GetUserById(int id)
        {
            using var db = new ScoutingContext();
            return db.Users.FirstOrDefault(u => u.Id == id);
        }

        // Update with permission check (recorder or owner)
        public bool UpdateRecordWithPermission(MatchRecord updated, int currentUserId)
        {
            using var db = new ScoutingContext();
            var existing = db.MatchRecords.FirstOrDefault(x => x.Id == updated.Id);
            if (existing == null) return false;

            if (existing.RecorderUserId != currentUserId)
            {
                var ms = new MatchService();
                if (!ms.IsOwner(existing.MatchId, currentUserId))
                {
                    return false;
                }
            }

            existing.Round = updated.Round;
            existing.Alliance = updated.Alliance;
            existing.TeamNumber = updated.TeamNumber;
            existing.MainAutoTask = updated.MainAutoTask;
            existing.MainTeleOpTask = updated.MainTeleOpTask;
            existing.AutoTask1 = updated.AutoTask1;
            existing.AutoTask2 = updated.AutoTask2;
            existing.TeleOpTask1 = updated.TeleOpTask1;
            existing.TeleOpTask2 = updated.TeleOpTask2;
            existing.ClimbLevel = updated.ClimbLevel;
            existing.Notes = updated.Notes;

            db.SaveChanges();
            return true;
        }
    }
}