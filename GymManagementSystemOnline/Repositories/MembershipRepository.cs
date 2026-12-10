using GymManagementSystemOnline.Contexts;
using GymManagementSystemOnline.Entities;
using GymManagementSystemOnline.Repsoitories.Contract;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace GymManagementSystemOnline.Repositories
{
    public class MembershipRepository : IMembershipRepository
    {
        private readonly GymDbContext _dbContext;

        public MembershipRepository(GymDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        public async Task<bool> AnyAsync(Expression<Func<Membership, bool>> predicate, CancellationToken ct)
        {

            return await _dbContext.Memberships.AnyAsync(predicate, ct);
        }

        public async Task<IEnumerable<Membership>> GetAllMembershipsWithPlanAndMemberAsync(CancellationToken ct = default)
        {
            return await _dbContext.Memberships
                 .Include(ms => ms.Member)
                 .Include(ms => ms.Plan)
                 .OrderBy(ms=>ms.StartDate)
                 .ToListAsync(ct);
        }
    }
}
