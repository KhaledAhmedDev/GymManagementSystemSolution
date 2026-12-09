using GymManagementSystemOnline.Contexts;
using GymManagementSystemOnline.Entities;
using GymManagementSystemOnline.Repsoitories.Contract;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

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


        public async Task<bool> AnyAsync(Expression<Func<Member, bool>> predicate, CancellationToken ct = default)
        {
            return await _dbContext.Members.AnyAsync(predicate, ct);
        }

        public async Task<int> AddAsync(Member member, CancellationToken ct = default)
        {
            _dbContext.Members.Add(member);  // Change Tracker state member into added

            return await SaveAllAsync(ct);
        }

        public async Task<Member?> FirstOrDefault(Expression<Func<Member, bool>> predicate, bool tracking = false, CancellationToken ct = default)
        {
            return await (tracking ?_dbContext.Members.FirstOrDefaultAsync(predicate, ct)
                : _dbContext.Members.AsNoTracking().FirstOrDefaultAsync(predicate, ct));
        }

        public async Task<int> UpdateMemberAsync(CancellationToken ct = default)
        {
            return await SaveAllAsync(ct);
        }

        public async Task<int> DeleteAsync(Member member, CancellationToken ct = default)
        {
            _dbContext.Members.Remove(member);  //state =>deleted
            return await SaveAllAsync(ct);
        }

        private async Task<int> SaveAllAsync(CancellationToken ct)
        {
            try
            {
                return await _dbContext.SaveChangesAsync(ct);
            }
            catch(DbUpdateException ex)
            {
                Console.WriteLine(ex);
                return 0;
            }
        }


    }
}
