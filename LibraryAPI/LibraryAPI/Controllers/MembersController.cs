using LibraryManagement.Models;
using LibraryManagement.Service;
using Microsoft.AspNetCore.Mvc;

namespace LibraryManagement.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MembersController : ControllerBase
    {
        private readonly IMemberService _memberService;

        public MembersController(IMemberService memberService)
        {
            _memberService = memberService;
        }

        // GET: api/members
        [HttpGet]
        public IActionResult GetAllMembers()
        {
            var members = _memberService.GetMembers();

            return Ok(members);
        }

        // GET: api/members/1
        [HttpGet("{id}")]
        public IActionResult GetMemberById(int id)
        {
            var member = _memberService.GetMemberItemById(id);

            if (member == null)
            {
                return NotFound(new
                {
                    message = $"Member with Id {id} not found"
                });
            }

            return Ok(member);
        }

        // POST: api/members
        [HttpPost]
        public IActionResult AddMember(Member member)
        {
            if (string.IsNullOrWhiteSpace(member.Name))
            {
                return BadRequest(new
                {
                    message = "Member full name should not be empty"
                });
            }

            if (string.IsNullOrWhiteSpace(member.Email))
            {
                return BadRequest(new
                {
                    message = "Email should not be empty"
                });
            }

            if (string.IsNullOrWhiteSpace(member.Phone))
            {
                return BadRequest(new
                {
                    message = "Phone number should not be empty"
                });
            }

            member.MembershipDate = DateTime.UtcNow;

            _memberService.CreateMemberItem(member);

            return Ok(new
            {
                message = "Member added successfully"
            });
        }
    }
}