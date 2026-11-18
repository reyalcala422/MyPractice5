using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.JSInterop.Infrastructure;
using MyPractice5.Data;
using MyPractice5.DTO.UserBrandDTO;
using MyPractice5.Migrations;
using MyPractice5.Model;

namespace MyPractice5.Controllers.UserBrand
{
    [Route("api/[controller]")]
    [ApiController]

    [Authorize]
    public class UserBrandController : ControllerBase
    {
        private readonly APIDbContext _context;
        private readonly IConfiguration _configuration;


        public UserBrandController(APIDbContext context, IConfiguration configuration) {
        _context = context; _configuration = configuration;
        }


        [HttpPut("updateUserBrand/{id}")]
        public async Task<IActionResult> Put(int id, UpdateUserBrandDTO dto)
        {

            var user = await _context.Users
                .Include(u => u.UserBrands)
                .FirstOrDefaultAsync(u => u.Id == id);

            if (user == null)
            { return NotFound();
            }

            _context.UserBrands.RemoveRange(user.UserBrands);
            await _context.SaveChangesAsync();


            //// Insert new brands
          
            foreach (var userBrandId in dto.BrandId.Distinct()) {
                var userBrand = new MyPractice5.Model.UserBrand {
                UserId = id, BrandId = userBrandId
                };

                _context.UserBrands.Add(userBrand);
            }

            await _context.SaveChangesAsync();

            var result = await _context.Users
                .Include(x => x.UserBrands)
                .ThenInclude(x => x.Brand)
                .Select(x => new
                {
                    x.Id,
                    x.Firstname,
                    x.Lastname,
                    x.CreatedDate,
                    Brand = x.UserBrands.Select(c=>new {c.Brand.Id, c.Brand.Name })
                }).FirstOrDefaultAsync();

            return Ok(new { 
            Message= "User Brand Selected",
            Data= result
            });
        }

        [HttpGet("getUserBrand")]
        public async Task<IActionResult> Get() {
        var userbrand = await _context.Users
        .Include (x => x.UserBrands)
        .ThenInclude(x => x.Brand)
        .Select (x=> new {x.Id, x.Firstname,x.Lastname,x.Email,
        Brand = x.UserBrands.Select(c => new {c.Brand.Id, c.Brand.Name })
        }).ToArrayAsync();

            return Ok(userbrand);
        }
       
    }
}
