using WebApi.Data.Models;

namespace WebApi.Services;

public interface ICustomerService
{
    public Task<IEnumerable<CustomerDto>> GetAll();
    public Task<CustomerDto> GetById(int id);

    public Task<IEnumerable<TopCustomerDto>> GetHighestVolume();
    public Task<CustomerDto> Create(CustomerDto customerDto);
    public Task<CustomerDto> Update(CustomerDto customerDto);
    public Task<bool> Delete(int id);
}