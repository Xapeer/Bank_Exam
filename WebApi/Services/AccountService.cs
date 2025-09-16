using Dapper;
using WebApi.Data;
using WebApi.Data.Models;

namespace WebApi.Services;

public class AccountService : IAccountService
{
    private readonly IDbContext _dbContext;

    public AccountService(IDbContext dbContext)
    {
        _dbContext = dbContext;
    }
    
    public async Task<IEnumerable<AccountDto>> GetAll()
    {
        using var conn = _dbContext.GetConnection();
        return await conn.QueryAsync<AccountDto>("select * from Accounts");
    }

    public async Task<AccountDto> GetById(int id)
    {
        using var conn = _dbContext.GetConnection();
        return await conn.QueryFirstOrDefaultAsync<AccountDto>("select * from Accounts where Id = @Id", new { Id = id });
    }

    public async Task<AccountDto> Create(AccountDto accountDto)
    {
        using var conn = _dbContext.GetConnection();
        var id = await conn.ExecuteScalarAsync<int>(
            @"insert into Customers (CustomerId, AccountNumber, Balance, Currency) values (@CustomerId, @AccountNumber, @Balance, @Currency) returning Id",
            accountDto);
        accountDto.Id = id;
        return accountDto;
    }

    public async Task<AccountDto> Update(AccountDto accountDto)
    {
        using var conn = _dbContext.GetConnection();
        var rows = await conn.ExecuteAsync(
            "update Customers set CustomerId = @CustomerId, AccountNumber = @AccountNumber, Balance = @Balance, Currency = @Currency", accountDto);
        return rows > 0 ? accountDto : null;
    }

    public async Task<bool> Delete(int id)
    {
        using var conn = _dbContext.GetConnection();
        var rows = await conn.ExecuteAsync("delete from Accounts where Id = @Id", new { Id = id });
        return rows > 0;
    }
}