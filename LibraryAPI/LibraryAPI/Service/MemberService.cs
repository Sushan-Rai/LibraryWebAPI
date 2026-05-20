using LibraryManagement.Models;
using LibraryManagement.Repository;
using LibraryManagement.Exceptions;
using System;
using System.Collections.Generic;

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
            if (string.IsNullOrWhiteSpace(memberRequest.Name))
            {
                throw new ValidationException("Member full name should not be empty");
            }

            if (string.IsNullOrWhiteSpace(memberRequest.Email))
            {
                throw new ValidationException("Email should not be empty");
            }

            if (string.IsNullOrWhiteSpace(memberRequest.Phone))
            {
                throw new ValidationException("Phone number should not be empty");
            }

            memberRequest.MembershipDate = DateTime.UtcNow;

            var memberResponse = _memberRepository.CreateMember(memberRequest);
            return memberResponse;
        }

        public Member GetMemberItemById(int key)
        {
            var memberResponse = _memberRepository.GetMemberById(key);
            if (memberResponse == null)
            {
                throw new MemberNotFoundException(key);
            }
            return memberResponse;
        }

        public List<Member> GetMembers()
        {
            var memberResponse = _memberRepository.GetMembers();
            return memberResponse ?? new List<Member>();
        }
    }
}
