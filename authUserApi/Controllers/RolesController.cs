using authUserApi.Models;
using authUserApi.Models.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Data;

namespace authUserApi.Controllers
{
    [Route("roles")]
    [ApiController]
    [Authorize(Roles = "admin")]
    public class RolesController : ControllerBase
    {
        private readonly AuthuserContext _context;

        public RolesController(AuthuserContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetRoles()
        {
            try
            {
                var roles = await _context.Roles
                    .OrderBy(r => r.Name)
                    .Select(r => new { r.Id, r.Name })
                    .ToListAsync();

                return StatusCode(200, new { message = "Szerepkörök", result = roles });
            }
            catch (Exception)
            {
                return StatusCode(500, new { message = "Szerver oldali hiba" });
            }
        }

        [HttpPost("newRole")]
        public async Task<IActionResult> NewRole([FromBody] NewRoleDto newRoleDto)
        {
            try
            {
                var role = new Role
                {
                    Id = Guid.NewGuid(),
                    Name = newRoleDto.Name,
                    RegTime = DateTime.Now
                };

                if (role is null)
                {
                    return StatusCode(404, new { message = "Nem jött létre szerepkör", result = role });
                }

                await _context.Roles.AddAsync(role);
                await _context.SaveChangesAsync();

                return StatusCode(201, new { message = "Felvéve", result = role });
            }
            catch (Exception e)
            {
                if (e.Message.Contains("Could not save changes. Please configure your entity"))
                {
                    return StatusCode(400, new { message = "Ilyen szerpkör már van" });
                }

                return StatusCode(500, new { message = "Szerver oldali hiba" });

            }
        }
    }
}
