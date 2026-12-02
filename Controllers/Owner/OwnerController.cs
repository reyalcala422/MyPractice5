using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyPractice5.Data;
using MyPractice5.DTO.Owner;
using MyPractice5.Model;

namespace MyPractice5.Controllers.Owner
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class OwnerController : ControllerBase
    {
        private readonly APIDbContext _context;
        public OwnerController(APIDbContext context) { 
            _context = context;
        }

        [HttpPost]
        public async Task<IActionResult> Post(InsertOwnerDTO dto) {
            var owner = new MyPractice5.Model.Owner
            {
                Name = dto.Name
            };

            _context.Owner.Add(owner);
            await _context.SaveChangesAsync();

            return Ok(new { 
            Message = "Owner Inserted!",
            Data=owner
            });
        }

        [HttpGet]
        public async Task<IActionResult> Get() {
            var owner = await _context.Owner
             .Select(x=>new GetOwnerDTO { 
             Id= x.Id, Name= x.Name, CreatedDate = x.CreatedDate
             }).ToListAsync();

            return Ok(owner);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Put(int id, UpdateOwnerDTOcs dto) {
        var owner= await _context.Owner.FindAsync(id);
            if (owner==null) {
                return NotFound("Not Found!");
            }

            var updateOwner = new
            {
                Name= dto.Name,
            };

            owner.Name = dto.Name;
            await _context.SaveChangesAsync();
            return Ok(new
            {
                Message = "Owner Updated!",
                Data = updateOwner
            });
        }
    }
}
