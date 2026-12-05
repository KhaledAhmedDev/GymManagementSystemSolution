using GymManagementSystemOnline.Contexts;
using GymManagementSystemOnline.Entities;
using GymManagementSystemOnline.Repsoitories.Contract;
using Microsoft.EntityFrameworkCore;

namespace GymManagementSystemOnline.Repositories
{
    public class MemberRepository : IMemberRepository
    {
        private readonly GymDbContext _dbContext;

        public MemberRepository(GymDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        public async Task<IEnumerable<Member>> GetAllMembersAsync(CancellationToken ct = default)
        {
            return await _dbContext.Members.AsNoTracking().ToListAsync(ct);
        }

        public async Task<Member?> GetMemberWithUpcomingOrCurrentMembershipByIdAsync(int id,DateTime now, CancellationToken ct = default)
        {
            return await _dbContext.Members.AsNoTracking()
                .Include(m => m.MemberSubscriptions
                 .Where(ms => ms.EndDate > now)  //Upcoming ,Active
                 .OrderBy(ms => ms.StartDate)
                 .Take(1))
                .ThenInclude(ms => ms.Plan)
                .FirstOrDefaultAsync(ms => ms.Id == id);
        }
    }
}
