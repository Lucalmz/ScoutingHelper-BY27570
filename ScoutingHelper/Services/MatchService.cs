using ScoutingHelper.Data;
using ScoutingHelper.Models;
using System.Collections.Generic;
using System.Linq;

namespace ScoutingHelper.Services
{
    public class MatchService
    {
        public IEnumerable<Match> GetMatchesForUser(int userId)
        {
            using var db = new ScoutingContext();
            var matchIds = db.MatchMembers.Where(m => m.UserId == userId).Select(m => m.MatchId);
            return db.Matches.Where(m => matchIds.Contains(m.Id)).OrderBy(m => m.Name).ToList();
        }

        public IEnumerable<Match> GetMatches()
        {
            using var db = new ScoutingContext();
            return db.Matches.ToList();
        }

        public IEnumerable<Match> GetOwnedMatches(int ownerUserId)
        {
            using var db = new ScoutingContext();
            var ownedIds = db.MatchMembers
                .Where(m => m.UserId == ownerUserId && m.Role == "Owner")
                .Select(m => m.MatchId);
            return db.Matches.Where(m => ownedIds.Contains(m.Id)).OrderBy(m => m.Name).ToList();
        }

        public Match CreateMatch(string name, int totalRounds, int creatorUserId)
        {
            using var db = new ScoutingContext();
            var m = new Match { Name = name, TotalRounds = totalRounds, CreatorUserId = creatorUserId };
            db.Matches.Add(m);
            db.SaveChanges();
            db.MatchMembers.Add(new MatchMember { MatchId = m.Id, UserId = creatorUserId, Role = "Owner" });
            db.SaveChanges();
            return m;
        }

        public void RequestJoin(int matchId, int userId, string? note = null)
        {
            using var db = new ScoutingContext();
            if (db.MatchMembers.Any(x => x.MatchId == matchId && x.UserId == userId)) return;

            var exists = db.JoinRequests.FirstOrDefault(r => r.MatchId == matchId && r.ApplicantUserId == userId);
            if (exists == null)
            {
                db.JoinRequests.Add(new JoinRequest
                    { MatchId = matchId, ApplicantUserId = userId, Status = "Pending", Note = note });
            }
            else
            {
                exists.Status = "Pending";
                exists.Note = note;
            }

            db.SaveChanges();
        }

        public IEnumerable<JoinRequest> GetPendingRequestsForOwner(int ownerUserId, int matchId)
        {
            using var db = new ScoutingContext();
            var isOwner =
                db.MatchMembers.Any(x => x.MatchId == matchId && x.UserId == ownerUserId && x.Role == "Owner");
            if (!isOwner) return Enumerable.Empty<JoinRequest>();
            return db.JoinRequests.Where(r => r.MatchId == matchId && r.Status == "Pending").ToList();
        }
        
        public List<JoinRequestView> GetPendingRequestsWithUsername(int ownerUserId, int matchId)
        {
            using var db = new ScoutingContext();
            // Ensure owner
            if (!db.MatchMembers.Any(x => x.MatchId == matchId && x.UserId == ownerUserId && x.Role == "Owner"))
                return new List<JoinRequestView>();

            var q = from r in db.JoinRequests
                join u in db.Users on r.ApplicantUserId equals u.Id
                where r.MatchId == matchId && r.Status == "Pending"
                select new JoinRequestView
                {
                    Id = r.Id,
                    MatchId = r.MatchId,
                    ApplicantUserId = r.ApplicantUserId,
                    ApplicantUsername = u.Username,
                    Status = r.Status,
                    Note = r.Note
                };

            return q.ToList();
        }
        
        public void ApproveRequest(int ownerUserId, int requestId)
        {
            using var db = new ScoutingContext();
            var req = db.JoinRequests.FirstOrDefault(r => r.Id == requestId);
            if (req == null) return;
            var isOwner = db.MatchMembers.Any(x =>
                x.MatchId == req.MatchId && x.UserId == ownerUserId && x.Role == "Owner");
            if (!isOwner) return;
            req.Status = "Approved";
            if (!db.MatchMembers.Any(x => x.MatchId == req.MatchId && x.UserId == req.ApplicantUserId))
                db.MatchMembers.Add(new MatchMember
                    { MatchId = req.MatchId, UserId = req.ApplicantUserId, Role = "Member" });
            db.SaveChanges();
        }

        public void RejectRequest(int ownerUserId, int requestId)
        {
            using var db = new ScoutingContext();
            var req = db.JoinRequests.FirstOrDefault(r => r.Id == requestId);
            if (req == null) return;
            var isOwner = db.MatchMembers.Any(x =>
                x.MatchId == req.MatchId && x.UserId == ownerUserId && x.Role == "Owner");
            if (!isOwner) return;
            req.Status = "Rejected";
            db.SaveChanges();
        }

        public IEnumerable<(User user, MatchMember member)> GetMembers(int ownerOrMemberUserId, int matchId)
        {
            using var db = new ScoutingContext();
            var members = from mm in db.MatchMembers.Where(x => x.MatchId == matchId)
                join u in db.Users on mm.UserId equals u.Id
                select new { u, mm };
            return members.ToList().Select(x => (x.u, x.mm));
        }

        public void RemoveMember(int ownerUserId, int matchMemberId)
        {
            using var db = new ScoutingContext();
            var mm = db.MatchMembers.FirstOrDefault(x => x.Id == matchMemberId);
            if (mm == null) return;
            var isOwner =
                db.MatchMembers.Any(x => x.MatchId == mm.MatchId && x.UserId == ownerUserId && x.Role == "Owner");
            if (!isOwner) return;
            if (mm.Role == "Owner") return;
            db.MatchMembers.Remove(mm);
            db.SaveChanges();
        }

        public void PromoteToOwner(int ownerUserId, int matchMemberId)
        {
            using var db = new ScoutingContext();
            var target = db.MatchMembers.FirstOrDefault(x => x.Id == matchMemberId);
            if (target == null) return;
            var isOwner = db.MatchMembers.Any(x =>
                x.MatchId == target.MatchId && x.UserId == ownerUserId && x.Role == "Owner");
            if (!isOwner) return;
            target.Role = "Owner";
            db.SaveChanges();
        }

        public bool IsOwner(int matchId, int userId)
        {
            using var db = new ScoutingContext();
            return db.MatchMembers.Any(x => x.MatchId == matchId && x.UserId == userId && x.Role == "Owner");
        }

        // ----------------- 新增：获取所有比赛 + 当前用户状态（是否已加入 / 是否 owner / 请求状态） -----------------
        public List<MatchListItem> GetMatchesWithStatus(int userId)
        {
            using var db = new ScoutingContext();

            // 所有比赛
            var matches = db.Matches.OrderBy(m => m.Name).ToList();

            // prefetch membership and join requests for performance
            var memberEntries = db.MatchMembers.Where(mm => mm.UserId == userId).ToList();
            var joinReqs = db.JoinRequests.Where(r => r.ApplicantUserId == userId).ToList();

            var result = new List<MatchListItem>(matches.Count);
            foreach (var m in matches)
            {
                var isMember = memberEntries.Any(mm => mm.MatchId == m.Id);
                var isOwner = memberEntries.Any(mm => mm.MatchId == m.Id && mm.Role == "Owner");
                var req = joinReqs.FirstOrDefault(r => r.MatchId == m.Id);
                var status = req?.Status; // null if no request

                result.Add(new MatchListItem
                {
                    Match = m,
                    IsMember = isMember,
                    IsOwner = isOwner,
                    RequestStatus = status
                });
            }

            return result;
        }
    }
}
