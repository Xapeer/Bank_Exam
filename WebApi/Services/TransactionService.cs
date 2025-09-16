using Dapper;
using WebApi.Data;
using WebApi.Data.Models;

namespace WebApi.Services;

public class TransactionService : ITransactionService
{
    private readonly IDbContext _dbContext;

    public TransactionService(IDbContext dbContext)
    {
        _dbContext = dbContext;
    }
     
    public async Task<TransactionDto> Create(TransactionDto transactionDto)
    {
        using var conn = _dbContext.GetConnection();

        var balanceDiff = await conn.QueryFirstAsync<decimal>("select Balance from Accounts where Id = @Id",
            new { Id = transactionDto.FromAccountId }) - transactionDto.Amount;
        var toNewBalance = await conn.QueryFirstAsync<decimal>("select Balance from Accounts where Id = @Id",
            new { Id = transactionDto.ToAccountId }) + transactionDto.Amount; 

        if (balanceDiff < 0)
        {
            transactionDto.Status = "Failed";
            await conn.ExecuteAsync(
                "insert into Transations (FromAccountId, ToAccountId, Amount, PerformedAt, Status) values (@FromAccountId, @ToAccountId, @Amount, @PerformedAt, @Status)",
                transactionDto);
            return transactionDto;
        }
        
        transactionDto.Status = "Success";
        await conn.ExecuteAsync("update Accounts set Balance = @NewBalance where Id = @Id", new { NewBalance = balanceDiff, Id = transactionDto.FromAccountId });
        await conn.ExecuteAsync("update Accounts set Balance = @NewBalance where Id = @Id", new { NewBalance = toNewBalance, Id = transactionDto.ToAccountId });
        await conn.ExecuteAsync(
            "insert into Transations (FromAccountId, ToAccountId, Amount, PerformedAt, Status) values (@FromAccountId, @ToAccountId, @Amount, @PerformedAt, @Status)",
            transactionDto);
        return transactionDto;
    }

    public async Task<IEnumerable<TransactionDto>?> GetFiltered(int? customerId, DateTime? dateFrom, DateTime? dateTo, decimal? min,
        decimal? max, string? status)
    {
        using var conn = _dbContext.GetConnection();

        var sql = @"select * from Transactions where 1 = 1";

        if (customerId != 0)
        {
            sql += " and FromAccountId = @CustomerId or ToAccountId = @CustomerId";
        }

        if (dateFrom != null)
        {
            sql += " and PerformedAt > @DateFrom";
        }
        
        if (dateTo != null)
        {
            sql += " and PerformedAt < @DateFrom";
        }

        if (min != null)
        {
            sql += " and Amount > @Min";
        }

        if (max != null)
        {
            sql += " and Amount < @Max";
        }

        if (status != null)
        {
            sql += " and Status = @Status";
        }

        return await conn.QueryAsync<TransactionDto>(sql,
            new
            {
                CustomerId = customerId, DateFrom = dateFrom, DateTo = dateTo, Min = min, Max = max, Status = status
            });
    }

    public async Task<IEnumerable<TransactionDto>> GetSus()
    {
        using var conn = _dbContext.GetConnection();
        var sql = @"select *
                    from Transations
                    where Id in 
                          
                    (select *
                    from Transactions
                    where Amount > 10000 and Currency = 'USD')
                    
                    or Id in
                       
                    (select *
                    from Transactions
                    where now() - PerformedAt < interval (10 minutes)
                    group by FromAccountId
                    having count(*) > 5)";

        return await conn.QueryAsync<TransactionDto>(sql);
    }
}