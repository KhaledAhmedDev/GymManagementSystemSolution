using GymManagementSystemOnline.Entities;
using System.Linq.Expressions;

namespace GymManagementSystemOnline.Repsoitories.Contract
{
    public interface IMemberRepository
    {
        Task<IEnumerable<Member>> GetAllMembersAsync(CancellationToken ct = default);

        Task<Member?>GetMemberWithUpcomingOrCurrentMembershipByIdAsync(int id,DateTime now, CancellationToken ct = default);

        Task<bool> AnyAsync(Expression<Func<Member, bool>> predicate, CancellationToken ct = default);

        Task<int> AddAsync(Member member, CancellationToken ct = default);

        Task<Member?> FirstOrDefault(Expression<Func<Member, bool>> predicate,bool tracking=false,CancellationToken ct=default);

        Task<int> UpdateMemberAsync(CancellationToken ct = default);

        Task<int> DeleteAsync(Member member, CancellationToken ct=default);

       
    }
}
