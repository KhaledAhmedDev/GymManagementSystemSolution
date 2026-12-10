using GymManagementSystemOnline.ViewModels.MembershipViewModels;

namespace GymManagementSystemOnline.Services.Contract
{
    public interface IMemberShipService
    {
        Task<IEnumerable<MembershipViewModel>> GetAllMembershipAsync(CancellationToken ct = default);
    }
}
