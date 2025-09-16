namespace WebApi.Services;

public interface IFeeService
{
    public Task<decimal> CalcFee(DateTime from, DateTime to);
}