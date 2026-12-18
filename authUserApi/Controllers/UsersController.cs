using authUserApi.Models;
using authUserApi.Models.DTOs;
using authUserApi.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace authUserApi.Controllers
{
    [Route("users")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        private readonly AuthuserContext _context;
        private readonly PasswordHasher _passwordHasher;
        private readonly GenerateToken _generateToken;

        public UsersController(AuthuserContext context, PasswordHasher passwordHasher, GenerateToken generateToken)
        {
            _context = context;
            _passwordHasher = passwordHasher;
            _generateToken = generateToken;
        }

        [HttpGet]
        [Authorize(Roles = "admin")]
        public async Task<IActionResult> GetUsers()
        {
            try
            {
                var users = await _context.Users
                    .OrderBy(u => u.Name)
                    .Select(u => new
                    {
                        u.Id,
                        u.Name,
                        u.Email,
                        u.ShoeSize,
                        u.RegTime,
                        Roles = u.Roles.Select(r => new { r.Id, r.Name }).ToList()
                    })
                    .ToListAsync();

                return StatusCode(200, new { message = "Felhasználók", result = users });
            }
            catch (Exception)
            {
                return StatusCode(500, new { message = "Szerver oldali hiba" });
            }
        }

        [HttpPost("newUser")]
        public async Task<IActionResult> NewUser([FromBody] NewUserDto newUserDto)
        {
            try
            {
                if (await _context.Users.AnyAsync(u => u.Email == newUserDto.Email))
                {
                    return StatusCode(409, new { message = "Ezzel az email címmel már regisztráltak" });
                }

                (var hash, var salt) = _passwordHasher.HashPassword(newUserDto.Password!);

                var user = new User
                {
                    Id = Guid.NewGuid(),
                    Name = newUserDto.Name,
                    Email = newUserDto.Email,
                    Password = hash,
                    Salt =salt,
                    ShoeSize = newUserDto.ShoeSize,
                    RegTime = DateTime.Now
                };

                if (user is null)
                {

                    return StatusCode(404, new { message = "Nem jött létre user", result = user });
                }

                await _context.Users.AddAsync(user);
                await _context.SaveChangesAsync();

                return StatusCode(201, new { message = "Felvéve", result = new { user.Id, user.Name, user.Email } });
            }
            catch (Exception e)
            {
                return StatusCode(400, new {message = e.Message});
            }

        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginUserDto loginUserDto)
        {

            try
            {
                var user = await _context.Users.Include(u => u.Roles)
                    .SingleOrDefaultAsync(u => u.Email == loginUserDto.Email);

                if (user is null)
                {
                    return StatusCode(404, new { message = "Nincs ilyen mail" });
                }

                var isValid = _passwordHasher.Verify(loginUserDto.Password!, user.Password!, user.Salt!);

                if (isValid == true)
                {
                    return StatusCode(200, new
                    {
                        message = "Sikeres bejelentkezés",
                        token = _generateToken.Token(user.Id, user.Email!, user.Roles),
                        result = new
                        {
                            user.Id,
                            user.Name,
                            user.Email,
                            user.ShoeSize,
                            Roles = user.Roles.Select(r => r.Name!.Trim()).ToList()
                        }
                    });
                }

                return StatusCode(401, new { message = "Hibás email vagy jelszó" });
            }
            catch (Exception e)
            {
                return StatusCode(400, new { message = e.Message });
            }

        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "admin")]
        public async Task<IActionResult> DeleteUser(Guid id)
        {
            try
            {
                if (IsOwnId(id))
                {
                    return StatusCode(400, new { message = "Saját magadat nem törölheted" });
                }

                var user = await _context.Users.FindAsync(id);

                if (user is null)
                {
                    return StatusCode(404, new { message = "Nincs ilyen user" });
                }

                _context.Users.Remove(user);
                await _context.SaveChangesAsync();

                return StatusCode(200, new { message = "Törölve" });
            }
            catch (Exception)
            {
                return StatusCode(500, new { message = "Szerver oldali hiba" });
            }
        }

        private bool IsOwnId(Guid id)
        {
            return User.FindFirstValue(ClaimTypes.NameIdentifier) == id.ToString();
        }
    }
}
