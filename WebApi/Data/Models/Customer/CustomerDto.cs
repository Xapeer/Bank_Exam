namespace WebApi.Data.Models;

public class CustomerDto
{
    public int Id { get; set; }
    public string FullName { get; set; }
    public string Phone { get; set; }
    public string Email { get; set; }
    public DateTime RegisteredAt { get; set; }
    public bool IsActive { get; set; }
}