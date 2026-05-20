using LibraryManagement.Data;
using LibraryManagement.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryManagement.Repository
{
    public class MemberRepository : IMemberRepository<int>
    {
        private readonly LibraryDbContext _context;
        public MemberRepository(LibraryDbContext context)
        {
            _context = context;
        }
        public Member CreateMember(Member item)
        {
            _context.Add(item);
            _context.SaveChanges();
            return item;
        }

        public Member? GetMemberById(int key)
        {
            return _context
                .Member
                .SingleOrDefault(m => m.MemberId == key);
        }

        public List<Member>? GetMembers()
        {
            return _context.Member.ToList();
        }

    }
}
