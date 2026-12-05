using GymManagementSystemOnline.ViewModels.MemberViewModels;

namespace GymManagementSystemOnline.Services.Contract
{
    public interface IMemberService
    {
        Task<IEnumerable<MemberViewModel>> GetAllMembersAsync(CancellationToken ct = default);


        Task<MemberDetailsViewModel?> GetMemberDetailsAsync(int id, CancellationToken ct = default);
    }
}
