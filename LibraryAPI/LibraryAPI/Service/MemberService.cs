using LibraryManagement.Models;
using LibraryManagement.Repository;

namespace LibraryManagement.Service
{
    public class MemberService : IMemberService
    {
        private readonly IMemberRepository<int> _memberRepository;
        public MemberService(IMemberRepository<int> memberRepository)
        {
            _memberRepository = memberRepository;
        }
        public Member CreateMemberItem(Member memberRequest)
        {
            var memberResponse = _memberRepository.CreateMember(memberRequest);
            return memberResponse;
        }

        public Member? GetMemberItemById(int key)
        {
            var memberResponse = _memberRepository.GetMemberById(key);
            return memberResponse;
        }

        public List<Member> GetMembers()
        {
            var memberResponse = _memberRepository.GetMembers();
            return memberResponse ?? new List<Member>();
        }
    }
}
