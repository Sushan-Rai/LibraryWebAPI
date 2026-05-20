using LibraryManagement.Models;

namespace LibraryManagement.Service
{
    public interface IMemberService
    {
        public Member CreateMemberItem(Member memberRequest);
        public Member? GetMemberItemById(int key);
        public List<Member> GetMembers();
    }
}
