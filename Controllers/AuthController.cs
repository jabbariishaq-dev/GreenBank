using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using GreenBank.DTO;
using GreenBank.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

namespace GreenBank.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly AppDbContext _context;
        public AuthController(AppDbContext context)
        {
            _context = context;
        }
        [HttpPost("signup")]
        public async Task<IActionResult> SignUp([FromBody] CustomerDTO customer)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            var newCustomer = new Customer
            {
                fName = customer.fName,
                lName = customer.lName,
                NationalId = customer.NationalId,
                FatherName = customer.FatherName,
                PostalCode = customer.PostalCode,
                PostAddress = customer.PostAddress,
                SIMNumber = customer.SIMNumber,
                Birth = customer.Birth,
                Password = customer.Password
            };
            _context.customers.Add(newCustomer);
            await _context.SaveChangesAsync();

            return Ok(customer);
        }

        [HttpPost("signin")]
        public async Task<IActionResult> SignIn([FromBody] LoginDTO customer)
        {
            var user = await _context.customers.FirstOrDefaultAsync(x => x.NationalId == customer.NationalId && x.Password == customer.Password);
            if (user == null)
            {
                return Unauthorized("نام کاربری یا کلمه عبور اشتباه است");
            }
            var token = TokenGenerator(user.CustomerId);
            return Ok(new { token });
        }

        private string TokenGenerator(int Id)
        {
            var clians = new[]
            {
                new Claim(ClaimTypes.NameIdentifier,Id.ToString())
            };
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes("Aaqwertyuiop[]sdfghjkl;'zxcvbnm,"));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
            var token = new JwtSecurityToken(
                issuer: "jabbari.com",
                audience: "jabbari.com",
                claims: clians,
                expires: DateTime.Now.AddMinutes(20),
                signingCredentials: creds
            );
            return new JwtSecurityTokenHandler().WriteToken(token);
        }

    }
}
