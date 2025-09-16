using WebApi.Data.Models;

namespace WebApi.Services;

public interface ITransactionService
{
    public Task<TransactionDto> Create(TransactionDto transactionDto);

    public Task<IEnumerable<TransactionDto>> GetFiltered(int? customerId, DateTime? dateFrom, DateTime? dateTo, decimal? min, decimal? max, string? status);

    public Task<IEnumerable<TransactionDto>> GetSus();
}