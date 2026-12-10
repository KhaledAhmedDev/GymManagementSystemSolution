using AutoMapper;
using GymManagementSystemOnline.Entities;
using GymManagementSystemOnline.Repsoitories.Contract;
using GymManagementSystemOnline.Services.Contract;
using GymManagementSystemOnline.ViewModels.MembershipViewModels;

namespace GymManagementSystemOnline.Services
{
    public class MemberShipService : IMemberShipService
    {
        private readonly IMembershipRepository _membershipRepository;
        private readonly IMapper _mapper;

        public MemberShipService(IMembershipRepository membershipRepository,IMapper mapper)
        {
          _membershipRepository = membershipRepository;
           _mapper = mapper;
        }
        public async Task<IEnumerable<MembershipViewModel>> GetAllMembershipAsync(CancellationToken ct = default)
        {
            var memberships = await _membershipRepository.GetAllMembershipsWithPlanAndMemberAsync(ct);
            return _mapper.Map< IEnumerable<MembershipViewModel>>(memberships);

        }
    }
}
