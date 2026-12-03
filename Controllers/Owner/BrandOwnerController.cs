using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure.Internal;
using MyPractice5.Data;
using MyPractice5.DTO.Owner;
using MyPractice5.Model;

namespace MyPractice5.Controllers.Owner
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class BrandOwnerController : ControllerBase
    {

        private readonly APIDbContext _context;
        public BrandOwnerController(APIDbContext context) {
        _context = context;
        }

        [HttpPut("{id}/brands")]
        public async Task<IActionResult> Put(int id, OwnerBrandDTO dto) {
            //Find owner
            //MyPractice5.Model.Owner
            var owner = await _context.Owner.FirstOrDefaultAsync(x => x.Id == id);
            if (owner==null) {
                return NotFound("Owner not found.");
            }
            // Remove duplicate IDs
            var brandIds= dto.BrandIds.Distinct().ToList();

            //find selected brands
            var brands = await _context.Brand
                .Where(x => brandIds.Contains(x.Id))
                .ToListAsync();

            // Validate selected Brands
            if (brands.Count != brandIds.Count) {
                return BadRequest("One or more Brands do not exist.");
            }
            // Assign selected Brands to Owner
            foreach (var brand in brands) {
                brand.OwnerId = id;
            }

            await _context.SaveChangesAsync();

            return Ok(new {
            Message= "Brands successfully assigned to Owner.",
            ownerId= id,
            ownerName=owner.Name,
            brands = brands.Select(x => new {
            x.Id, x.Name,x.OwnerId
            })
            });
        }
    }
}
