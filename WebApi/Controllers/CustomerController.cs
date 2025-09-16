using Microsoft.AspNetCore.Mvc;
using WebApi.Data.Models;
using WebApi.Services;

namespace WebApi.Controllers;

[ApiController]
[Route("[controller]")]
public class CustomerController : Controller
{
    private ICustomerService _service;

    public CustomerController(ICustomerService service)
    {
        _service = service;
    }
    
    [HttpGet("get-all")]
    public async Task<IActionResult> GetAll()
    {
        return Ok(await _service.GetAll());
    }

    [HttpGet("get-by-id")]
    public async Task<IActionResult> GetById(int id)
    {
        var customer = await _service.GetById(id);

        if (customer != null)
        {
            return Ok(customer);
        }

        return NotFound();
    }
    
    [HttpPost("create")]
    public async Task<IActionResult> Create(CustomerDto customerDto)
    {
        return Ok(await _service.Create(customerDto));
    }
    
    [HttpPut("update")]
    public async Task<IActionResult> Update(int id, CustomerDto customerDto)
    {
        customerDto.Id = id;
        return Ok(await _service.Update(customerDto));
    }

    [HttpDelete("delete")]
    public async Task<IActionResult> Delete(int id)
    {
        return Ok(await _service.Delete(id));
    }
}