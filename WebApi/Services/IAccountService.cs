using WebApi.Data.Models;

namespace WebApi.Services;

public interface IAccountService
{
    public Task<IEnumerable<AccountDto>> GetAll();
    public Task<AccountDto> GetById(int id);
    public Task<AccountDto> Create(AccountDto accountDto);
    public Task<AccountDto> Update(AccountDto accountDto);
    public Task<bool> Delete(int id);
}