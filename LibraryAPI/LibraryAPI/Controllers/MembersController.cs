using LibraryManagement.Models;
using LibraryManagement.Service;
using LibraryManagement.Exceptions;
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
            try
            {
                var member = _memberService.GetMemberItemById(id);
                return Ok(member);
            }
            catch (MemberNotFoundException ex)
            {
                return NotFound(new
                {
                    message = ex.Message
                });
            }
        }

        // POST: api/members
        [HttpPost]
        public IActionResult AddMember(Member member)
        {
            try
            {
                _memberService.CreateMemberItem(member);

                return Ok(new
                {
                    message = "Member added successfully"
                });
            }
            catch (ValidationException ex)
            {
                return BadRequest(new
                {
                    message = ex.Message
                });
            }
        }
    }
}