using GymManagementSystemOnline.Entities;

namespace GymManagementSystemOnline.Repsoitories.Contract
{
    public interface IMemberRepository
    {
        Task<IEnumerable<Member>> GetAllMembersAsync(CancellationToken ct = default);

        Task<Member?>GetMemberWithUpcomingOrCurrentMembershipByIdAsync(int id,DateTime now, CancellationToken ct = default);
    }
}
