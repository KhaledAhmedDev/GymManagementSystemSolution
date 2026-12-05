using AutoMapper;
using GymManagementSystemOnline.Entities;
using GymManagementSystemOnline.Repsoitories.Contract;
using GymManagementSystemOnline.Services.Contract;
using GymManagementSystemOnline.ViewModels.MemberViewModels;

namespace GymManagementSystemOnline.Services
{
    public class MemberService : IMemberService
    {
        private readonly IMemberRepository _memberRepository;
        private readonly IMapper _mapper;

        public MemberService(IMemberRepository memberRepository,IMapper mapper)
        {
           _memberRepository = memberRepository;
           _mapper = mapper;
        }
        public async Task<IEnumerable<MemberViewModel>> GetAllMembersAsync(CancellationToken ct = default)
        {
            var members = await _memberRepository.GetAllMembersAsync(ct);
            return _mapper.Map< IEnumerable<MemberViewModel>>(members);

        }

        public async Task<MemberDetailsViewModel?> GetMemberDetailsAsync(int id, CancellationToken ct = default)
        {
            var now = DateTime.UtcNow;
            var member = await _memberRepository.GetMemberWithUpcomingOrCurrentMembershipByIdAsync(id,now, ct);

            if (member is null)
                return null;
             

            return _mapper.Map<MemberDetailsViewModel>(member);
        }
    }
}
