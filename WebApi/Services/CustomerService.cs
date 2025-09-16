using Dapper;
using WebApi.Data;
using WebApi.Data.Models;

namespace WebApi.Services;

public class CustomerService : ICustomerService
{
    private readonly IDbContext _dbContext;

    public CustomerService(IDbContext dbContext)
    {
        _dbContext = dbContext;
    }
    
    public async Task<IEnumerable<CustomerDto>> GetAll()
    {
        using var conn = _dbContext.GetConnection();
        return await conn.QueryAsync<CustomerDto>("select * from Customers");
    }

    public async Task<CustomerDto?> GetById(int id)
    {
        using var conn = _dbContext.GetConnection();
        return await conn.QueryFirstOrDefaultAsync<CustomerDto>("select * from Customers where Id = @Id", new { Id = id });
    }

    public async Task<IEnumerable<TopCustomerDto>> GetHighestVolume()
    {
        using var conn = _dbContext.GetConnection();
        var sql = @"select to.FullName, (TotalOut + TotalIn) as TotalTurnOver
                    from 

                    (select c.Fullname, sum(t.Amount) as TotalOut
                    from Transations as t join Accounts as a on t.FromAccountId = a.Id
                    join Customers as c on c.Id = a.CustomerId
                    group by a.CustomerId) as to
                    
                    join
                    (select c.Fullname, sum(t.Amount) as TotalIn
                    from Transations as t join Accounts as a on t.ToAccountId = a.Id
                    join Customers as c on c.Id = a.CustomerId
                    group by a.CustomerId) as ti
                    
                    on to.FullName = ti.FullName
                    order by TotalTurnOver
                    limit 5";
        
        return await conn.QueryAsync<TopCustomerDto>(sql);
    }

    public async Task<CustomerDto> Create(CustomerDto customerDto)
    {
        using var conn = _dbContext.GetConnection();
        var id = await conn.ExecuteScalarAsync<int>(
            @"insert into Customers (FullName,Phone,Email,RegisteredAt,IsActive) values (@FullName,@Phone,@Email,@RegisteredAt,@IsActive) returning Id",
            customerDto);
        customerDto.Id = id;
        return customerDto;
    }

    public async Task<CustomerDto?> Update(CustomerDto customerDto)
    {
        using var conn = _dbContext.GetConnection();
        var rows = await conn.ExecuteAsync(
            "update Customers set FullName = @FullName, Phone = @Phone, Email = @Email, RegisteredAt = @RegisteredAt, IsActive = @IsActive", customerDto);
        return rows > 0 ? customerDto : null;
    }

    public async Task<bool> Delete(int id)
    {
        using var conn = _dbContext.GetConnection();
        var rows = await conn.ExecuteAsync("delete from Customers where Id = @Id", new { Id = id });
        return rows > 0;
    }
}