using Micro.Data;
using Micro.Models;
using Micro.Migrations;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Member = Micro.Models.Member;

namespace Micro.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MembersController : ControllerBase
    {
        private readonly DataContext _context;

        public MembersController(DataContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult GetMembers()
        {
            var members = _context.Members.ToList();
            return Ok(members);
        }

        [HttpGet("{id}")]
        public IActionResult GetMember(int id)
        {
            var member = _context.Members.SingleOrDefault(m => m.Id == id);
            return Ok(member);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult> UpdateMember(int id, Member member)
        {
            if (id != member.Id)
            {
                return BadRequest();
            }

            _context.Entry(member).State = EntityState.Modified;
            
            try
            {
                await _context.SaveChangesAsync();

            }
            catch(DbUpdateConcurrencyException) 
            {
                if (!MemberExist(id))
                {
                    NotFound();
                }
                else
                {
                    throw;
                }
             }
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteMember(int id)
        {
            var member = await _context.Members.FindAsync(id);

            if (member != null)
            {
                return NotFound();

            }
            _context.Members.Remove(member);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        [HttpPost]
        public async Task<ActionResult<Member>> CreateMember(Member member) {

            _context.Members.Add(member);
            await _context.SaveChangesAsync();
            return CreatedAtAction("GetMember", new {id = member.Id } , member);
        }

        private bool MemberExist(int id)
        {
            return _context.Members.Any(m => m.Id == id);
        }


    }
}
