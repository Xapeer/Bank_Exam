using Dapper;
using WebApi.Data;

namespace WebApi.Services;

public class FeeService : IFeeService
{
    private readonly IDbContext _dbContext;

    public FeeService(IDbContext dbContext)
    {
        _dbContext = dbContext;
    }
    
    public async Task<decimal> CalcFee(DateTime from, DateTime to)
    {
        using var conn = _dbContext.GetConnection();
        var sql = @"select sum(amount/100)
                    from Transactions
                    where PerformedAt > @From and PerformedAt < @To";

        return await conn.QueryFirstAsync<decimal>(sql);
    }
}