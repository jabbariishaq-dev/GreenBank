using GreenBank.DTO;
using GreenBank.Extenstions;
using GreenBank.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GreenBank.Controllers
{
    [Route("[controller]")]
    [ApiController]
    [Authorize]
    public class AccountController : ControllerBase
    {
        private readonly AppDbContext _context;
        private int id =>User.GetUserId();

        public AccountController(AppDbContext context)
        {
            _context=context;
        }

        [HttpGet("GetAllAccounts")]
        public ActionResult GetAllAccounts()
        {
            var accountList = _context.accounts
            .Where(x=>x.CustomerId==id)
            .Select(x=> new Account
            {
                AccountId=x.AccountId,
                CustomerId=x.CustomerId,
                CardId=x.CardId,
                Inventory=x.Inventory
            })
            .ToList();
            return Ok(accountList);
        }
        [HttpGet("GetAccountInventory")]
        public ActionResult GetAccountInventory(int accountId)
        {
            var inventory = _context.accounts.Where(x=>x.CustomerId==id && x.AccountId==accountId).Select(x=>x.Inventory);
            return Ok(new{inventory});
        }
        [HttpPost("CreateAccount")]
        public async Task<IActionResult> CreateAccount([FromBody] AccountDTO accountDTO)
        {
            var random = new Random();
            var defCardId= random.Next(1, 1000000000);
            var newAccount = new Account
            {
                CustomerId=id,
                Inventory=500000,
                CardId="6037701"+defCardId
            };
            _context.accounts.Add(newAccount);
            await _context.SaveChangesAsync();
            return Ok(newAccount);
        }
        [HttpDelete("DeleteAccount")]
        public async Task<IActionResult> DeleteAccount(int accountId)
        {
            var account = _context.accounts.FirstOrDefault(x=>x.CustomerId==id && x.AccountId==accountId);
            _context.accounts.Remove(account);
            await _context.SaveChangesAsync();
            return Ok("Account Deleted");
        }
    }
}
