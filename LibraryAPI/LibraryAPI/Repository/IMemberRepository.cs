using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LibraryManagement.Models;

namespace LibraryManagement.Repository
{
    public interface IMemberRepository<K>
    {
        public Member CreateMember(Member item);
        public Member? GetMemberById(K key);
        public List<Member>? GetMembers();
    }

}
