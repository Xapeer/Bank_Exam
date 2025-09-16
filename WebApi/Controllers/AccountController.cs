using Microsoft.AspNetCore.Mvc;
using WebApi.Data.Models;
using WebApi.Services;

namespace WebApi.Controllers;

[ApiController]
[Route("[controller]")]
public class AccountController : Controller
{
    private IAccountService _service;

    public AccountController(IAccountService service)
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
        var account = await _service.GetById(id);

        if (account != null)
        {
            return Ok(account);
        }

        return NotFound();
    }
    
    [HttpPost("create")]
    public async Task<IActionResult> Create(AccountDto accountDto)
    {
        return Ok(await _service.Create(accountDto));
    }
    
    [HttpPut("update")]
    public async Task<IActionResult> Update(int id, AccountDto accountDto)
    {
        accountDto.Id = id;
        return Ok(await _service.Update(accountDto));
    }

    [HttpDelete("delete")]
    public async Task<IActionResult> Delete(int id)
    {
        return Ok(await _service.Delete(id));
    }
}