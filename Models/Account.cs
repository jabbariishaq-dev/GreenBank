
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GreenBank.Models;

[Table("Account_TBL")]
public class Account
{
    [Key]
    public int AccountId { get; set; }
    public int CustomerId { get; set; }
    public long Inventory { get; set; }
    public string CardId { get; set; }
    public DateTime CreatedAt => DateTime.UtcNow;
    public Customer Customer { get; set; }
    public Account(int customerId, long inventory, string cardId)
    {
        customerId = CustomerId;
        inventory = Inventory;
        cardId = CardId;
    }
}
