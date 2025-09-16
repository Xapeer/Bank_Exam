namespace WebApi.Data.Models;

public class AccountDto
{
    public int Id { get; set; }
    public int CustomerId { get; set; }
    public int AccountNumber { get; set; }
    public decimal Balance { get; set; }
    public string Currency { get; set; }
}