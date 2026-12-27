using GreenBank.DTO;
using GreenBank.Models;
using Microsoft.AspNetCore.Mvc;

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
        [HttpPost]
        public async Task<IActionResult> SignUp([FromBody] CustomerDTO customer)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            var newCustomer = new Customer(customer.fName, customer.lName, customer.NationalId, customer.FatherName, customer.PostalCode, customer.PostAddress, customer.SIMNumber, customer.Birth, customer.Password);
            _context.customers.Add(newCustomer);
            await _context.SaveChangesAsync();

            return Ok(customer);
        }
    }
}
